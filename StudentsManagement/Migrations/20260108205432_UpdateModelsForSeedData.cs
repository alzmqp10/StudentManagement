using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentsManagement.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModelsForSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "Subjects",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "CourseClasses",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "Lecturers",
                columns: new[] { "Id", "Department", "Email", "FullName", "LecturerCode", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "Công nghệ thông tin", "huongntt@uni.edu.vn", "Nguyễn Thị Thu Hương", "", "0901111111" },
                    { 2, "Kinh tế", "binhtv@uni.edu.vn", "Trần Văn Bình", "", "0902222222" },
                    { 3, "Cơ khí", "namlh@uni.edu.vn", "Lê Hoàng Nam", "", "0903333333" },
                    { 4, "Lý luận chính trị", "tuanpq@uni.edu.vn", "Phạm Quốc Tuấn", "", "0904444444" },
                    { 5, "Ngoại ngữ", "sarah@uni.edu.vn", "Sarah Smith", "", "0905555555" }
                });

            migrationBuilder.InsertData(
                table: "Subjects",
                columns: new[] { "Id", "CreditPrice", "Credits", "Department", "PrerequisiteSubjectId", "SubjectCode", "SubjectName" },
                values: new object[,]
                {
                    { 1, 450000m, 3, "Công nghệ thông tin", null, "IT101", "Lập trình C#" },
                    { 2, 450000m, 3, "Công nghệ thông tin", null, "IT102", "Cơ sở dữ liệu" },
                    { 3, 450000m, 3, "Kinh tế", null, "ECO101", "Kinh tế vi mô" },
                    { 4, 450000m, 4, "Cơ khí", null, "ME101", "Hình họa kỹ thuật" },
                    { 5, 450000m, 3, "Lý luận chính trị", null, "PHI101", "Triết học Mác - Lênin" },
                    { 6, 450000m, 3, "Ngoại ngữ", null, "ENG101", "Tiếng Anh cơ bản" }
                });

            migrationBuilder.InsertData(
                table: "CourseClasses",
                columns: new[] { "Id", "ClassCode", "DayOfWeek", "EndPeriod", "LecturerId", "MaxCapacity", "Room", "SchoolYear", "Semester", "StartPeriod", "Status", "SubjectId" },
                values: new object[,]
                {
                    { 1, "L01-IT101", 0, 0, 1, 60, "A101", "2024-2025", "HK1-2024", 0, "Đang mở", 1 },
                    { 2, "L01-IT102", 0, 0, 1, 60, "Lab 3", "2024-2025", "HK1-2024", 0, "Đang mở", 2 },
                    { 3, "L01-ECO101", 0, 0, 2, 60, "B202", "2024-2025", "HK1-2024", 0, "Đang mở", 3 },
                    { 4, "L01-ME101", 0, 0, 3, 60, "C303", "2024-2025", "HK1-2024", 0, "Đang mở", 4 },
                    { 5, "L01-PHI101", 0, 0, 4, 60, "D404", "2024-2025", "HK1-2024", 0, "Đang mở", 5 },
                    { 6, "L01-ENG101", 0, 0, 5, 60, "E505", "2024-2025", "HK1-2024", 0, "Đang mở", 6 }
                });

            migrationBuilder.InsertData(
                table: "Enrollments",
                columns: new[] { "Id", "AverageScore", "CourseClassId", "FinalScore", "MidtermScore", "ProcessScore", "StudentId", "TeacherComment" },
                values: new object[,]
                {
                    { 1, 9.6999999999999993, 1, 10.0, 9.5, 9.0, 1, "Xuất sắc" },
                    { 2, 9.3000000000000007, 2, 9.5, 9.0, 9.5, 1, "Rất tốt" },
                    { 3, 8.0999999999999996, 3, 8.5, 7.5, 8.0, 2, "Khá giỏi" },
                    { 4, 4.5, 1, 4.5, 4.0, 5.0, 5, "Cần cố gắng nhiều" },
                    { 5, 7.0, 4, 7.0, 7.0, 7.0, 7, "Học đều" },
                    { 6, 8.8000000000000007, 6, 9.0, 8.5, 9.0, 4, "Good job" },
                    { 7, 8.5999999999999996, 3, 9.0, 8.0, 8.5, 8, "Chăm chỉ" },
                    { 8, 8.1999999999999993, 6, 8.5, 8.0, 8.0, 10, "Giao tiếp tốt" },
                    { 9, 9.0, 5, 9.0, 9.0, 9.0, 12, "Tư duy tốt" },
                    { 10, 9.6999999999999993, 5, 10.0, 9.5, 9.5, 15, "Xuất sắc toàn diện" },
                    { 11, 7.7999999999999998, 5, 7.7999999999999998, 8.0, 7.5, 16, "Khá" },
                    { 12, 9.3000000000000007, 5, 9.5, 9.5, 9.0, 21, "Tốt" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "CourseClasses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CourseClasses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CourseClasses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CourseClasses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CourseClasses",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CourseClasses",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Lecturers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Lecturers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Lecturers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Lecturers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Lecturers",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DropColumn(
                name: "Department",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "CourseClasses");
        }
    }
}
