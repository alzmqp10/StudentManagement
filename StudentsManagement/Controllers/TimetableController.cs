using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentsManagement.Data;
using StudentsManagement.Models;

namespace StudentsManagement.Controllers
{
    [Authorize]
    public class TimetableController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public TimetableController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            List<CourseClass> classes = new List<CourseClass>();

            if (User.IsInRole("Admin"))
            {
                // Admin xem toàn bộ hoặc cần chức năng tìm kiếm (hiện tại lấy 50 lớp demo)
                classes = await _context.CourseClasses
                    .Include(c => c.Subject)
                    .Include(c => c.Lecturer)
                    .Take(50)
                    .ToListAsync();
                ViewBag.Role = "Admin";
            }
            else if (User.IsInRole("Lecturer"))
            {
                var lecturer = await _context.Lecturers.FirstOrDefaultAsync(l => l.Email == user.Email);
                if (lecturer != null)
                {
                    classes = await _context.CourseClasses
                        .Include(c => c.Subject)
                        .Where(c => c.LecturerId == lecturer.Id)
                        .ToListAsync();
                }
                ViewBag.Role = "Lecturer";
            }
            else // Student
            {
                var student = await _context.Students
                    .Include(s => s.Enrollments)
                        .ThenInclude(e => e.CourseClass)
                            .ThenInclude(c => c.Subject)
                    .Include(s => s.Enrollments)
                        .ThenInclude(e => e.CourseClass)
                            .ThenInclude(c => c.Lecturer)
                    .FirstOrDefaultAsync(s => s.Email == user.Email);

                if (student != null)
                {
                    classes = student.Enrollments
                        .Select(e => e.CourseClass)
                        .Where(c => c != null)
                        .ToList()!;
                }
                ViewBag.Role = "Student";
            }

            return View(classes);
        }
    }
}
