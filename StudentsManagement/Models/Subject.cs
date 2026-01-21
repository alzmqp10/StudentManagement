using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentsManagement.Models;

public class Subject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã môn học")]
    [Display(Name = "Mã môn học")]
    [StringLength(20)]
    public string SubjectCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên môn học")]
    [Display(Name = "Tên môn học")]
    [StringLength(100)]
    public string SubjectName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số tín chỉ")]
    [Display(Name = "Số tín chỉ")]
    [Range(1, 10, ErrorMessage = "Số tín chỉ phải từ 1 đến 10")]
    public int Credits { get; set; }

    [Display(Name = "Học phí (VND)")]
    [Range(0, 100000000)]
    public decimal CreditPrice { get; set; } = 450000; // Mặc định 450k/tín

    [Display(Name = "Khoa/Bộ môn")]
    [StringLength(100)]
    public string? Department { get; set; }

    [Display(Name = "Môn tiên quyết")]
    public int? PrerequisiteSubjectId { get; set; }
    [ForeignKey("PrerequisiteSubjectId")]
    public Subject? PrerequisiteSubject { get; set; }
}
