using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentsManagement.Models;

public class Enrollment
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    [ForeignKey("StudentId")]
    public Student? Student { get; set; }

    public int CourseClassId { get; set; }
    [ForeignKey("CourseClassId")]
    public CourseClass? CourseClass { get; set; }

    [Display(Name = "Điểm quá trình")]
    [Range(0, 10)]
    public double? ProcessScore { get; set; }

    [Display(Name = "Điểm giữa kỳ")]
    [Range(0, 10)]
    public double? MidtermScore { get; set; }

    [Display(Name = "Điểm cuối kỳ")]
    [Range(0, 10)]
    public double? FinalScore { get; set; }

    [Display(Name = "Điểm tổng kết")]
    public double? AverageScore { get; set; }

    [Display(Name = "Đánh giá của giảng viên")]
    public string? TeacherComment { get; set; }
}
