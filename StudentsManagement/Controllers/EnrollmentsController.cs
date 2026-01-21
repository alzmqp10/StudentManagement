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
using StudentsManagement.Services;

namespace StudentsManagement.Controllers
{
    [Authorize]
    public class EnrollmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;

        public EnrollmentsController(ApplicationDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        // GET: Enrollments
        public async Task<IActionResult> Index()
        {
            IQueryable<Enrollment> enrollmentsQuery = _context.Enrollments.AsNoTracking().Include(e => e.CourseClass).ThenInclude(c => c!.Subject).Include(e => e.Student);

            if (!User.IsInRole("Admin"))
            {
                // Filter for current student
                var student = await _context.Students.FirstOrDefaultAsync(s => s.Email == User.Identity!.Name);
                if (student != null)
                {
                    enrollmentsQuery = enrollmentsQuery.Where(e => e.StudentId == student.Id);
                }
                else
                {
                    return View(new List<Enrollment>());
                }
            }
            return View(await enrollmentsQuery.ToListAsync());
        }

        // GET: Enrollments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var enrollment = await _context.Enrollments
                .AsNoTracking()
                .Include(e => e.CourseClass)
                .Include(e => e.Student)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (enrollment == null) return NotFound();

            if (!User.IsInRole("Admin") && enrollment.Student?.Email != User.Identity?.Name)
            {
                return Forbid();
            }

            return View(enrollment);
        }

