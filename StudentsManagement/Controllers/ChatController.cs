using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentsManagement.Data;
using StudentsManagement.Models;
using StudentsManagement.Services;

namespace StudentsManagement.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IAIService _aiService;

        public ChatController(ApplicationDbContext context, IAIService aiService)
        {
            _context = context;
            _aiService = aiService;
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Empty message");
            }

            try
            {
                var contextData = await BuildContextAsync();
                
                string roleInstruction;
                if (User.IsInRole("Admin"))
                {
                    roleInstruction = "BẠN LÀ TRỢ LÝ QUẢN TRỊ VIÊN (ADMIN). Bạn có quyền truy cập toàn bộ dữ liệu. Hãy giúp Admin quản lý hệ thống, tra cứu thông tin bất kỳ sinh viên nào, và đưa ra báo cáo tổng quan.";
                }
                else
                {
                    roleInstruction = "BẠN LÀ TRỢ LÝ RIÊNG CHO SINH VIÊN. Bạn chỉ biết thông tin của chính sinh viên này. Hãy đóng vai một người bạn đồng hành, nhắc nhở lịch học, điểm số và học phí. TUYỆT ĐỐI KHÔNG tiết lộ thông tin của sinh viên khác.";
                }

                var systemPrompt = $@"
{roleInstruction}

Nhiệm vụ của bạn là hỗ trợ người dùng dựa trên DỮ LIỆU ĐƯỢC CUNG CẤP bên dưới.

QUY TẮC QUAN TRỌNG:
1. Chỉ trả lời dựa trên thông tin trong phần 'CONTEXT_DATA'.
2. Văn phong lịch sự, ngắn gọn, chuyên nghiệp.
3. Người dùng hiện tại: {User.Identity?.Name}
4. Context Data chứa dữ liệu JSON. Hãy phân tích nó trước khi trả lời.

CONTEXT_DATA (JSON format):
{JsonSerializer.Serialize(contextData)}

USER_QUESTION:
{request.Message}
";

                var response = await _aiService.GenerateResponseAsync(systemPrompt);
                return Json(new { reply = response });
            }
            catch (Exception ex)
            {
                return Json(new { reply = $"Lỗi hệ thống: {ex.Message}" });
            }
        }

        private async Task<object> BuildContextAsync()
        {
            var userEmail = User.Identity?.Name;
            
            if (User.IsInRole("Admin"))
            {
                // ADMIN CONTEXT: Load almost everything (optimized selection)
                return new
                {
                    Role = "Admin",
                    SystemSummary = new 
                    {
                        TotalStudents = await _context.Students.CountAsync(),
                        TotalCourses = await _context.Subjects.CountAsync(),
                        TotalClasses = await _context.CourseClasses.CountAsync(),
                        TotalLecturers = await _context.Lecturers.CountAsync()
                    },
                    Students = await _context.Students.Select(s => new { s.Id, s.StudentCode, s.FullName, s.Email, Class = s.Class, s.Faculty }).ToListAsync(),
                    Lecturers = await _context.Lecturers.Select(l => new { l.FullName, l.Email, l.Department }).ToListAsync(),
                    RecentEnrollments = await _context.Enrollments
                        .Include(e => e.Student)
                        .Include(e => e.CourseClass).ThenInclude(c => c!.Subject)
                        .OrderByDescending(e => e.Id)
                        .Take(20) // Limit to last 20 events for context size
                        .Select(e => new { 
                            Student = e.Student!.FullName, 
                            Subject = e.CourseClass!.Subject!.SubjectName,
                            Score = e.AverageScore 
                        }).ToListAsync(),
                    CourseClasses = await _context.CourseClasses
                        .Include(c => c.Subject)
                        .Include(c => c.Lecturer)
                        .Select(c => new {
                            c.ClassCode,
                            Subject = c.Subject!.SubjectName,
                            Lecturer = c.Lecturer!.FullName,
                            c.Room,
                            Schedule = $"Thứ {c.DayOfWeek}, Tiết {c.StartPeriod}-{c.EndPeriod}"
                        }).ToListAsync()
                };
            }
            else
            {
                // STUDENT CONTEXT: Only their own data
                var student = await _context.Students
                    .FirstOrDefaultAsync(s => s.Email == userEmail);

                if (student == null) return new { Error = "Student profile not found" };

                var enrollments = await _context.Enrollments
                    .Where(e => e.StudentId == student.Id)
                    .Include(e => e.CourseClass).ThenInclude(c => c!.Subject)
                    .Include(e => e.CourseClass).ThenInclude(c => c!.Lecturer)
                    .Select(e => new {
                        Subject = e.CourseClass!.Subject!.SubjectName,
                        Credits = e.CourseClass.Subject.Credits,
                        Teacher = e.CourseClass.Lecturer!.FullName,
                        Scores = new { e.ProcessScore, e.MidtermScore, e.FinalScore, e.AverageScore },
                        Comment = e.TeacherComment
                    }).ToListAsync();
                
                var tuition = await _context.TuitionFees
                    .Where(t => t.StudentId == student.Id)
                    .Select(t => new { t.Semester, t.Amount, t.IsPaid })
                    .ToListAsync();

                return new
                {
                    Role = "Student",
                    Profile = new { student.StudentCode, student.FullName, Class = student.Class, student.Faculty, student.Email },
                    AcademicResults = enrollments,
                    TuitionFees = tuition
                };
            }
        }

        public class ChatRequest
        {
            public string Message { get; set; } = string.Empty;
        }
    }
}
