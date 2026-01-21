using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentsManagement.Data;

namespace StudentsManagement.Controllers;

public class AnalyticsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AnalyticsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Trang chính - Analytics Dashboard
    public async Task<IActionResult> Index()
    {
        // Thống kê tổng quan
        ViewBag.TotalStudents = await _context.Students.CountAsync();
        ViewBag.AverageGPA = await _context.Students.AnyAsync() 
            ? await _context.Students.AverageAsync(s => s.GPA ?? 0) 
            : 0;
        
        // Thống kê theo học lực
        ViewBag.ExcellentStudents = await _context.Students.CountAsync(s => s.AcademicAchievement == "Xuất sắc");
        ViewBag.GoodStudents = await _context.Students.CountAsync(s => s.AcademicAchievement == "Giỏi");
        ViewBag.FairStudents = await _context.Students.CountAsync(s => s.AcademicAchievement == "Khá");
        ViewBag.AverageStudents = await _context.Students.CountAsync(s => s.AcademicAchievement == "Trung bình");
        ViewBag.WeakStudents = await _context.Students.CountAsync(s => s.AcademicAchievement == "Yếu" || s.AcademicAchievement == "Kém");

        // Thống kê theo khóa
        var studentsByCourse = await _context.Students
            .GroupBy(s => s.Course)
            .Select(g => new { Course = g.Key, Count = g.Count() })
            .ToListAsync();
        ViewBag.StudentsByCourse = studentsByCourse;

        // Thống kê theo khoa
        var studentsByFaculty = await _context.Students
            .GroupBy(s => s.Faculty)
            .Select(g => new { Faculty = g.Key, Count = g.Count() })
            .ToListAsync();
        ViewBag.StudentsByFaculty = studentsByFaculty;

        // Thống kê theo trạng thái
        var studentsByStatus = await _context.Students
            .GroupBy(s => s.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();
        ViewBag.StudentsByStatus = studentsByStatus;

        // Thống kê theo tỉnh
        var studentsByProvince = await _context.Students
            .GroupBy(s => s.Province)
            .Select(g => new { Province = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(10)
            .ToListAsync();
        ViewBag.StudentsByProvince = studentsByProvince;

        // Thống kê theo loại cư trú
        var studentsByResidence = await _context.Students
            .GroupBy(s => s.ResidenceType)
            .Select(g => new { ResidenceType = g.Key, Count = g.Count() })
            .ToListAsync();
        ViewBag.StudentsByResidence = studentsByResidence;

        // ===== THỐNG KÊ ĐÀO TẠO (MỚI) =====
        
        // 1. Số lượng tổng quan
        ViewBag.TotalClasses = await _context.CourseClasses.CountAsync();
        ViewBag.TotalSubjects = await _context.Subjects.CountAsync();
        ViewBag.TotalLecturers = await _context.Lecturers.CountAsync();

        // 2. Sĩ số trung bình
        ViewBag.AverageClassSize = await _context.CourseClasses.AnyAsync()
            ? Math.Round(await _context.CourseClasses.Select(c => c.Enrollments.Count).AverageAsync(), 1)
            : 0;

        // 3. Top môn học đông sinh viên nhất
        // Lưu ý: Cần GroupBy theo tên môn học vì một môn có thể có nhiều lớp học phần
        // Sử dụng Null-conditional operator (?) và null-coalescing operator (??) để xử lý null
        var allClassCourse = await _context.CourseClasses
             .Include(c => c.Subject)
             .Include(c => c.Enrollments)
             .ToListAsync();

        var topSubjects = allClassCourse
            .Select(c => new
            {
                SubjectName = c.Subject?.SubjectName ?? "Unknown",
                StudentCount = c.Enrollments?.Count ?? 0
            })
            .ToList(); // Lấy về client để group vì EF Core 3.x/5.x có thể hạn chế GroupBy phức tạp, nhưng ở đây dùng .NET mới vẫn an toàn nếu làm đơn giản. 
                            // Tuy nhiên để chắc chắn với SQLite, ta lấy data cần thiết rồi xử lý.
        
        ViewBag.TopSubjects = topSubjects
            .GroupBy(x => x.SubjectName)
            .Select(g => new { 
                SubjectName = g.Key, 
                TotalStudents = g.Sum(x => x.StudentCount) 
            })
            .OrderByDescending(x => x.TotalStudents)
            .Take(5)
            .ToList();

        // 4. Giảng viên dạy nhiều lớp nhất
        var allLecturers = await _context.CourseClasses
            .Include(c => c.Lecturer)
            .ToListAsync();
            
        var topLecturers = allLecturers
            .GroupBy(c => c.Lecturer?.FullName ?? "Unknown")
            .Select(g => new { 
                LecturerName = g.Key, 
                ClassCount = g.Count() 
            })
            .OrderByDescending(x => x.ClassCount)
            .Take(5)
            .ToList();
        ViewBag.TopLecturers = topLecturers;

        return View();
    }

    // Thống kê theo học lực
    public async Task<IActionResult> ByAchievement()
    {
        var students = await _context.Students
            .OrderByDescending(s => s.GPA)
            .ToListAsync();
        
        return View(students);
    }

    // Thống kê theo khóa
    public async Task<IActionResult> ByCourse()
    {
        var students = await _context.Students
            .OrderBy(s => s.Course)
            .ThenBy(s => s.Class)
            .ToListAsync();
        
        return View(students);
    }

    // Thống kê theo địa lý
    public async Task<IActionResult> ByLocation()
    {
        var students = await _context.Students
            .OrderBy(s => s.Province)
            .ToListAsync();
        
        return View(students);
    }

    // API lấy danh sách sinh viên chi tiết cho Modal
    [HttpGet]
    public async Task<IActionResult> GetStudentsDetail(string type, string value)
    {
        var query = _context.Students.AsQueryable();

        switch (type)
        {
            case "Achievement":
                if (value == "Yếu/Kém")
                {
                    query = query.Where(s => s.AcademicAchievement == "Yếu" || s.AcademicAchievement == "Kém");
                }
                else
                {
                    query = query.Where(s => s.AcademicAchievement == value);
                }
                break;
            case "Course":
                query = query.Where(s => s.Course == value);
                break;
            case "Faculty":
                query = query.Where(s => s.Faculty == value);
                break;
            case "Province":
                query = query.Where(s => s.Province == value);
                break;
            case "Residence":
                if (value == "Chưa cập nhật")
                {
                    query = query.Where(s => string.IsNullOrEmpty(s.ResidenceType));
                }
                else
                {
                    query = query.Where(s => s.ResidenceType == value);
                }
                break;
        }

        var students = await query
            .OrderByDescending(s => s.GPA)
            .ToListAsync();

        return PartialView("_StudentListPartial", students);
    }
}