        // GET: Enrollments/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["CourseClassId"] = new SelectList(_context.CourseClasses, "Id", "ClassCode");
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "Email");
            return View();
        }

        // POST: Enrollments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,StudentId,CourseClassId,ProcessScore,MidtermScore,FinalScore,AverageScore,TeacherComment")] Enrollment enrollment)
        {
            if (ModelState.IsValid)
            {
                // 1. Validate Duplicate
                if (_context.Enrollments.Any(e => e.StudentId == enrollment.StudentId && e.CourseClassId == enrollment.CourseClassId))
                {
                    ModelState.AddModelError("", "Sinh viên này đã được đăng ký và lớp học phần này.");
                    ReloadViewData(enrollment);
                    return View(enrollment);
                }

                // 2. Validate Capacity
                var courseClass = await _context.CourseClasses
                    .Include(c => c.Enrollments)
                    .Include(c => c.Subject)
                    .FirstOrDefaultAsync(c => c.Id == enrollment.CourseClassId);

                if (courseClass == null) return NotFound();

                if (courseClass.Enrollments != null && courseClass.Enrollments.Count >= courseClass.MaxCapacity)
                {
                    ModelState.AddModelError("", $"Lớp học phần này đã đầy (Sĩ số: {courseClass.Enrollments.Count}/{courseClass.MaxCapacity}).");
                    ReloadViewData(enrollment);
                    return View(enrollment);
                }

                // 3. Validate Prerequisites
                if (courseClass.Subject?.PrerequisiteSubjectId != null)
                {
                    // Check if student has passed the prerequisite
                    var prereqId = courseClass.Subject.PrerequisiteSubjectId;
                    var hasPassedPrereq = await _context.Enrollments
                        .Include(e => e.CourseClass)
                        .AnyAsync(e => e.StudentId == enrollment.StudentId 
                                       && e.CourseClass!.SubjectId == prereqId 
                                       && e.AverageScore >= 4.0); // Assuming 4.0 is pass

                    if (!hasPassedPrereq)
                    {
                        var prereqSubject = await _context.Subjects.FindAsync(prereqId);
                        ModelState.AddModelError("", $"Sinh viên chưa hoàn thành môn tiên quyết: {prereqSubject?.SubjectName ?? "Unknown"}.");
                        ReloadViewData(enrollment);
                        return View(enrollment);
                    }
                }

                // Calculate Score
                if (enrollment.ProcessScore.HasValue && enrollment.MidtermScore.HasValue && enrollment.FinalScore.HasValue)
                {
                    enrollment.AverageScore = Math.Round(enrollment.ProcessScore.Value * 0.2 + enrollment.MidtermScore.Value * 0.3 + enrollment.FinalScore.Value * 0.5, 2);
                }

                _context.Add(enrollment);
                await _context.SaveChangesAsync();
                
                 // Recalculate Student GPA & Status
                await UpdateStudentAcademicStatus(enrollment.StudentId);

                await _auditService.LogAsync(User.Identity?.Name ?? "Admin", "Enroll Student", $"Enrolled StudentID {enrollment.StudentId} to Class {courseClass.ClassCode}", HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown");

                return RedirectToAction(nameof(Index));
            }
            ReloadViewData(enrollment);
            return View(enrollment);
        }

        private void ReloadViewData(Enrollment enrollment)
        {
             ViewData["CourseClassId"] = new SelectList(_context.CourseClasses, "Id", "ClassCode", enrollment.CourseClassId);
             ViewData["StudentId"] = new SelectList(_context.Students, "Id", "Email", enrollment.StudentId);
        }

        private async Task UpdateStudentAcademicStatus(int studentId)
        {
            var student = await _context.Students
                .Include(s => s.Enrollments)
                .ThenInclude(e => e.CourseClass)
                .ThenInclude(c => c.Subject)
                .FirstOrDefaultAsync(s => s.Id == studentId);

            if (student == null) return;

            // Calculate GPA (Average of AverageScore weighted by Credits)
            // Note: Simple average for now, ideally should be weighted by Credits
            // weighted GPA = Sum(Score * Credits) / Sum(Credits)
            
            double totalWeightedScore = 0;
            int totalCredits = 0;
            
            // Only count courses with valid scores
            var validEnrollments = student.Enrollments.Where(e => e.AverageScore.HasValue);

            foreach (var enr in validEnrollments)
            {
                int credits = enr.CourseClass?.Subject?.Credits ?? 0;
                // If credits is 0 (missing data), treat as equal weight or skip? Let's assume weight 1 or skip. 
                // Better to use actual credits.
                if (credits > 0)
                {
                    totalWeightedScore += (enr.AverageScore!.Value * credits);
                    totalCredits += credits;
                }
            }

            if (totalCredits > 0)
            {
                student.GPA = Math.Round(totalWeightedScore / totalCredits, 2);
            }
            else
            {
                 // Fallback to simple average if no credits info or no enrollments
                if (validEnrollments.Any())
                {
                    student.GPA = Math.Round(validEnrollments.Average(e => e.AverageScore!.Value), 2);
                }
                else
                {
                    student.GPA = 0; // Or keep existing?
                }
            }
            
            // Update Classification
            if (student.GPA >= 9.0) student.AcademicAchievement = "Xuất sắc";
            else if (student.GPA >= 8.0) student.AcademicAchievement = "Giỏi";
            else if (student.GPA >= 6.5) student.AcademicAchievement = "Khá";
            else if (student.GPA >= 5.0) student.AcademicAchievement = "Trung bình";
            else student.AcademicAchievement = "Yếu";

            _context.Update(student);
            await _context.SaveChangesAsync();
        }

        // GET: Enrollments/Edit/5
        [Authorize(Roles = "Admin,Lecturer")] 
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null) return NotFound();
            
            ViewData["CourseClassId"] = new SelectList(_context.CourseClasses, "Id", "ClassCode", enrollment.CourseClassId);
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "Email", enrollment.StudentId);
            return View(enrollment);
        }

        // POST: Enrollments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Lecturer")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StudentId,CourseClassId,ProcessScore,MidtermScore,FinalScore,AverageScore,TeacherComment")] Enrollment enrollment)
        {
            if (id != enrollment.Id) return NotFound();

            // Secure Edit: Fetch existing record
            var existingEnrollment = await _context.Enrollments.FindAsync(id);
            if (existingEnrollment == null) return NotFound();

            // Clear validation for fields we don't want to update/validate from user input (if any)
            // But usually we just ignore them during copy.

            if (ModelState.IsValid)
            {
                try
                {
                    // Only update editable fields (Grades & Comment)
                    existingEnrollment.ProcessScore = enrollment.ProcessScore;
                    existingEnrollment.MidtermScore = enrollment.MidtermScore;
                    existingEnrollment.FinalScore = enrollment.FinalScore;
                    existingEnrollment.TeacherComment = enrollment.TeacherComment;

                    if (existingEnrollment.ProcessScore.HasValue && existingEnrollment.MidtermScore.HasValue && existingEnrollment.FinalScore.HasValue)
                    {
                        existingEnrollment.AverageScore = Math.Round(existingEnrollment.ProcessScore.Value * 0.2 + existingEnrollment.MidtermScore.Value * 0.3 + existingEnrollment.FinalScore.Value * 0.5, 2);
                    }
                    else
                    {
                        existingEnrollment.AverageScore = null;
                    }

                    _context.Update(existingEnrollment);
                    await _context.SaveChangesAsync();
                    
                    // Recalculate Student GPA & Status
                    await UpdateStudentAcademicStatus(existingEnrollment.StudentId);

                    await _auditService.LogAsync(User.Identity?.Name ?? "User", "Update Grade", $"Updated grade for EnrollmentID {id}", HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EnrollmentExists(enrollment.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ReloadViewData(enrollment);
            return View(enrollment);
        }

        // GET: Enrollments/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var enrollment = await _context.Enrollments
                .Include(e => e.CourseClass)
                .Include(e => e.Student)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (enrollment == null) return NotFound();

            return View(enrollment);
        }

        // POST: Enrollments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment != null)
            {
                var studentId = enrollment.StudentId;
                _context.Enrollments.Remove(enrollment);
                await _context.SaveChangesAsync();
                
                // Recalculate Student GPA
                await UpdateStudentAcademicStatus(studentId);

                await _auditService.LogAsync(User.Identity?.Name ?? "Admin", "Delete Enrollment", $"Deleted EnrollmentID {id}", HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown");
            }

            return RedirectToAction(nameof(Index));
        }

        private bool EnrollmentExists(int id)
        {
            return _context.Enrollments.Any(e => e.Id == id);
        }
    }
}
