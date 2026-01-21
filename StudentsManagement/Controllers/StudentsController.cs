using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentsManagement.Data;
using StudentsManagement.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;

namespace StudentsManagement.Controllers;

[Authorize]
public class StudentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public StudentsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
    {
        _context = context;
        _webHostEnvironment = webHostEnvironment;
    }

    // GET: Students
    public async Task<IActionResult> Index(string searchString, string sortOrder, string searchFaculty, string searchCourse, string searchClass, string searchProvince, double? minGPA, double? maxGPA, string safetyStatus)
    {
        ViewData["CurrentFilter"] = searchString;
        ViewData["CurrentFaculty"] = searchFaculty;
        ViewData["CurrentCourse"] = searchCourse;
        ViewData["CurrentClass"] = searchClass;
        ViewData["CurrentProvince"] = searchProvince;
        ViewData["CurrentMinGPA"] = minGPA;
        ViewData["CurrentMaxGPA"] = maxGPA;
        ViewData["CurrentSafetyStatus"] = safetyStatus;

        ViewData["NameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
        ViewData["CodeSortParm"] = sortOrder == "Code" ? "code_desc" : "Code";
        ViewData["GPASortParm"] = sortOrder == "GPA" ? "gpa_desc" : "GPA";

        // Lấy danh sách các lựa chọn cho Filter
        ViewBag.Faculties = await _context.Students.Select(s => s.Faculty).Distinct().ToListAsync();
        ViewBag.Courses = await _context.Students.Select(s => s.Course).Distinct().ToListAsync();
        ViewBag.Classes = await _context.Students.Select(s => s.Class).Distinct().ToListAsync();
        ViewBag.Provinces = await _context.Students.Where(s => !string.IsNullOrEmpty(s.Province)).Select(s => s.Province).Distinct().ToListAsync();

        var students = from s in _context.Students
                       select s;

        if (!string.IsNullOrEmpty(searchString))
        {
            students = students.Where(s => s.FullName.Contains(searchString)
                                   || s.StudentCode.Contains(searchString)
                                   || (s.Email != null && s.Email.Contains(searchString)));
        }

        if (!string.IsNullOrEmpty(searchFaculty))
        {
            students = students.Where(s => s.Faculty == searchFaculty);
        }

        if (!string.IsNullOrEmpty(searchCourse))
        {
            students = students.Where(s => s.Course == searchCourse);
        }

        if (!string.IsNullOrEmpty(searchClass))
        {
            students = students.Where(s => s.Class == searchClass);
        }

        if (!string.IsNullOrEmpty(searchProvince))
        {
            students = students.Where(s => s.Province == searchProvince);
        }

        if (minGPA.HasValue)
        {
            students = students.Where(s => s.GPA >= minGPA.Value);
        }

        if (maxGPA.HasValue)
        {
            students = students.Where(s => s.GPA < maxGPA.Value);
        }

        if (!string.IsNullOrEmpty(safetyStatus))
        {
            students = students.Where(s => s.SafetyStatus == safetyStatus);
        }

        // Logic hiển thị: Mặc định hiển thị tất cả sinh viên sắp xếp theo GPA giảm dần
        if (string.IsNullOrEmpty(sortOrder) && 
            string.IsNullOrEmpty(searchString) && 
            string.IsNullOrEmpty(searchFaculty) && 
            string.IsNullOrEmpty(searchCourse) && 
            string.IsNullOrEmpty(searchClass) &&
            string.IsNullOrEmpty(searchProvince) &&
            !minGPA.HasValue &&
            !maxGPA.HasValue)
        {
            students = students.OrderByDescending(s => s.GPA);
        }
        else
        {
            students = sortOrder switch
            {
                "name_desc" => students.OrderByDescending(s => s.FullName),
                "Code" => students.OrderBy(s => s.StudentCode),
                "code_desc" => students.OrderByDescending(s => s.StudentCode),
                "GPA" => students.OrderBy(s => s.GPA),
                "gpa_desc" => students.OrderByDescending(s => s.GPA),
                _ => students.OrderBy(s => s.FullName),
            };
        }

        return View(await students.ToListAsync());
    }

    // GET: Students/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var student = await _context.Students
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.CourseClass)
                    .ThenInclude(c => c!.Subject)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (student == null)
        {
            return NotFound();
        }

        return View(student);
    }

    // GET: Students/Create
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Students/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Id,StudentCode,FullName,DateOfBirth,Gender,IdentityCard,Email,PhoneNumber,Class,Course,Faculty,Status,GPA,TrainingPoint,AcademicAchievement,Province,Ward,Address,ResidenceType,PermanentAddress,EmergencyContact,GuardianName,DocumentPhotoPath,Notes,SafetyStatus,PhotoPath")] Student student, IFormFile? photoFile)
    {
        if (ModelState.IsValid)
        {
            if (photoFile != null && photoFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "students");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + photoFile.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await photoFile.CopyToAsync(fileStream);
                }
                student.PhotoPath = "/images/students/" + uniqueFileName;
            }

            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Thêm sinh viên thành công!";
            return RedirectToAction(nameof(Index));
        }
        return View(student);
    }

    // GET: Students/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var student = await _context.Students.FindAsync(id);
        if (student == null)
        {
            return NotFound();
        }
        return View(student);
    }

    // POST: Students/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, IFormFile? photoFile)
    {
        var studentToUpdate = await _context.Students.FindAsync(id);
        if (studentToUpdate == null)
        {
            return NotFound();
        }

        if (await TryUpdateModelAsync<Student>(
            studentToUpdate,
            "",
            s => s.StudentCode, s => s.FullName, s => s.DateOfBirth, s => s.Gender, 
            s => s.IdentityCard, s => s.Email, s => s.PhoneNumber, s => s.Class, 
            s => s.Course, s => s.Faculty, s => s.Status, s => s.GPA, 
            s => s.TrainingPoint, s => s.AcademicAchievement, s => s.Province, 
            s => s.Ward, s => s.Address, s => s.ResidenceType, s => s.PermanentAddress, 
            s => s.EmergencyContact, s => s.GuardianName, s => s.DocumentPhotoPath, 
            s => s.Notes, s => s.SafetyStatus, s => s.PhotoPath))
        {
            if (photoFile != null && photoFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "students");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + photoFile.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await photoFile.CopyToAsync(fileStream);
                }
                studentToUpdate.PhotoPath = "/images/students/" + uniqueFileName;
            }

            try
            {
                studentToUpdate.UpdatedDate = DateTime.Now;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Cập nhật sinh viên thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentExists(studentToUpdate.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }
        return View(studentToUpdate);
    }

    // GET: Students/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var student = await _context.Students
            .FirstOrDefaultAsync(m => m.Id == id);
        if (student == null)
        {
            return NotFound();
        }

        return View(student);
    }

    // POST: Students/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student != null)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Xóa sinh viên thành công!";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool StudentExists(int id)
    {
        return _context.Students.Any(e => e.Id == id);
    }

    // ===== TÍNH NĂNG NHẬP/XUẤT EXCEL =====

    public async Task<IActionResult> ExportToExcel()
    {
        var students = await _context.Students.ToListAsync();

        using (var workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add("Students");
            var currentRow = 1;

            // Header
            worksheet.Cell(currentRow, 1).Value = "Mã SV";
            worksheet.Cell(currentRow, 2).Value = "Họ và tên";
            worksheet.Cell(currentRow, 3).Value = "Ngày sinh";
            worksheet.Cell(currentRow, 4).Value = "Email";
            worksheet.Cell(currentRow, 5).Value = "SĐT";
            worksheet.Cell(currentRow, 6).Value = "Lớp";
            worksheet.Cell(currentRow, 7).Value = "GPA";
            worksheet.Cell(currentRow, 8).Value = "Địa chỉ";

            // Data
            foreach (var student in students)
            {
                currentRow++;
                worksheet.Cell(currentRow, 1).Value = student.StudentCode;
                worksheet.Cell(currentRow, 2).Value = student.FullName;
                worksheet.Cell(currentRow, 3).Value = student.DateOfBirth;
                worksheet.Cell(currentRow, 4).Value = student.Email;
                worksheet.Cell(currentRow, 5).Value = student.PhoneNumber;
                worksheet.Cell(currentRow, 6).Value = student.Class;
                worksheet.Cell(currentRow, 7).Value = student.GPA;
                worksheet.Cell(currentRow, 8).Value = student.Address;
            }

            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                var content = stream.ToArray();
                return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "DanhSachSinhVien.xlsx");
            }
        }
    }

    public IActionResult DownloadTemplate()
    {
        using (var workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add("Template");
            var currentRow = 1;

            // Header
            worksheet.Cell(currentRow, 1).Value = "Mã SV";
            worksheet.Cell(currentRow, 2).Value = "Họ và tên";
            worksheet.Cell(currentRow, 3).Value = "Ngày sinh";
            worksheet.Cell(currentRow, 4).Value = "Email";
            worksheet.Cell(currentRow, 5).Value = "SĐT";
            worksheet.Cell(currentRow, 6).Value = "Lớp";
            worksheet.Cell(currentRow, 7).Value = "GPA";
            worksheet.Cell(currentRow, 8).Value = "Địa chỉ";

            // Sample Data
            currentRow++;
            worksheet.Cell(currentRow, 1).Value = "SV999";
            worksheet.Cell(currentRow, 2).Value = "Nguyễn Văn Mẫu";
            worksheet.Cell(currentRow, 3).Value = new DateTime(2003, 1, 1);
            worksheet.Cell(currentRow, 4).Value = "mau@example.com";
            worksheet.Cell(currentRow, 5).Value = "0912345678";
            worksheet.Cell(currentRow, 6).Value = "CNTT-K20";
            worksheet.Cell(currentRow, 7).Value = 8.5;
            worksheet.Cell(currentRow, 8).Value = "Hà Nội";

            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                var content = stream.ToArray();
                return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MauNhapLieu.xlsx");
            }
        }
    }

    public IActionResult Import()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            ModelState.AddModelError("", "Vui lòng chọn file Excel");
            return View();
        }

        try
        {
            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                using (var workbook = new XLWorkbook(stream))
                {
                    var worksheet = workbook.Worksheet(1);
                    var range = worksheet.RangeUsed();
                    if (range == null)
                    {
                        ModelState.AddModelError("", "File Excel không có dữ liệu");
                        return View();
                    }
                    var rows = range.RowsUsed().Skip(1); // Skip header

                    foreach (var row in rows)
                    {
                        var student = new Student
                        {
                            StudentCode = row.Cell(1).GetValue<string>(),
                            FullName = row.Cell(2).GetValue<string>(),
                            DateOfBirth = row.Cell(3).GetValue<DateTime>(),
                            Email = row.Cell(4).GetValue<string>(),
                            PhoneNumber = row.Cell(5).GetValue<string>(),
                            Class = row.Cell(6).GetValue<string>(),
                            GPA = row.Cell(7).GetValue<double>(),
                            Address = row.Cell(8).GetValue<string>(),
                            Gender = "Nam", // Mặc định
                            Status = "Đang học"
                        };

                        _context.Students.Add(student);
                    }
                    await _context.SaveChangesAsync();
                }
            }
            TempData["SuccessMessage"] = "Nhập dữ liệu từ Excel thành công!";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", $"Lỗi khi nhập dữ liệu: {ex.Message}");
            return View();
        }
    }
}
