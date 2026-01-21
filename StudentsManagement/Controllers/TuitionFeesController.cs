using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentsManagement.Data;
using StudentsManagement.Models;
using StudentsManagement.Services;

namespace StudentsManagement.Controllers
{
    [Authorize]
    public class TuitionFeesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IAuditService _auditService;

        public TuitionFeesController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IAuditService auditService)
        {
            _context = context;
            _userManager = userManager;
            _auditService = auditService;
        }

        // GET: TuitionFees
        public async Task<IActionResult> Index(bool? isPaid)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            if (User.IsInRole("Admin"))
            {
                var allFees = _context.TuitionFees.Include(t => t.Student).AsQueryable();
                
                if (isPaid.HasValue)
                {
                    allFees = allFees.Where(t => t.IsPaid == isPaid.Value);
                    ViewData["IsPaidFilter"] = isPaid.Value;
                }

                return View(await allFees.ToListAsync());
            }
            else
            {
                // Student View
                var student = await _context.Students.FirstOrDefaultAsync(s => s.Email == currentUser.Email);
                if (student == null)
                {
                    return View(new List<TuitionFee>());
                }
                var myFees = _context.TuitionFees.Include(t => t.Student).Where(t => t.StudentId == student.Id);
                return View(await myFees.ToListAsync());
            }
        }

        // GET: TuitionFees/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var tuitionFee = await _context.TuitionFees
                .Include(t => t.Student)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (tuitionFee == null) return NotFound();

            // Authorization Check for Detail Access
            if (!User.IsInRole("Admin"))
            {
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser == null || tuitionFee.Student?.Email != currentUser.Email)
                {
                    return Forbid();
                }
            }

            return View(tuitionFee);
        }

        // GET: TuitionFees/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "FullName");
            return View();
        }

        // POST: TuitionFees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,StudentId,Amount,Semester,SchoolYear,IsPaid,PaymentDate,Notes")] TuitionFee tuitionFee)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tuitionFee);
                await _context.SaveChangesAsync();
                
                await _auditService.LogAsync(User.Identity?.Name ?? "Admin", "Create Tuition", $"Created tuition for StudentID {tuitionFee.StudentId}, Amount: {tuitionFee.Amount}", HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown");

                return RedirectToAction(nameof(Index));
            }
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "FullName", tuitionFee.StudentId);
            return View(tuitionFee);
        }

        // GET: TuitionFees/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var tuitionFee = await _context.TuitionFees.FindAsync(id);
            if (tuitionFee == null) return NotFound();
            
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "FullName", tuitionFee.StudentId);
            return View(tuitionFee);
        }

        // POST: TuitionFees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StudentId,Amount,Semester,SchoolYear,IsPaid,PaymentDate,Notes")] TuitionFee tuitionFee)
        {
            if (id != tuitionFee.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tuitionFee);
                    await _context.SaveChangesAsync();
                    await _auditService.LogAsync(User.Identity?.Name ?? "Admin", "Update Tuition", $"Updated tuition ID {id}", HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TuitionFeeExists(tuitionFee.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["StudentId"] = new SelectList(_context.Students, "Id", "FullName", tuitionFee.StudentId);
            return View(tuitionFee);
        }

        // GET: TuitionFees/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var tuitionFee = await _context.TuitionFees
                .Include(t => t.Student)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tuitionFee == null) return NotFound();

            return View(tuitionFee);
        }

        // POST: TuitionFees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tuitionFee = await _context.TuitionFees.FindAsync(id);
            if (tuitionFee != null)
            {
                _context.TuitionFees.Remove(tuitionFee);
                await _context.SaveChangesAsync();
                await _auditService.LogAsync(User.Identity?.Name ?? "Admin", "Delete Tuition", $"Deleted tuition ID {id}", HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown");
            }
            
            return RedirectToAction(nameof(Index));
        }

        private bool TuitionFeeExists(int id)
        {
            return _context.TuitionFees.Any(e => e.Id == id);
        }
    }
}
