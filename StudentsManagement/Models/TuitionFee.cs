using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentsManagement.Models;

public class TuitionFee
{
    public int Id { get; set; }

    [Display(Name = "Sinh viên")]
    public int StudentId { get; set; }
    [ForeignKey("StudentId")]
    public Student? Student { get; set; }

    [Display(Name = "Số tiền")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Display(Name = "Học kỳ")]
    public string Semester { get; set; } = string.Empty;

    [Display(Name = "Năm học")]
    public string SchoolYear { get; set; } = string.Empty;

    [Display(Name = "Trạng thái thanh toán")]
    public bool IsPaid { get; set; } = false;

    [Display(Name = "Ngày thanh toán")]
    public DateTime? PaymentDate { get; set; }

    [Display(Name = "Ghi chú")]
    public string? Notes { get; set; }
}
