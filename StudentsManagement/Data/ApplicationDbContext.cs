using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using StudentsManagement.Models;

namespace StudentsManagement.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students { get; set; } = default!;
    public DbSet<Subject> Subjects { get; set; } = default!;
    public DbSet<Lecturer> Lecturers { get; set; } = default!;
    public DbSet<CourseClass> CourseClasses { get; set; } = default!;
    public DbSet<Enrollment> Enrollments { get; set; } = default!;
    public DbSet<TuitionFee> TuitionFees { get; set; } = default!;
    public DbSet<AuditLog> AuditLogs { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Cấu hình Subject tự tham chiếu (Prerequisite)
        modelBuilder.Entity<Subject>()
            .HasOne(s => s.PrerequisiteSubject)
            .WithMany()
            .HasForeignKey(s => s.PrerequisiteSubjectId)
            .OnDelete(DeleteBehavior.Restrict); // Tránh xóa casade làm mất dữ liệu

        // Seed dữ liệu mẫu: Giảng viên, Môn học, Lớp học phần
        modelBuilder.Entity<Lecturer>().HasData(
            new Lecturer { Id = 1, FullName = "Nguyễn Thị Thu Hương", Email = "huongntt@uni.edu.vn", PhoneNumber = "0901111111", Department = "Công nghệ thông tin" },
            new Lecturer { Id = 2, FullName = "Trần Văn Bình", Email = "binhtv@uni.edu.vn", PhoneNumber = "0902222222", Department = "Kinh tế" },
            new Lecturer { Id = 3, FullName = "Lê Hoàng Nam", Email = "namlh@uni.edu.vn", PhoneNumber = "0903333333", Department = "Cơ khí" },
            new Lecturer { Id = 4, FullName = "Phạm Quốc Tuấn", Email = "tuanpq@uni.edu.vn", PhoneNumber = "0904444444", Department = "Lý luận chính trị" },
            new Lecturer { Id = 5, FullName = "Sarah Smith", Email = "sarah@uni.edu.vn", PhoneNumber = "0905555555", Department = "Ngoại ngữ" }
        );

        modelBuilder.Entity<Subject>().HasData(
            new Subject { Id = 1, SubjectCode = "IT101", SubjectName = "Lập trình C#", Credits = 3, Department = "Công nghệ thông tin" },
            new Subject { Id = 2, SubjectCode = "IT102", SubjectName = "Cơ sở dữ liệu", Credits = 3, Department = "Công nghệ thông tin" },
            new Subject { Id = 3, SubjectCode = "ECO101", SubjectName = "Kinh tế vi mô", Credits = 3, Department = "Kinh tế" },
            new Subject { Id = 4, SubjectCode = "ME101", SubjectName = "Hình họa kỹ thuật", Credits = 4, Department = "Cơ khí" },
            new Subject { Id = 5, SubjectCode = "PHI101", SubjectName = "Triết học Mác - Lênin", Credits = 3, Department = "Lý luận chính trị" },
            new Subject { Id = 6, SubjectCode = "ENG101", SubjectName = "Tiếng Anh cơ bản", Credits = 3, Department = "Ngoại ngữ" }
        );

        modelBuilder.Entity<CourseClass>().HasData(
            new CourseClass { Id = 1, ClassCode = "L01-IT101", SubjectId = 1, LecturerId = 1, Semester = "HK1-2024", Room = "A101", Status = "Đang mở" },
            new CourseClass { Id = 2, ClassCode = "L01-IT102", SubjectId = 2, LecturerId = 1, Semester = "HK1-2024", Room = "Lab 3", Status = "Đang mở" },
            new CourseClass { Id = 3, ClassCode = "L01-ECO101", SubjectId = 3, LecturerId = 2, Semester = "HK1-2024", Room = "B202", Status = "Đang mở" },
            new CourseClass { Id = 4, ClassCode = "L01-ME101", SubjectId = 4, LecturerId = 3, Semester = "HK1-2024", Room = "C303", Status = "Đang mở" },
            new CourseClass { Id = 5, ClassCode = "L01-PHI101", SubjectId = 5, LecturerId = 4, Semester = "HK1-2024", Room = "D404", Status = "Đang mở" },
            new CourseClass { Id = 6, ClassCode = "L01-ENG101", SubjectId = 6, LecturerId = 5, Semester = "HK1-2024", Room = "E505", Status = "Đang mở" }
        );

        // Seed dữ liệu mẫu đầy đủ (25 sinh viên)
        modelBuilder.Entity<Student>().HasData(
            new Student
            {
                Id = 1,
                StudentCode = "SV001",
                FullName = "Nguyễn Văn An",
                DateOfBirth = new DateTime(2003, 1, 15),
                Gender = "Nam",
                IdentityCard = "001203012345",
                Email = "nguyenvana@example.com",
                PhoneNumber = "0912345678",
                Class = "CNTT-K19A",
                Course = "K19",
                Faculty = "Công nghệ thông tin",
                Status = "Đang học",
                GPA = 9.5,
                TrainingPoint = 90,
                AcademicAchievement = "Xuất sắc",
                Province = "Thái Nguyên",
                Ward = "Phường Quang Trung",
                Address = "Tổ 8, Khu trọ sinh viên",
                ResidenceType = "Ở trọ",
                PermanentAddress = "Xã Hợp Thành, Huyện Yên Lạc, Tỉnh Vĩnh Phúc",
                EmergencyContact = "0987654321",
                Notes = "Sinh viên tích cực, có thành tích học tập tốt",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 2,
                StudentCode = "SV002",
                FullName = "Trần Thị Bích",
                DateOfBirth = new DateTime(2003, 5, 20),
                Gender = "Nữ",
                IdentityCard = "001203012346",
                Email = "tranthib@example.com",
                PhoneNumber = "0987654321",
                Class = "KT-K19B",
                Course = "K19",
                Faculty = "Kinh tế",
                Status = "Đang học",
                GPA = 8.0,
                TrainingPoint = 85,
                AcademicAchievement = "Giỏi",
                Province = "Hà Nội",
                Ward = "Phường Dịch Vọng",
                Address = "KTX Mỹ Đình",
                ResidenceType = "Ký túc xá",
                PermanentAddress = "Thị trấn Hùng Sơn, Huyện Lâm Thao, Tỉnh Phú Thọ",
                EmergencyContact = "0901234567",
                Notes = "Tham gia nhiều hoạt động đoàn thể",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 3,
                StudentCode = "SV003",
                FullName = "Lê Văn Cường",
                DateOfBirth = new DateTime(2002, 8, 10),
                Gender = "Nam",
                IdentityCard = "001203012347",
                Email = "levanc@example.com",
                PhoneNumber = "0901234567",
                Class = "CNTT-K18C",
                Course = "K18",
                Faculty = "Công nghệ thông tin",
                Status = "Đang học",
                GPA = 6.5,
                TrainingPoint = 70,
                AcademicAchievement = "Khá",
                Province = "Bắc Giang",
                Ward = "Phường Ngô Quyền",
                Address = "Số 10, Đường Hùng Vương",
                ResidenceType = "Ở trọ",
                PermanentAddress = "Xã Tân Mỹ, Huyện Lạng Giang, Tỉnh Bắc Giang",
                EmergencyContact = "0912345679",
                Notes = "Cần cố gắng hơn trong học tập",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 4,
                StudentCode = "SV004",
                FullName = "Phạm Thị Dung",
                DateOfBirth = new DateTime(2004, 3, 25),
                Gender = "Nữ",
                IdentityCard = "001203012348",
                Email = "phamthid@example.com",
                PhoneNumber = "0923456789",
                Class = "NNA-K20A",
                Course = "K20",
                Faculty = "Ngoại ngữ",
                Status = "Đang học",
                GPA = 8.8,
                TrainingPoint = 92,
                AcademicAchievement = "Giỏi",
                Province = "Thái Nguyên",
                Ward = "Phường Tân Thịnh",
                Address = "Tổ 5, Khu dân cư số 3",
                ResidenceType = "Ở cùng gia đình",
                PermanentAddress = "Phường Tân Thịnh, TP Thái Nguyên, Tỉnh Thái Nguyên",
                EmergencyContact = "0934567890",
                Notes = "Sinh viên giỏi tiếng Anh",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 5,
                StudentCode = "SV005",
                FullName = "Hoàng Văn Em",
                DateOfBirth = new DateTime(2003, 11, 5),
                Gender = "Nam",
                IdentityCard = "001203012349",
                Email = "hoangvane@example.com",
                PhoneNumber = "0945678901",
                Class = "CNTT-K19A",
                Course = "K19",
                Faculty = "Công nghệ thông tin",
                Status = "Cảnh báo học vụ",
                GPA = 4.5,
                TrainingPoint = 50,
                AcademicAchievement = "Yếu",
                Province = "Lạng Sơn",
                Ward = "Phường Tam Thanh",
                Address = "KTX khu B",
                ResidenceType = "Ký túc xá",
                PermanentAddress = "Xã Cao Lâu, Huyện Cao Lộc, Tỉnh Lạng Sơn",
                EmergencyContact = "0956789012",
                Notes = "Cần theo dõi kết quả học tập sát sao",
                SafetyStatus = "Bị ảnh hưởng"
            },
            new Student
            {
                Id = 6,
                StudentCode = "SV006",
                FullName = "Ngô Thị Lan",
                DateOfBirth = new DateTime(2002, 2, 14),
                Gender = "Nữ",
                IdentityCard = "001203012350",
                Email = "ngothilan@example.com",
                PhoneNumber = "0967890123",
                Class = "KT-K18A",
                Course = "K18",
                Faculty = "Kinh tế",
                Status = "Đang học",
                GPA = 9.2,
                TrainingPoint = 95,
                AcademicAchievement = "Xuất sắc",
                Province = "Hà Nội",
                Ward = "Phường Láng Thượng",
                Address = "Số 15, Ngõ 100, Đường Chùa Láng",
                ResidenceType = "Ở trọ",
                PermanentAddress = "Phường Láng Thượng, Quận Đống Đa, Hà Nội",
                EmergencyContact = "0978901234",
                Notes = "Lớp trưởng gương mẫu",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 7,
                StudentCode = "SV007",
                FullName = "Đỗ Văn Hùng",
                DateOfBirth = new DateTime(2001, 7, 20),
                Gender = "Nam",
                IdentityCard = "001203012351",
                Email = "dovanhung@example.com",
                PhoneNumber = "0989012345",
                Class = "CK-K17C",
                Course = "K17",
                Faculty = "Cơ khí",
                Status = "Đang học",
                GPA = 7.0,
                TrainingPoint = 75,
                AcademicAchievement = "Khá",
                Province = "Nam Định",
                Ward = "Phường Lộc Vượng",
                Address = "KTX khu C",
                ResidenceType = "Ký túc xá",
                PermanentAddress = "Xã Giao Thủy, Huyện Giao Thủy, Tỉnh Nam Định",
                EmergencyContact = "0990123456",
                Notes = "Thành viên CLB Robocon",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 8,
                StudentCode = "SV008",
                FullName = "Bùi Thị Mai",
                DateOfBirth = new DateTime(2003, 9, 12),
                Gender = "Nữ",
                IdentityCard = "001203012352",
                Email = "buithimai@example.com",
                PhoneNumber = "0911234567",
                Class = "KT-K19C",
                Course = "K19",
                Faculty = "Kế toán",
                Status = "Đang học",
                GPA = 8.5,
                TrainingPoint = 88,
                AcademicAchievement = "Giỏi",
                Province = "Thái Bình",
                Ward = "Phường Đề Thám",
                Address = "Số 20, Đường Lê Quý Đôn",
                ResidenceType = "Ở trọ",
                PermanentAddress = "Xã Đông Hưng, Huyện Đông Hưng, Tỉnh Thái Bình",
                EmergencyContact = "0922345678",
                Notes = "Chăm chỉ, cẩn thận",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 9,
                StudentCode = "SV009",
                FullName = "Vũ Văn Nam",
                DateOfBirth = new DateTime(2004, 12, 5),
                Gender = "Nam",
                IdentityCard = "001203012353",
                Email = "vuvanam@example.com",
                PhoneNumber = "0933456789",
                Class = "CNTT-K20B",
                Course = "K20",
                Faculty = "Công nghệ thông tin",
                Status = "Đang học",
                GPA = 7.5,
                TrainingPoint = 80,
                AcademicAchievement = "Khá",
                Province = "Hải Phòng",
                Ward = "Phường Lạch Tray",
                Address = "KTX khu A",
                ResidenceType = "Ký túc xá",
                PermanentAddress = "Phường Lạch Tray, Quận Ngô Quyền, TP Hải Phòng",
                EmergencyContact = "0944567890",
                Notes = "Yêu thích lập trình web",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 10,
                StudentCode = "SV010",
                FullName = "Đặng Thị Hoa",
                DateOfBirth = new DateTime(2002, 4, 30),
                Gender = "Nữ",
                IdentityCard = "001203012354",
                Email = "dangthihoa@example.com",
                PhoneNumber = "0955678901",
                Class = "DL-K18B",
                Course = "K18",
                Faculty = "Du lịch",
                Status = "Đang học",
                GPA = 8.2,
                TrainingPoint = 85,
                AcademicAchievement = "Giỏi",
                Province = "Hưng Yên",
                Ward = "Phường Hiến Nam",
                Address = "Số 5, Ngõ 2, Đường Nguyễn Trãi",
                ResidenceType = "Ở trọ",
                PermanentAddress = "Xã Khoái Châu, Huyện Khoái Châu, Tỉnh Hưng Yên",
                EmergencyContact = "0966789012",
                Notes = "Năng động, giao tiếp tốt",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 11,
                StudentCode = "SV011",
                FullName = "Lý Văn Kiên",
                DateOfBirth = new DateTime(2003, 6, 18),
                Gender = "Nam",
                IdentityCard = "001203012355",
                Email = "lyvankien@example.com",
                PhoneNumber = "0977890123",
                Class = "CNTT-K19C",
                Course = "K19",
                Faculty = "Công nghệ thông tin",
                Status = "Đang học",
                GPA = 5.5,
                TrainingPoint = 60,
                AcademicAchievement = "Trung bình",
                Province = "Cao Bằng",
                Ward = "Phường Hợp Giang",
                Address = "KTX khu B",
                ResidenceType = "Ký túc xá",
                PermanentAddress = "Xã Trùng Khánh, Huyện Trùng Khánh, Tỉnh Cao Bằng",
                EmergencyContact = "0988901234",
                Notes = "Cần hỗ trợ thêm về môn Toán",
                SafetyStatus = "Chưa cập nhật"
            },
            new Student
            {
                Id = 12,
                StudentCode = "SV012",
                FullName = "Trương Thị Ngọc",
                DateOfBirth = new DateTime(2001, 10, 22),
                Gender = "Nữ",
                IdentityCard = "001203012356",
                Email = "truongthingoc@example.com",
                PhoneNumber = "0999012345",
                Class = "SP-K17A",
                Course = "K17",
                Faculty = "Sư phạm",
                Status = "Đang học",
                GPA = 9.0,
                TrainingPoint = 94,
                AcademicAchievement = "Xuất sắc",
                Province = "Bắc Kạn",
                Ward = "Phường Đức Xuân",
                Address = "Số 12, Đường Võ Nguyên Giáp",
                ResidenceType = "Ở trọ",
                PermanentAddress = "Xã Ba Bể, Huyện Ba Bể, Tỉnh Bắc Kạn",
                EmergencyContact = "0910123456",
                Notes = "Đạt giải Nhì nghiệp vụ sư phạm",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 13,
                StudentCode = "SV013",
                FullName = "Nguyễn Văn Minh",
                DateOfBirth = new DateTime(2004, 1, 5),
                Gender = "Nam",
                IdentityCard = "001203012357",
                Email = "nguyenvanminh@example.com",
                PhoneNumber = "0921234567",
                Class = "DT-K20A",
                Course = "K20",
                Faculty = "Điện tử",
                Status = "Đang học",
                GPA = 7.2,
                TrainingPoint = 78,
                AcademicAchievement = "Khá",
                Province = "Thái Nguyên",
                Ward = "Phường Thịnh Đán",
                Address = "Tổ 10, Phường Thịnh Đán",
                ResidenceType = "Ở cùng gia đình",
                PermanentAddress = "Phường Thịnh Đán, TP Thái Nguyên, Tỉnh Thái Nguyên",
                EmergencyContact = "0932345678",
                Notes = "Thích sửa chữa thiết bị điện tử",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 14,
                StudentCode = "SV014",
                FullName = "Trần Văn Long",
                DateOfBirth = new DateTime(2002, 5, 15),
                Gender = "Nam",
                IdentityCard = "001203012358",
                Email = "tranvanlong@example.com",
                PhoneNumber = "0943456789",
                Class = "XD-K18C",
                Course = "K18",
                Faculty = "Xây dựng",
                Status = "Đang học",
                GPA = 6.8,
                TrainingPoint = 72,
                AcademicAchievement = "Khá",
                Province = "Hà Nội",
                Ward = "Phường Thanh Xuân Trung",
                Address = "KTX khu C",
                ResidenceType = "Ký túc xá",
                PermanentAddress = "Phường Thanh Xuân Trung, Quận Thanh Xuân, Hà Nội",
                EmergencyContact = "0954567890",
                Notes = "Tham gia đội bóng đá khoa",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 15,
                StudentCode = "SV015",
                FullName = "Lê Thị Tuyết",
                DateOfBirth = new DateTime(2003, 8, 28),
                Gender = "Nữ",
                IdentityCard = "001203012359",
                Email = "lethituyet@example.com",
                PhoneNumber = "0965678901",
                Class = "YD-K19A",
                Course = "K19",
                Faculty = "Y dược",
                Status = "Đang học",
                GPA = 9.6,
                TrainingPoint = 98,
                AcademicAchievement = "Xuất sắc",
                Province = "Thanh Hóa",
                Ward = "Phường Đông Vệ",
                Address = "Số 8, Đường Lê Lai",
                ResidenceType = "Ở trọ",
                PermanentAddress = "Xã Hoằng Hóa, Huyện Hoằng Hóa, Tỉnh Thanh Hóa",
                EmergencyContact = "0976789012",
                Notes = "Thủ khoa đầu vào",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 16,
                StudentCode = "SV016",
                FullName = "Phạm Văn Quyết",
                DateOfBirth = new DateTime(2001, 11, 10),
                Gender = "Nam",
                IdentityCard = "001203012360",
                Email = "phamvanquyet@example.com",
                PhoneNumber = "0987890123",
                Class = "L-K17B",
                Course = "K17",
                Faculty = "Luật",
                Status = "Đang học",
                GPA = 7.8,
                TrainingPoint = 82,
                AcademicAchievement = "Khá",
                Province = "Nghệ An",
                Ward = "Phường Hưng Dũng",
                Address = "KTX khu A",
                ResidenceType = "Ký túc xá",
                PermanentAddress = "Xã Nam Đàn, Huyện Nam Đàn, Tỉnh Nghệ An",
                EmergencyContact = "0998901234",
                Notes = "Thành viên CLB Lý luận trẻ",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 17,
                StudentCode = "SV017",
                FullName = "Hoàng Thị Thu",
                DateOfBirth = new DateTime(2004, 2, 20),
                Gender = "Nữ",
                IdentityCard = "001203012361",
                Email = "hoangthithu@example.com",
                PhoneNumber = "0919012345",
                Class = "KT-K20A",
                Course = "K20",
                Faculty = "Kinh tế",
                Status = "Đang học",
                GPA = 8.1,
                TrainingPoint = 86,
                AcademicAchievement = "Giỏi",
                Province = "Hà Tĩnh",
                Ward = "Phường Bắc Hà",
                Address = "Số 30, Đường Trần Phú",
                ResidenceType = "Ở trọ",
                PermanentAddress = "Xã Kỳ Anh, Huyện Kỳ Anh, Tỉnh Hà Tĩnh",
                EmergencyContact = "0920123456",
                Notes = "Hát hay, múa giỏi",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 18,
                StudentCode = "SV018",
                FullName = "Ngô Văn Tài",
                DateOfBirth = new DateTime(2003, 4, 15),
                Gender = "Nam",
                IdentityCard = "001203012362",
                Email = "ngovantai@example.com",
                PhoneNumber = "0931234567",
                Class = "CNTT-K19B",
                Course = "K19",
                Faculty = "Công nghệ thông tin",
                Status = "Đang học",
                GPA = 6.0,
                TrainingPoint = 65,
                AcademicAchievement = "Trung bình",
                Province = "Quảng Ninh",
                Ward = "Phường Bãi Cháy",
                Address = "KTX khu B",
                ResidenceType = "Ký túc xá",
                PermanentAddress = "Phường Bãi Cháy, TP Hạ Long, Tỉnh Quảng Ninh",
                EmergencyContact = "0942345678",
                Notes = "Cần chú ý đi học đầy đủ",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 19,
                StudentCode = "SV019",
                FullName = "Đỗ Thị Hạnh",
                DateOfBirth = new DateTime(2002, 7, 8),
                Gender = "Nữ",
                IdentityCard = "001203012363",
                Email = "dothihanh@example.com",
                PhoneNumber = "0953456789",
                Class = "KT-K18C",
                Course = "K18",
                Faculty = "Kế toán",
                Status = "Đang học",
                GPA = 8.7,
                TrainingPoint = 90,
                AcademicAchievement = "Giỏi",
                Province = "Hải Dương",
                Ward = "Phường Thanh Bình",
                Address = "Số 25, Đường Nguyễn Lương Bằng",
                ResidenceType = "Ở trọ",
                PermanentAddress = "Xã Chí Linh, Huyện Chí Linh, Tỉnh Hải Dương",
                EmergencyContact = "0964567890",
                Notes = "Cẩn thận, tỉ mỉ",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 20,
                StudentCode = "SV020",
                FullName = "Bùi Văn Dũng",
                DateOfBirth = new DateTime(2001, 12, 30),
                Gender = "Nam",
                IdentityCard = "001203012364",
                Email = "buivandung@example.com",
                PhoneNumber = "0975678901",
                Class = "CK-K17A",
                Course = "K17",
                Faculty = "Cơ khí",
                Status = "Đang học",
                GPA = 6.9,
                TrainingPoint = 74,
                AcademicAchievement = "Khá",
                Province = "Vĩnh Phúc",
                Ward = "Phường Liên Bảo",
                Address = "KTX khu C",
                ResidenceType = "Ký túc xá",
                PermanentAddress = "Xã Tam Đảo, Huyện Tam Đảo, Tỉnh Vĩnh Phúc",
                EmergencyContact = "0986789012",
                Notes = "Thích chế tạo máy",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 21,
                StudentCode = "SV021",
                FullName = "Vũ Thị Thảo",
                DateOfBirth = new DateTime(2003, 3, 10),
                Gender = "Nữ",
                IdentityCard = "001203012365",
                Email = "vuthithao@example.com",
                PhoneNumber = "0997890123",
                Class = "SP-K19B",
                Course = "K19",
                Faculty = "Sư phạm",
                Status = "Đang học",
                GPA = 9.3,
                TrainingPoint = 96,
                AcademicAchievement = "Xuất sắc",
                Province = "Phú Thọ",
                Ward = "Phường Gia Cẩm",
                Address = "Số 40, Đường Hùng Vương",
                ResidenceType = "Ở trọ",
                PermanentAddress = "Xã Thanh Sơn, Huyện Thanh Sơn, Tỉnh Phú Thọ",
                EmergencyContact = "0918901234",
                Notes = "Giọng nói truyền cảm",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 22,
                StudentCode = "SV022",
                FullName = "Đặng Văn Lâm",
                DateOfBirth = new DateTime(2004, 6, 25),
                Gender = "Nam",
                IdentityCard = "001203012366",
                Email = "dangvanlam@example.com",
                PhoneNumber = "0929012345",
                Class = "CNTT-K20C",
                Course = "K20",
                Faculty = "Công nghệ thông tin",
                Status = "Đang học",
                GPA = 7.5,
                TrainingPoint = 80,
                AcademicAchievement = "Khá",
                Province = "Tuyên Quang",
                Ward = "Phường Tân Quang",
                Address = "KTX khu A",
                ResidenceType = "Ký túc xá",
                PermanentAddress = "Xã Na Hang, Huyện Na Hang, Tỉnh Tuyên Quang",
                EmergencyContact = "0930123456",
                Notes = "Hòa đồng, vui vẻ",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 23,
                StudentCode = "SV023",
                FullName = "Lý Thị Mơ",
                DateOfBirth = new DateTime(2002, 9, 5),
                Gender = "Nữ",
                IdentityCard = "001203012367",
                Email = "lythimo@example.com",
                PhoneNumber = "0941234567",
                Class = "DL-K18A",
                Course = "K18",
                Faculty = "Du lịch",
                Status = "Đang học",
                GPA = 6.2,
                TrainingPoint = 68,
                AcademicAchievement = "Trung bình",
                Province = "Hà Giang",
                Ward = "Phường Trần Phú",
                Address = "KTX khu B",
                ResidenceType = "Ký túc xá",
                PermanentAddress = "Xã Đồng Văn, Huyện Đồng Văn, Tỉnh Hà Giang",
                EmergencyContact = "0952345678",
                Notes = "Cần cải thiện kỹ năng tiếng Anh",
                SafetyStatus = "Chưa cập nhật"
            },
            new Student
            {
                Id = 24,
                StudentCode = "SV024",
                FullName = "Trương Văn Phúc",
                DateOfBirth = new DateTime(2003, 11, 15),
                Gender = "Nam",
                IdentityCard = "001203012368",
                Email = "truongvanphuc@example.com",
                PhoneNumber = "0963456789",
                Class = "DT-K19B",
                Course = "K19",
                Faculty = "Điện tử",
                Status = "Đang học",
                GPA = 7.0,
                TrainingPoint = 75,
                AcademicAchievement = "Khá",
                Province = "Yên Bái",
                Ward = "Phường Đồng Tâm",
                Address = "Số 18, Đường Điện Biên",
                ResidenceType = "Ở trọ",
                PermanentAddress = "Xã Mù Cang Chải, Huyện Mù Cang Chải, Tỉnh Yên Bái",
                EmergencyContact = "0974567890",
                Notes = "Chăm chỉ thực hành",
                SafetyStatus = "An toàn"
            },
            new Student
            {
                Id = 25,
                StudentCode = "SV025",
                FullName = "Nguyễn Thị Xuân",
                DateOfBirth = new DateTime(2001, 1, 20),
                Gender = "Nữ",
                IdentityCard = "001203012369",
                Email = "nguyenthixuan@example.com",
                PhoneNumber = "0985678901",
                Class = "YD-K17B",
                Course = "K17",
                Faculty = "Y dược",
                Status = "Đang học",
                GPA = 8.9,
                TrainingPoint = 92,
                AcademicAchievement = "Giỏi",
                Province = "Lào Cai",
                Ward = "Phường Cốc Lếu",
                Address = "KTX khu C",
                ResidenceType = "Ký túc xá",
                PermanentAddress = "Xã Sa Pa, Thị xã Sa Pa, Tỉnh Lào Cai",
                EmergencyContact = "0996789012",
                Notes = "Tích cực tham gia tình nguyện",
                SafetyStatus = "An toàn"
            }
        );

        // Seed Enrollments (Điểm học phần phù hợp với GPA)
        modelBuilder.Entity<Enrollment>().HasData(
            // Student 1 (CNTT): GPA 9.5
            new Enrollment { Id = 1, StudentId = 1, CourseClassId = 1, ProcessScore = 9.0, MidtermScore = 9.5, FinalScore = 10.0, AverageScore = 9.7, TeacherComment = "Xuất sắc" }, // C#
            new Enrollment { Id = 2, StudentId = 1, CourseClassId = 2, ProcessScore = 9.5, MidtermScore = 9.0, FinalScore = 9.5, AverageScore = 9.3, TeacherComment = "Rất tốt" }, // DB

            // Student 2 (Kinh tế): GPA 8.0
            new Enrollment { Id = 3, StudentId = 2, CourseClassId = 3, ProcessScore = 8.0, MidtermScore = 7.5, FinalScore = 8.5, AverageScore = 8.1, TeacherComment = "Khá giỏi" }, // KT Vi Mô

            // Student 4 (Ngoại ngữ - NNA): GPA 8.8
            new Enrollment { Id = 6, StudentId = 4, CourseClassId = 6, ProcessScore = 9.0, MidtermScore = 8.5, FinalScore = 9.0, AverageScore = 8.8, TeacherComment = "Good job" }, // Tiếng Anh

            // Student 5 (CNTT): GPA 4.5 (Yếu)
            new Enrollment { Id = 4, StudentId = 5, CourseClassId = 1, ProcessScore = 5.0, MidtermScore = 4.0, FinalScore = 4.5, AverageScore = 4.5, TeacherComment = "Cần cố gắng nhiều" }, // C#

            // Student 7 (Cơ khí): GPA 7.0
            new Enrollment { Id = 5, StudentId = 7, CourseClassId = 4, ProcessScore = 7.0, MidtermScore = 7.0, FinalScore = 7.0, AverageScore = 7.0, TeacherComment = "Học đều" }, // Hình họa

            // Student 8 (Kế toán): GPA 8.5
            new Enrollment { Id = 7, StudentId = 8, CourseClassId = 3, ProcessScore = 8.5, MidtermScore = 8.0, FinalScore = 9.0, AverageScore = 8.6, TeacherComment = "Chăm chỉ" }, // KT Vi Mô

            // Student 10 (Du lịch): GPA 8.2
            new Enrollment { Id = 8, StudentId = 10, CourseClassId = 6, ProcessScore = 8.0, MidtermScore = 8.0, FinalScore = 8.5, AverageScore = 8.2, TeacherComment = "Giao tiếp tốt" }, // Tiếng Anh

            // Student 12 (Sư phạm): GPA 9.0 (Xuất sắc)
            new Enrollment { Id = 9, StudentId = 12, CourseClassId = 5, ProcessScore = 9.0, MidtermScore = 9.0, FinalScore = 9.0, AverageScore = 9.0, TeacherComment = "Tư duy tốt" }, // Triết học

            // Student 15 (Y dược): GPA 9.6 (Xuất sắc - Thủ khoa)
            new Enrollment { Id = 10, StudentId = 15, CourseClassId = 5, ProcessScore = 9.5, MidtermScore = 9.5, FinalScore = 10.0, AverageScore = 9.7, TeacherComment = "Xuất sắc toàn diện" }, // Triết học

            // Student 16: GPA 7.8
             new Enrollment { Id = 11, StudentId = 16, CourseClassId = 5, ProcessScore = 7.5, MidtermScore = 8.0, FinalScore = 7.8, AverageScore = 7.8, TeacherComment = "Khá" },

            // Student 21 (Sư phạm): GPA 9.3
            new Enrollment { Id = 12, StudentId = 21, CourseClassId = 5, ProcessScore = 9.0, MidtermScore = 9.5, FinalScore = 9.5, AverageScore = 9.3, TeacherComment = "Tốt" }
        );
    }
}
