using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentsManagement.Models;

namespace StudentsManagement.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            context.Database.EnsureCreated();

            // Seed Roles
            string[] roleNames = { "Admin", "User", "Lecturer" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Seed Admin User
            var adminEmail = "admin@school.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                await userManager.CreateAsync(adminUser, "Admin@123");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // Seed Default User (Student)
            var userEmail = "student@school.com";
            var normalUser = await userManager.FindByEmailAsync(userEmail);
            if (normalUser == null)
            {
                normalUser = new IdentityUser { UserName = userEmail, Email = userEmail, EmailConfirmed = true };
                await userManager.CreateAsync(normalUser, "Student@123");
                await userManager.AddToRoleAsync(normalUser, "User");
            }

            // Dữ liệu mẫu - Tự động sinh dữ liệu liên kết
            var random = new Random();
            
            // 1. Định nghĩa các Khoa và Môn học tương ứng
            var faculties = new[]
            {
                new { Name = "Công nghệ thông tin", Code = "CNTT", Subjects = new[] { "Lập trình C#", "Cơ sở dữ liệu", "Mạng máy tính", "Trí tuệ nhân tạo", "Phát triển Web" } },
                new { Name = "Kinh tế", Code = "KT", Subjects = new[] { "Kinh tế vi mô", "Kinh tế vĩ mô", "Nguyên lý kế toán", "Marketing căn bản", "Quản trị học" } },
                new { Name = "Điện tử", Code = "DT", Subjects = new[] { "Mạch điện tử", "Vi xử lý", "Tín hiệu số", "Kỹ thuật robot", "Điện tử công suất" } },
                new { Name = "Xây dựng", Code = "XD", Subjects = new[] { "Cơ kết cấu", "Vật liệu xây dựng", "Trắc địa", "Kết cấu bê tông", "Cấp thoát nước" } },
                new { Name = "Ngoại ngữ", Code = "NN", Subjects = new[] { "Tiếng Anh giao tiếp", "Ngữ pháp tiếng Anh", "Dịch thuật", "Văn hóa Anh-Mỹ", "Tiếng Anh chuyên ngành" } },
                new { Name = "Du lịch", Code = "DL", Subjects = new[] { "Tổng quan du lịch", "Quản trị lữ hành", "Marketing du lịch", "Tâm lý du khách", "Địa lý du lịch" } },
                new { Name = "Luật", Code = "L", Subjects = new[] { "Luật hiến pháp", "Luật dân sự", "Luật hình sự", "Luật kinh tế", "Luật lao động" } },
                new { Name = "Sư phạm", Code = "SP", Subjects = new[] { "Tâm lý học giáo dục", "Giáo dục học", "Phương pháp dạy học", "Quản lý giáo dục", "Kỹ năng sư phạm" } }
            };

            // 2. Seed Lecturers (Giảng viên)
            // Tạo 3-5 giảng viên cho mỗi khoa
            var lecturers = new List<Lecturer>();
            int lecturerCount = 1;
            foreach (var faculty in faculties)
            {
                int numLecturers = random.Next(3, 6);
                for (int i = 0; i < numLecturers; i++)
                {
                    string lastName = GetRandomLastName(random);
                    string firstName = GetRandomFirstName(random);
                    lecturers.Add(new Lecturer
                    {
                        LecturerCode = $"GV{lecturerCount:D3}",
                        FullName = $"{lastName} {firstName}",
                        Email = $"gv{lecturerCount}@school.com",
                        PhoneNumber = $"09{random.Next(10000000, 99999999)}",
                        Department = faculty.Name
                    });
                    lecturerCount++;
                }
            }

            var existingLecturerEmails = context.Lecturers.Select(l => l.Email).ToHashSet();
            var newLecturers = lecturers.Where(l => !existingLecturerEmails.Contains(l.Email)).ToList();

            if (newLecturers.Any())
            {
                context.Lecturers.AddRange(newLecturers);
                context.SaveChanges();
            }

            // 3. Seed Subjects (Môn học)
            var subjects = new List<Subject>();
            int subjectCount = 1;
            foreach (var faculty in faculties)
            {
                foreach (var subName in faculty.Subjects)
                {
                    subjects.Add(new Subject
                    {
                        SubjectCode = $"{faculty.Code}{subjectCount:D3}",
                        SubjectName = subName,
                        Credits = random.Next(2, 5)
                    });
                    subjectCount++;
                }
            }

            var existingSubjectNames = context.Subjects.Select(s => s.SubjectName).ToHashSet();
            var newSubjects = subjects.Where(s => !existingSubjectNames.Contains(s.SubjectName)).ToList();

            if (newSubjects.Any())
            {
                context.Subjects.AddRange(newSubjects);
                context.SaveChanges();
            }

            // 4. Seed Students (Sinh viên)
            // Tạo sinh viên cho mỗi khoa, phân vào các lớp hành chính (Administrative Classes)
            var students = new List<Student>();
            int studentCount = 1;
            string[] courses = { "K18", "K19", "K20", "K21" };
            string[] classLetters = { "A", "B", "C" };

            foreach (var faculty in faculties)
            {
                // Mỗi khoa có khoảng 30-50 sinh viên
                int numStudents = random.Next(30, 51);
                
                for (int i = 0; i < numStudents; i++)
                {
                    string course = courses[random.Next(courses.Length)];
                    string classLetter = classLetters[random.Next(classLetters.Length)];
                    string className = $"{faculty.Code}-{course}{classLetter}"; // Ví dụ: CNTT-K19A

                    string lastName = GetRandomLastName(random);
                    string firstName = GetRandomFirstName(random);

                    students.Add(new Student
                    {
                        StudentCode = $"SV{studentCount:D4}",
                        FullName = $"{lastName} {firstName}",
                        DateOfBirth = new DateTime(random.Next(2000, 2005), random.Next(1, 13), random.Next(1, 29)),
                        Gender = random.Next(2) == 0 ? "Nam" : "Nữ",
                        IdentityCard = $"00120{random.Next(1000000, 9999999)}",
                        Email = $"sv{studentCount}@student.school.com",
                        PhoneNumber = $"03{random.Next(10000000, 99999999)}",
                        Class = className,
                        Course = course,
                        Faculty = faculty.Name,
                        Status = "Đang học",
                        GPA = Math.Round(random.NextDouble() * 4.0 + 5.0, 1), // 5.0 - 9.0
                        TrainingPoint = random.Next(60, 100),
                        AcademicAchievement = "Khá", // Sẽ cập nhật sau dựa trên GPA
                        Province = GetRandomProvince(random),
                        Ward = "Phường Trung tâm",
                        Address = "Khu đô thị Đại học",
                        ResidenceType = random.Next(2) == 0 ? "Ký túc xá" : "Ở trọ",
                        PermanentAddress = "Địa chỉ quê quán",
                        EmergencyContact = $"09{random.Next(10000000, 99999999)}",
                        Notes = "",
                        SafetyStatus = "An toàn"
                    });
                    studentCount++;
                }
            }

            // Cập nhật xếp loại
            foreach (var s in students)
            {
                if (s.GPA >= 9.0) s.AcademicAchievement = "Xuất sắc";
                else if (s.GPA >= 8.0) s.AcademicAchievement = "Giỏi";
                else if (s.GPA >= 6.5) s.AcademicAchievement = "Khá";
                else if (s.GPA >= 5.0) s.AcademicAchievement = "Trung bình";
                else s.AcademicAchievement = "Yếu";
            }

            // Thêm sinh viên đặc biệt: Phạm Văn Minh (Liên kết với tài khoản student@school.com)
            var minhEmail = "student@school.com";
            if (!students.Any(x => x.Email == minhEmail) && !context.Students.Any(x => x.Email == minhEmail))
            {
                students.Add(new Student
                {
                    StudentCode = "SV_PVMINH",
                    FullName = "Phạm Văn Minh",
                    DateOfBirth = new DateTime(2005, 1, 1),
                    Gender = "Nam",
                    IdentityCard = "001205000999",
                    Email = minhEmail,
                    PhoneNumber = "0999888777",
                    Class = "CNTT-QT01",
                    Course = "K2023",
                    Faculty = "Viện đào tạo quốc tế", // Đúng theo yêu cầu
                    Status = "Đang học",
                    GPA = 10.0, 
                    TrainingPoint = 100,
                    AcademicAchievement = "Xuất sắc",
                    Province = "Hà Nội",
                    Ward = "Hai Bà Trưng",
                    Address = "Hà Nội",
                    ResidenceType = "Ở cùng gia đình",
                    PermanentAddress = "Hà Nội",
                    EmergencyContact = "0912345678",
                    Notes = "Sinh viên Công nghệ thông tin - Viện đào tạo quốc tế",
                    SafetyStatus = "An toàn",
                    PhotoPath = "/images/AI.jpg" // Dùng tạm ảnh AI
                });
            }

            var existingStudentCodes = context.Students.Select(s => s.StudentCode).ToHashSet();
            var newStudents = students.Where(s => !existingStudentCodes.Contains(s.StudentCode)).ToList();

            if (newStudents.Any())
            {
                context.Students.AddRange(newStudents);
                context.SaveChanges();
            }

            // 5. Seed CourseClasses (Lớp học phần)
            // Tạo lớp học phần cho các môn học, gán giảng viên thuộc khoa tương ứng
            var courseClasses = new List<CourseClass>();
            var dbLecturers = context.Lecturers.ToList();
            var dbSubjects = context.Subjects.ToList();
            
            foreach (var faculty in faculties)
            {
                // Lấy giảng viên của khoa này
                var facultyLecturers = dbLecturers.Where(l => l.Department == faculty.Name).ToList();
                if (!facultyLecturers.Any()) continue;

                // Lấy môn học của khoa này (dựa trên tên môn học đã định nghĩa)
                var facultySubjects = dbSubjects.Where(s => faculty.Subjects.Contains(s.SubjectName)).ToList();

                foreach (var sub in facultySubjects)
                {
                    // Mỗi môn mở 1-2 lớp
                    int numClasses = random.Next(1, 3);
                    for (int i = 1; i <= numClasses; i++)
                    {
                        var lecturer = facultyLecturers[random.Next(facultyLecturers.Count)];
                        courseClasses.Add(new CourseClass
                        {
                            ClassCode = $"L{i:D2}-{sub.SubjectCode}",
                            SubjectId = sub.Id,
                            LecturerId = lecturer.Id,
                            Semester = "HK1",
                            SchoolYear = "2024-2025",
                            DayOfWeek = random.Next(2, 8), // 2-7 (Thu 2 - CN)
                            StartPeriod = random.Next(1, 10), // Tiet 1-9
                            EndPeriod = 0, // Will settle below
                            Room = $"P.{random.Next(1, 4)}{random.Next(0, 9):D2}"
                        });
                        // Fix EndPeriod
                        courseClasses.Last().EndPeriod = courseClasses.Last().StartPeriod + sub.Credits - 1;
                    }
                }
            }

            var existingClassCodes = context.CourseClasses.Select(c => c.ClassCode).ToHashSet();
            var newCourseClasses = courseClasses.Where(c => !existingClassCodes.Contains(c.ClassCode)).ToList();

            if (newCourseClasses.Any())
            {
                context.CourseClasses.AddRange(newCourseClasses);
                context.SaveChanges();
            }
            
            // UPDATE EXISTING CLASSES IF MISSING SCHEDULE
            var incompleteClasses = context.CourseClasses.Where(c => c.DayOfWeek == 0).ToList();
            if (incompleteClasses.Any())
            {
                foreach(var c in incompleteClasses)
                {
                    c.DayOfWeek = random.Next(2, 8);
                    c.StartPeriod = random.Next(1, 10);
                    c.EndPeriod = c.StartPeriod + 2; // Default duration 3
                    c.Room = $"P.{random.Next(1, 4)}{random.Next(0, 9):D2}";
                }
                context.SaveChanges();
            }

            // 6. Seed Enrollments (Đăng ký học)
            // Đăng ký sinh viên vào các lớp học phần thuộc khoa của họ
            var enrollments = new List<Enrollment>();
            var dbStudents = context.Students.ToList();
            var dbCourseClasses = context.CourseClasses.Include(c => c.Subject).ToList(); // Cần Include Subject để biết môn nào

            foreach (var courseClass in dbCourseClasses)
            {
                // Tìm khoa của môn học này (ngược lại từ danh sách faculties)
                var subjectName = courseClass.Subject?.SubjectName;
                var faculty = faculties.FirstOrDefault(f => f.Subjects.Contains(subjectName));
                
                if (faculty != null)
                {
                    // Lấy sinh viên thuộc khoa này
                    var facultyStudents = dbStudents.Where(s => s.Faculty == faculty.Name).ToList();
                    
                    // Chọn ngẫu nhiên 20-40 sinh viên để đăng ký vào lớp này
                    int numEnrollments = random.Next(20, 41);
                    // Đảm bảo không lấy quá số sinh viên hiện có
                    numEnrollments = Math.Min(numEnrollments, facultyStudents.Count);

                    // Shuffle sinh viên để lấy ngẫu nhiên
                    var shuffledStudents = facultyStudents.OrderBy(x => random.Next()).Take(numEnrollments).ToList();

                    foreach (var student in shuffledStudents)
                    {
                        // Kiểm tra xem sinh viên đã đăng ký lớp này chưa (dù mới tạo list nhưng check cho chắc logic)
                        if (!enrollments.Any(e => e.StudentId == student.Id && e.CourseClassId == courseClass.Id))
                        {
                            double process = Math.Round(random.NextDouble() * 5 + 5, 1); // 5-10
                            double midterm = Math.Round(random.NextDouble() * 5 + 5, 1);
                            double final = Math.Round(random.NextDouble() * 5 + 5, 1);
                            double avg = Math.Round(process * 0.2 + midterm * 0.3 + final * 0.5, 1);

                            enrollments.Add(new Enrollment
                            {
                                StudentId = student.Id,
                                CourseClassId = courseClass.Id,
                                ProcessScore = process,
                                MidtermScore = midterm,
                                FinalScore = final,
                                AverageScore = avg,
                                TeacherComment = avg >= 8.0 ? "Tốt" : (avg >= 5.0 ? "Đạt" : "Cần cố gắng")
                            });
                        }
                    }
                }
            }

            var existingEnrollmentKeys = context.Enrollments
                .Select(e => new { e.StudentId, e.CourseClassId })
                .ToList()
                .ToHashSet();

            var newEnrollments = enrollments
                .Where(e => !existingEnrollmentKeys.Contains(new { e.StudentId, e.CourseClassId }))
                .ToList();

            if (newEnrollments.Any())
            {
                context.Enrollments.AddRange(newEnrollments);
                context.SaveChanges();
            }

            // Ensure specific user 'student@school.com' has enrollments for Timetable demo
            var pvmStudent = context.Students.FirstOrDefault(s => s.Email == "student@school.com");
            if (pvmStudent != null)
            {
                // Cập nhật thông tin sinh viên đứng đầu toàn trường
                pvmStudent.GPA = 10.0;
                pvmStudent.TrainingPoint = 100;
                pvmStudent.AcademicAchievement = "Xuất sắc";
                
                // Fix Faculty to CNTT if not already
                if (pvmStudent.Faculty != "Công nghệ thông tin")
                {
                    pvmStudent.Faculty = "Công nghệ thông tin";
                }
                context.SaveChanges();

                // FORCE RESET: Remove existings to ensure clean IT schedule
                var existingEnrollments = context.Enrollments.Where(e => e.StudentId == pvmStudent.Id).ToList();
                context.Enrollments.RemoveRange(existingEnrollments);
                context.SaveChanges();

                // Pick IT course classes only
                var itSubjects = new[] { "Lập trình C#", "Cơ sở dữ liệu", "Mạng máy tính", "Trí tuệ nhân tạo", "Phát triển Web" };
                
                var targetClasses = dbCourseClasses
                    .Where(c => c.Subject != null && itSubjects.Contains(c.Subject.SubjectName))
                    .GroupBy(c => c.Subject!.SubjectName) // Ensure unique subjects
                    .Select(g => g.OrderBy(x => random.Next()).First()) // Pick random class for each subject
                    .ToList();
                
                foreach (var cls in targetClasses)
                {
                    context.Enrollments.Add(new Enrollment
                    {
                        StudentId = pvmStudent.Id,
                        CourseClassId = cls.Id,
                        ProcessScore = 10.0,
                        MidtermScore = 10.0,
                        FinalScore = 10.0,
                        AverageScore = 10.0,
                        TeacherComment = "Sinh viên xuất sắc toàn diện"
                    });
                }
                context.SaveChanges();
            }

            // 7. Seed TuitionFees (Học phí)
            // Thêm dữ liệu học phí mẫu cho sinh viên
            if (!context.TuitionFees.Any())
            {
                var tuitionFees = new List<TuitionFee>();
                var allDbStudents = context.Students.ToList();
                
                // Thêm học phí chi tiết cho Phạm Văn Minh
                var minhStudent = allDbStudents.FirstOrDefault(s => s.Email == "student@school.com");
                if (minhStudent != null)
                {
                    tuitionFees.Add(new TuitionFee
                    {
                        StudentId = minhStudent.Id,
                        Amount = 15000000,
                        Semester = "HK1",
                        SchoolYear = "2024-2025",
                        IsPaid = true,
                        PaymentDate = new DateTime(2024, 9, 15),
                        Notes = "Học phí HK1 - Đã đóng đủ"
                    });
                    
                    tuitionFees.Add(new TuitionFee
                    {
                        StudentId = minhStudent.Id,
                        Amount = 500000,
                        Semester = "HK1",
                        SchoolYear = "2024-2025",
                        IsPaid = false,
                        Notes = "Phí bảo hiểm y tế (Còn nợ)"
                    });

                    tuitionFees.Add(new TuitionFee
                    {
                        StudentId = minhStudent.Id,
                        Amount = 18500000,
                        Semester = "HK2",
                        SchoolYear = "2024-2025",
                        IsPaid = false,
                        Notes = "Học phí HK2 - Chưa đóng"
                    });
                }

                // Thêm học phí ngẫu nhiên cho các sinh viên khác
                var otherStudents = allDbStudents.Where(s => s.Email != "student@school.com").Take(50).ToList();
                foreach (var other in otherStudents)
                {
                    bool isPaid = random.Next(2) == 0;
                    tuitionFees.Add(new TuitionFee
                    {
                        StudentId = other.Id,
                        Amount = random.Next(5, 20) * 1000000, // 5tr - 20tr
                        Semester = "HK1",
                        SchoolYear = "2024-2025",
                        IsPaid = isPaid,
                        PaymentDate = isPaid ? new DateTime(2024, 10, random.Next(1, 30)) : null,
                        Notes = isPaid ? "Đã thanh toán" : "Cần thanh toán trước thi"
                    });
                }

                context.TuitionFees.AddRange(tuitionFees);
                context.SaveChanges();
            }
        }

        private static string GetRandomLastName(Random random)
        {
            string[] lastNames = { "Nguyễn", "Trần", "Lê", "Phạm", "Hoàng", "Huỳnh", "Phan", "Vũ", "Võ", "Đặng", "Bùi", "Đỗ", "Hồ", "Ngô", "Dương", "Lý" };
            return lastNames[random.Next(lastNames.Length)];
        }

        private static string GetRandomFirstName(Random random)
        {
            string[] firstNames = { "An", "Bình", "Cường", "Dũng", "Em", "Giang", "Hùng", "Hương", "Khánh", "Lan", "Minh", "Nam", "Oanh", "Phúc", "Quân", "Sơn", "Thảo", "Uyên", "Vinh", "Yến" };
            return firstNames[random.Next(firstNames.Length)];
        }

        private static string GetRandomProvince(Random random)
        {
            string[] provinces = { "Hà Nội", "Hồ Chí Minh", "Đà Nẵng", "Hải Phòng", "Cần Thơ", "Thái Nguyên", "Nam Định", "Thanh Hóa", "Nghệ An", "Hà Tĩnh", "Quảng Ninh", "Bắc Giang" };
            return provinces[random.Next(provinces.Length)];
        }
    }
}
