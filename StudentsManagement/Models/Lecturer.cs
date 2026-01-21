using System.ComponentModel.DataAnnotations;

namespace StudentsManagement.Models;

public class Lecturer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã giảng viên")]
    [Display(Name = "Mã giảng viên")]
    [StringLength(20)]
    public string LecturerCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
    [Display(Name = "Họ và tên")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email")]
    [Display(Name = "Email")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Số điện thoại")]
    [Phone]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Khoa")]
    public string? Department { get; set; }
}
