using System.ComponentModel.DataAnnotations;

namespace StudentsManagement.Models;

public class Student
{
    public int Id { get; set; }

    // ===== THÔNG TIN CÁ NHÂN =====
    [Required(ErrorMessage = "Vui lòng nhập mã sinh viên")]
    [Display(Name = "Mã sinh viên")]
    [StringLength(20)]
    public string StudentCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
    [Display(Name = "Họ và tên")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Ảnh thẻ")]
    [StringLength(500)]
    public string? PhotoPath { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày sinh")]
    [Display(Name = "Ngày sinh")]
    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn giới tính")]
    [Display(Name = "Giới tính")]
    public string Gender { get; set; } = "Nam";

    [Display(Name = "Số CCCD/CMND")]
    [StringLength(20)]
    public string? IdentityCard { get; set; }

    [Display(Name = "Số điện thoại")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập email")]
    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    // ===== THÔNG TIN HỌC VỤ =====
    [Display(Name = "Lớp hiện tại")]
    [StringLength(50)]
    public string? Class { get; set; }

    [Display(Name = "Khóa học")]
    [StringLength(20)]
    public string? Course { get; set; }

    [Display(Name = "Khoa/Ngành")]
    [StringLength(100)]
    public string? Faculty { get; set; }

    [Display(Name = "Trạng thái học vụ")]
    [StringLength(50)]
    public string Status { get; set; } = "Đang học";

    [Display(Name = "GPA tích lũy")]
    [Range(0, 10, ErrorMessage = "Điểm phải từ 0 đến 10")]
    public double? GPA { get; set; }

    [Display(Name = "Điểm rèn luyện")]
    [Range(0, 100, ErrorMessage = "Điểm rèn luyện từ 0 đến 100")]
    public int? TrainingPoint { get; set; }

    [Display(Name = "Thành tích học tập")]
    [StringLength(50)]
    public string? AcademicAchievement { get; set; }

    // ===== THÔNG TIN CƯ TRÚ =====
    [Display(Name = "Tỉnh/Thành phố")]
    [StringLength(100)]
    public string? Province { get; set; }

    [Display(Name = "Xã/Phường")]
    [StringLength(100)]
    public string? Ward { get; set; }

    [Display(Name = "Địa chỉ chi tiết")]
    [StringLength(200)]
    public string? Address { get; set; }

    [Display(Name = "Loại cư trú")]
    [StringLength(50)]
    public string? ResidenceType { get; set; }

    [Display(Name = "Hộ khẩu thường trú")]
    [StringLength(300)]
    public string? PermanentAddress { get; set; }

    [Display(Name = "SĐT người thân")]
    [StringLength(20)]
    public string? EmergencyContact { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    [Display(Name = "Họ tên người giám hộ")]
    [StringLength(100)]
    public string? GuardianName { get; set; }

    // ===== THÔNG TIN BỔ SUNG =====
    [Display(Name = "Ảnh giấy tờ")]
    [StringLength(500)]
    public string? DocumentPhotoPath { get; set; }

    [Display(Name = "Ghi chú")]
    [StringLength(1000)]
    public string? Notes { get; set; }

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedDate { get; set; } = new DateTime(2024, 1, 1);

    [Display(Name = "Ngày cập nhật")]
    public DateTime? UpdatedDate { get; set; }

    // ===== TÌNH TRẠNG AN TOÀN (CHO TÍNH NĂNG VÙNG SINH VIÊN) =====
    [Display(Name = "Tình trạng an toàn")]
    [StringLength(50)]
    public string SafetyStatus { get; set; } = "An toàn"; // An toàn, Cần hỗ trợ, Mất liên lạc
}
