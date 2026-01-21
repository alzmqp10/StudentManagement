using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentsManagement.Data;
using StudentsManagement.Services;
using Microsoft.AspNetCore.Authorization;

namespace StudentsManagement.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IAIService _aiService;

    public DashboardController(ApplicationDbContext context, IAIService aiService)
    {
        _context = context;
        _aiService = aiService;
    }

    public async Task<IActionResult> Index()
    {
        // Kiểm tra nếu là Sinh viên thì lấy dữ liệu cá nhân
        if (!User.IsInRole("Admin") && !User.IsInRole("Lecturer"))
        {
            var userEmail = User.Identity?.Name;
            if (!string.IsNullOrEmpty(userEmail))
            {
                var student = await _context.Students
                    .Include(s => s.Enrollments)
                    .ThenInclude(e => e.CourseClass)
                    .ThenInclude(c => c.Subject)
                    .FirstOrDefaultAsync(s => s.Email == userEmail);

                if (student != null)
                {
                    ViewBag.PersonalGPA = student.GPA ?? 0;
                    ViewBag.CompletedCredits = student.Enrollments
                        .Where(e => e.FinalScore >= 4.0) // Giả sử điểm >= 4 là qua môn
                        .Sum(e => e.CourseClass?.Subject?.Credits ?? 0);
                    
                    // Tính học phí chưa đóng (giả định có bảng TuitionFee hoặc tính theo tín chỉ chưa đóng)
                    // Hiện tại dùng placeholder nếu chưa có model TuitionFee liên kết chặt chẽ
                    var paidTuition = await _context.TuitionFees
                        .Where(t => t.StudentId == student.Id && t.IsPaid)
                        .SumAsync(t => t.Amount);

                    var pendingTuition = await _context.TuitionFees
                        .Where(t => t.StudentId == student.Id && !t.IsPaid)
                        .SumAsync(t => t.Amount);
                    
                    var totalCredits = student.Enrollments
                        .Sum(e => e.CourseClass?.Subject?.Credits ?? 0);
                        
                    // Tính trung bình học phí tín chỉ của các môn đã đăng ký (hoặc lấy mặc định nếu chưa đăng ký)
                    var avgCreditPrice = student.Enrollments.Any() 
                        ? student.Enrollments.Average(e => e.CourseClass?.Subject?.CreditPrice ?? 0)
                        : 450000;

                    ViewBag.PendingTuition = pendingTuition;
                    ViewBag.PaidTuition = paidTuition;
                    ViewBag.TotalCredits = totalCredits;
                    ViewBag.CreditPrice = avgCreditPrice;
                    ViewBag.StudentName = student.FullName;
                    ViewBag.PersonalSafetyStatus = student.SafetyStatus ?? "Chưa cập nhật";
                }
            }
        }

        var totalStudents = await _context.Students.CountAsync();
        var averageGPA = await _context.Students.AnyAsync() 
            ? await _context.Students.AverageAsync(s => s.GPA ?? 0) 
            : 0;

        // Thống kê tài chính cho Admin
        if (User.IsInRole("Admin"))
        {
             var totalPaid = await _context.TuitionFees.Where(t => t.IsPaid).SumAsync(t => t.Amount);
             var totalDebt = await _context.TuitionFees.Where(t => !t.IsPaid).SumAsync(t => t.Amount);
             ViewBag.SystemTotalPaid = totalPaid;
             ViewBag.SystemTotalDebt = totalDebt;
        }
        var excellentStudents = await _context.Students.CountAsync(s => s.GPA >= 8);
        var goodStudents = await _context.Students.CountAsync(s => s.GPA >= 6.5 && s.GPA < 8);
        var averageStudents = await _context.Students.CountAsync(s => s.GPA >= 5 && s.GPA < 6.5);
        var weakStudents = await _context.Students.CountAsync(s => s.GPA < 5);

        var topStudents = await _context.Students
            .OrderByDescending(s => s.GPA)
            .Take(5)
            .ToListAsync();

        // Thống kê an toàn
        ViewBag.SafeCount = await _context.Students.CountAsync(s => s.SafetyStatus == "An toàn");
        ViewBag.AffectedCount = await _context.Students.CountAsync(s => s.SafetyStatus == "Bị ảnh hưởng");
        ViewBag.UnknownCount = await _context.Students.CountAsync(s => s.SafetyStatus == "Chưa cập nhật");

        ViewBag.TotalStudents = totalStudents;
        ViewBag.AverageGPA = averageGPA;
        ViewBag.ExcellentStudents = excellentStudents;
        ViewBag.GoodStudents = goodStudents;
        ViewBag.AverageStudents = averageStudents;
        ViewBag.WeakStudents = weakStudents;
        ViewBag.TopStudents = topStudents;

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Chat([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest("Message cannot be empty");
        }

        string systemPrompt;
        string contextData;

        if (User.IsInRole("Admin"))
        {
            // Lấy dữ liệu thống kê cơ bản để cung cấp ngữ cảnh cho AI
            var totalStudents = await _context.Students.CountAsync();
            var excellentCount = await _context.Students.CountAsync(s => s.GPA >= 8);
            var weakCount = await _context.Students.CountAsync(s => s.GPA < 5);

            contextData = $"Hiện tại hệ thống có {totalStudents} sinh viên. Trong đó có {excellentCount} sinh viên Giỏi và {weakCount} sinh viên Yếu.";
            
            systemPrompt = "Bạn là một trợ lý ảo thông minh dành cho Quản trị viên trường học (Admin). " +
                           "Hình đại diện của bạn là một cô gái Anime Chibi dễ thương, năng động. " +
                           "Hãy trả lời một cách chuyên nghiệp nhưng vẫn giữ nét vui tươi, thân thiện. " +
                           "Nhiệm vụ của bạn là hỗ trợ phân tích dữ liệu và quản lý sinh viên. " +
                           $"Dữ liệu thực tế hiện tại: {contextData}";
        }
        else
        {
            // Logic cho Student (và các role khác)
            var email = User.Identity?.Name;
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Email == email);
            
            if (student != null)
            {
                contextData = $"Thông tin sinh viên: Tên: {student.FullName}, GPA: {student.GPA}, Lớp: {student.Class}, Khoa: {student.Faculty}, Xếp loại: {student.AcademicAchievement}, Tình trạng: {student.Status}.";
                
                // Tính toán các chỉ số bổ sung cho Chat context
                var completedCredits = student.Enrollments
                    .Where(e => e.FinalScore >= 4.0)
                    .Sum(e => e.CourseClass?.Subject?.Credits ?? 0);
                
                // Giả định học phí chưa đóng
                // Ở đây ta chưa có relation trực tiếp TuitionFees trong model Student ở Chat action, nên sẽ query nhẹ hoặc giả định
                // Để tối ưu, ta query TuitionFees
                var pendingTuition = await _context.TuitionFees
                    .Where(t => t.StudentId == student.Id && !t.IsPaid)
                    .SumAsync(t => t.Amount);

                contextData += $" Số tín chỉ tích lũy: {completedCredits}. Học phí chưa đóng: {pendingTuition:N0} VNĐ. Trạng thái an toàn: {student.SafetyStatus ?? "Chưa cập nhật"}.";
            }
            else
            {
                contextData = "Không tìm thấy thông tin chi tiết về sinh viên này.";
            }

            systemPrompt = "Bạn là một trợ lý ảo thông minh, thân thiện dành riêng cho Sinh viên. " +
                           "Hình đại diện của bạn là một cô gái Anime Chibi dễ thương. " +
                           "Hãy xưng hô là 'mình' và gọi người dùng là 'bạn'. " +
                           "Nhiệm vụ của bạn là động viên, nhắc nhở học tập và giải đáp thắc mắc về thông tin cá nhân của sinh viên. " +
                           $"Dữ liệu của sinh viên hiện tại: {contextData}";
        }
        
        var fullPrompt = $"{systemPrompt}\nNgười dùng hỏi: {request.Message}";

        var response = await _aiService.GenerateResponseAsync(fullPrompt);
        return Ok(new { response });
    }
}
