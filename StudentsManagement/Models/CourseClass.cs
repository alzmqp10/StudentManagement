using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentsManagement.Models;

public class CourseClass
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã lớp học phần")]
    [Display(Name = "Mã lớp học phần")]
    [StringLength(20)]
    public string ClassCode { get; set; } = string.Empty;

    [Display(Name = "Môn học")]
    public int SubjectId { get; set; }
    [ForeignKey("SubjectId")]
    public Subject? Subject { get; set; }

    [Display(Name = "Giảng viên")]
    public int LecturerId { get; set; }
    [ForeignKey("LecturerId")]
    public Lecturer? Lecturer { get; set; }

    [Display(Name = "Học kỳ")]
    public string Semester { get; set; } = "1";

    [Display(Name = "Năm học")]
    public string SchoolYear { get; set; } = "2024-2025";

    [Display(Name = "Phòng học")]
    public string Room { get; set; } = string.Empty;

    [Display(Name = "Thứ")]
    public int DayOfWeek { get; set; } // 2 = Thứ 2, 8 = Chủ Nhật

    [Display(Name = "Tiết bắt đầu")]
    public int StartPeriod { get; set; }

    [Display(Name = "Tiết kết thúc")]
    public int EndPeriod { get; set; }

    [Display(Name = "Sĩ số tối đa")]
    public int MaxCapacity { get; set; } = 60;

    [Display(Name = "Trạng thái")]
    [StringLength(50)]
    public string Status { get; set; } = "Đang mở";

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
