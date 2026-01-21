using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentsManagement.Data;
using StudentsManagement.Services;
using Microsoft.AspNetCore.Authorization;

namespace StudentsManagement.Controllers;

public class StudentZoneController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IAIService _aiService;

    public StudentZoneController(ApplicationDbContext context, IAIService aiService)
    {
        _context = context;
        _aiService = aiService;
    }

    // Trang chính - Bản đồ phân bố
    public async Task<IActionResult> Index()
    {
        // Thống kê tổng quan
        ViewBag.TotalStudents = await _context.Students.CountAsync();
        ViewBag.StudentsInDormitory = await _context.Students.CountAsync(s => s.ResidenceType == "Ký túc xá");
        ViewBag.StudentsInRental = await _context.Students.CountAsync(s => s.ResidenceType == "Ở trọ");
        ViewBag.StudentsWithFamily = await _context.Students.CountAsync(s => s.ResidenceType == "Ở cùng gia đình");

        // Danh sách tỉnh
        var provinces = await _context.Students
            .GroupBy(s => s.Province)
            .Select(g => new { Province = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ToListAsync();

        ViewBag.Provinces = provinces;

        // Thống kê an toàn
        ViewBag.SafeCount = await _context.Students.CountAsync(s => s.SafetyStatus == "An toàn");
        ViewBag.AffectedCount = await _context.Students.CountAsync(s => s.SafetyStatus == "Bị ảnh hưởng");
        ViewBag.UnknownCount = await _context.Students.CountAsync(s => s.SafetyStatus == "Chưa cập nhật");

        return View();
    }

    // Trang cá nhân sinh viên
    [Authorize(Roles = "User")]
    public async Task<IActionResult> Profile()
    {
        var userEmail = User.Identity?.Name;
        if (string.IsNullOrEmpty(userEmail))
        {
            return RedirectToAction("Index", "Home");
        }

        var student = await _context.Students
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.CourseClass)
                    .ThenInclude(c => c.Subject)
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.CourseClass)
                    .ThenInclude(c => c.Lecturer)
            .FirstOrDefaultAsync(s => s.Email == userEmail);

        if (student == null)
        {
            // Nếu login rồi mà chưa có data sinh viên thì báo lỗi hoặc cho nhập
            ViewBag.ErrorMessage = "Không tìm thấy hồ sơ sinh viên liên kết với tài khoản này (" + userEmail + ").";
            return View((StudentsManagement.Models.Student?)null);
        }

        // Tính học phí chưa đóng (cho đồng bộ với Dashboard)
        var pendingTuition = await _context.TuitionFees
            .Where(t => t.StudentId == student.Id && !t.IsPaid)
            .SumAsync(t => t.Amount);
        
        ViewBag.PendingTuition = pendingTuition;

        return View(student);
    }

    // Xem danh sách sinh viên theo tiêu chí (Cư trú, An toàn)
    public async Task<IActionResult> List(string type, string value)
    {
        ViewBag.Type = type;
        ViewBag.Value = value;

        var query = _context.Students.AsQueryable();

        if (type == "Residence")
        {
            if (value == "All") 
            {
                ViewBag.Title = "Tất cả sinh viên";
            }
            else 
            {
                query = query.Where(s => s.ResidenceType == value);
                ViewBag.Title = $"Sinh viên - {value}";
            }
        }
        else if (type == "Safety")
        {
            query = query.Where(s => s.SafetyStatus == value);
            ViewBag.Title = $"Trạng thái: {value}";
        }

        var students = await query.OrderBy(s => s.FullName).ToListAsync();
        return View(students);
    }

    // Tìm kiếm sinh viên theo khu vực và loại cư trú
    public async Task<IActionResult> Search(string province, string ward, string residenceType)
    {
        var query = _context.Students.AsQueryable();
        
        var titleParts = new List<string>();

        if (!string.IsNullOrEmpty(province))
        {
            query = query.Where(s => s.Province != null && s.Province.Contains(province));
            titleParts.Add($"Khu vực: {province}");
        }

        if (!string.IsNullOrEmpty(ward))
        {
            query = query.Where(s => s.Ward != null && s.Ward.Contains(ward));
            titleParts.Add($"Xã/Phường: {ward}");
        }

        if (!string.IsNullOrEmpty(residenceType))
        {
            query = query.Where(s => s.ResidenceType == residenceType);
            titleParts.Add($"Loại cư trú: {residenceType}");
        }

        if (titleParts.Count == 0)
        {
            ViewBag.Title = "Tất cả sinh viên";
        }
        else
        {
            ViewBag.Title = "Tìm kiếm: " + string.Join(" - ", titleParts);
        }

        var students = await query.OrderBy(s => s.FullName).ToListAsync();
        return View("List", students);
    }

    // API lấy danh sách xã/phường theo tỉnh (cho dropdown)
    [HttpGet]
    public async Task<IActionResult> GetWards(string province)
    {
        if (string.IsNullOrEmpty(province))
        {
            return Json(new List<string>());
        }

        var wards = await _context.Students
            .Where(s => s.Province == province && !string.IsNullOrEmpty(s.Ward))
            .Select(s => s.Ward)
            .Distinct()
            .OrderBy(w => w)
            .ToListAsync();

        return Json(wards);
    }

    // Xem chi tiết theo tỉnh (hiển thị danh sách phường/xã luôn)
    public async Task<IActionResult> ByProvince(string province)
    {
        ViewBag.Province = province;
        
        var wards = await _context.Students
            .Where(s => s.Province == province)
            .GroupBy(s => s.Ward)
            .Select(g => new { Ward = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ToListAsync();
        
        ViewBag.Wards = wards;
        ViewBag.TotalInProvince = wards.Sum(d => d.Count);

        return View();
    }

    // Xem danh sách sinh viên theo phường/xã
    public async Task<IActionResult> ByWard(string province, string ward)
    {
        ViewBag.Province = province;
        ViewBag.Ward = ward;

        var students = await _context.Students
            .Where(s => s.Province == province && s.Ward == ward)
            .OrderBy(s => s.FullName)
            .ToListAsync();

        return View(students);
    }

    // Cảnh báo thiên tai
    public IActionResult EmergencyAlert()
    {
        return View();
    }

    // Gửi cảnh báo đến khu vực
    [HttpPost]
    public async Task<IActionResult> SendAlert(string province, string ward, string message)
    {
        var students = await _context.Students
            .Where(s => (string.IsNullOrEmpty(province) || s.Province == province) &&
                       (string.IsNullOrEmpty(ward) || s.Ward == ward))
            .ToListAsync();

        // Giả lập gửi thông báo (trong thực tế sẽ gửi Email/SMS)
        foreach(var student in students)
        {
            // Reset trạng thái để yêu cầu cập nhật
            student.SafetyStatus = "Chưa cập nhật";
        }
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã gửi cảnh báo đến {students.Count} sinh viên trong khu vực! Trạng thái an toàn đã được reset.";
        TempData["AlertedStudents"] = students.Count;
        TempData["AlertMessage"] = message;

        return RedirectToAction(nameof(EmergencyAlert));
    }

    // Cập nhật trạng thái an toàn (Giả lập sinh viên tự cập nhật)
    [HttpPost]
    public async Task<IActionResult> UpdateSafetyStatus(int studentId, string status)
    {
        var student = await _context.Students.FindAsync(studentId);
        if (student != null)
        {
            student.SafetyStatus = status;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index)); // Hoặc trang chi tiết
    }

    [HttpPost]
    public async Task<IActionResult> Chat([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest("Message cannot be empty");
        }

        var systemPrompt = "Bạn là một trợ lý ảo hữu ích dành cho sinh viên. Hãy trả lời ngắn gọn, thân thiện và tập trung vào vấn đề học tập, đời sống sinh viên.";
        var fullPrompt = $"{systemPrompt}\nSinh viên hỏi: {request.Message}";

        var response = await _aiService.GenerateResponseAsync(fullPrompt);
        return Ok(new { response });
    }
}

public class ChatRequest
{
    public string Message { get; set; } = string.Empty;
}
