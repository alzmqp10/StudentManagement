using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentsManagement.Data;
using StudentsManagement.Models;

namespace StudentsManagement.Controllers
{
    [Authorize]
    public class CourseClassesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CourseClassesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: CourseClasses
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.CourseClasses.AsNoTracking().Include(c => c.Lecturer).Include(c => c.Subject);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: CourseClasses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var courseClass = await _context.CourseClasses
                .AsNoTracking()
                .Include(c => c.Lecturer)
                .Include(c => c.Subject)
                .Include(c => c.Enrollments)
                    .ThenInclude(e => e.Student)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (courseClass == null)
            {
                return NotFound();
            }

            return View(courseClass);
        }

        // GET: CourseClasses/EnrollStudents/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EnrollStudents(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var courseClass = await _context.CourseClasses
                .Include(c => c.Subject)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (courseClass == null)
            {
                return NotFound();
            }

            // Get students NOT already enrolled in this class
            var enrolledStudentIds = await _context.Enrollments
                .Where(e => e.CourseClassId == id)
                .Select(e => e.StudentId)
                .ToListAsync();

            var availableStudents = await _context.Students
                .Where(s => !enrolledStudentIds.Contains(s.Id))
                .ToListAsync();

            ViewBag.CourseClass = courseClass;
            return View(availableStudents);
        }

        // POST: CourseClasses/EnrollStudents/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EnrollStudents(int id, int[] studentIds)
        {
            if (studentIds != null && studentIds.Length > 0)
            {
                foreach (var studentId in studentIds)
                {
                    var enrollment = new Enrollment
                    {
                        CourseClassId = id,
                        StudentId = studentId
                    };
                    _context.Enrollments.Add(enrollment);
                }
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Details), new { id = id });
        }

        // GET: CourseClasses/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["LecturerId"] = new SelectList(_context.Lecturers, "Id", "Email");
            ViewData["SubjectId"] = new SelectList(_context.Subjects, "Id", "SubjectCode");
            return View();
        }

        // POST: CourseClasses/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,ClassCode,SubjectId,LecturerId,Semester,SchoolYear,Room,DayOfWeek,StartPeriod,EndPeriod,MaxCapacity")] CourseClass courseClass)
        {
            if (ModelState.IsValid)
            {
                // Check if room is occupied
                if (courseClass.DayOfWeek > 0 && !string.IsNullOrEmpty(courseClass.Room))
                {
                    var conflict = await _context.CourseClasses
                        .AnyAsync(c => c.Semester == courseClass.Semester
                            && c.SchoolYear == courseClass.SchoolYear
                            && c.DayOfWeek == courseClass.DayOfWeek
                            && c.Room == courseClass.Room
                            && ((c.StartPeriod <= courseClass.EndPeriod && c.StartPeriod >= courseClass.StartPeriod) ||
                                (c.EndPeriod >= courseClass.StartPeriod && c.EndPeriod <= courseClass.EndPeriod)));
                    
                    if(conflict) {
                        ModelState.AddModelError("", "Phòng học này đã có lớp trong khung giờ này.");
                         ViewData["LecturerId"] = new SelectList(_context.Lecturers, "Id", "Email", courseClass.LecturerId);
                         ViewData["SubjectId"] = new SelectList(_context.Subjects, "Id", "SubjectCode", courseClass.SubjectId);
                         return View(courseClass);
                    }
                }

                _context.Add(courseClass);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["LecturerId"] = new SelectList(_context.Lecturers, "Id", "Email", courseClass.LecturerId);
            ViewData["SubjectId"] = new SelectList(_context.Subjects, "Id", "SubjectCode", courseClass.SubjectId);
            return View(courseClass);
        }

        // GET: CourseClasses/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var courseClass = await _context.CourseClasses.FindAsync(id);
            if (courseClass == null)
            {
                return NotFound();
            }
            ViewData["LecturerId"] = new SelectList(_context.Lecturers, "Id", "Email", courseClass.LecturerId);
            ViewData["SubjectId"] = new SelectList(_context.Subjects, "Id", "SubjectCode", courseClass.SubjectId);
            return View(courseClass);
        }

        // POST: CourseClasses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ClassCode,SubjectId,LecturerId,Semester,SchoolYear,Room,DayOfWeek,StartPeriod,EndPeriod,MaxCapacity")] CourseClass courseClass)
        {
            if (id != courseClass.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Check if room is occupied
                if (courseClass.DayOfWeek > 0 && !string.IsNullOrEmpty(courseClass.Room))
                {
                    var conflict = await _context.CourseClasses
                        .AnyAsync(c => c.Id != courseClass.Id
                            && c.Semester == courseClass.Semester
                            && c.SchoolYear == courseClass.SchoolYear
                            && c.DayOfWeek == courseClass.DayOfWeek
                            && c.Room == courseClass.Room
                            && ((c.StartPeriod <= courseClass.EndPeriod && c.StartPeriod >= courseClass.StartPeriod) ||
                                (c.EndPeriod >= courseClass.StartPeriod && c.EndPeriod <= courseClass.EndPeriod)));
                    
                    if(conflict) {
                        ModelState.AddModelError("", "Phòng học này đã có lớp trong khung giờ này.");
                         ViewData["LecturerId"] = new SelectList(_context.Lecturers, "Id", "Email", courseClass.LecturerId);
                         ViewData["SubjectId"] = new SelectList(_context.Subjects, "Id", "SubjectCode", courseClass.SubjectId);
                         return View(courseClass);
                    }
                }

                try
                {
                    _context.Update(courseClass);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CourseClassExists(courseClass.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["LecturerId"] = new SelectList(_context.Lecturers, "Id", "Email", courseClass.LecturerId);
            ViewData["SubjectId"] = new SelectList(_context.Subjects, "Id", "SubjectCode", courseClass.SubjectId);
            return View(courseClass);
        }

        // GET: CourseClasses/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var courseClass = await _context.CourseClasses
                .Include(c => c.Lecturer)
                .Include(c => c.Subject)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (courseClass == null)
            {
                return NotFound();
            }

            return View(courseClass);
        }

        // POST: CourseClasses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var courseClass = await _context.CourseClasses.FindAsync(id);
            if (courseClass != null)
            {
                _context.CourseClasses.Remove(courseClass);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CourseClassExists(int id)
        {
            return _context.CourseClasses.Any(e => e.Id == id);
        }
    }
}
