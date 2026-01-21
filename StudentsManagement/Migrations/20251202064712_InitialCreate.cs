using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentsManagement.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    StudentCode = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    PhotoPath = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Gender = table.Column<string>(type: "TEXT", nullable: false),
                    IdentityCard = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Class = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Course = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Faculty = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    GPA = table.Column<double>(type: "REAL", nullable: true),
                    TrainingPoint = table.Column<int>(type: "INTEGER", nullable: true),
                    AcademicAchievement = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Province = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Ward = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Address = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    ResidenceType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    PermanentAddress = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    EmergencyContact = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    GuardianName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    DocumentPhotoPath = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    SafetyStatus = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "AcademicAchievement", "Address", "Class", "Course", "CreatedDate", "DateOfBirth", "DocumentPhotoPath", "Email", "EmergencyContact", "Faculty", "FullName", "GPA", "Gender", "GuardianName", "IdentityCard", "Notes", "PermanentAddress", "PhoneNumber", "PhotoPath", "Province", "ResidenceType", "SafetyStatus", "Status", "StudentCode", "TrainingPoint", "UpdatedDate", "Ward" },
                values: new object[,]
                {
                    { 1, "Xuất sắc", "Tổ 8, Khu trọ sinh viên", "CNTT-K19A", "K19", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2003, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "nguyenvana@example.com", "0987654321", "Công nghệ thông tin", "Nguyễn Văn An", 9.5, "Nam", null, "001203012345", "Sinh viên tích cực, có thành tích học tập tốt", "Xã Hợp Thành, Huyện Yên Lạc, Tỉnh Vĩnh Phúc", "0912345678", null, "Thái Nguyên", "Ở trọ", "An toàn", "Đang học", "SV001", 90, null, "Phường Quang Trung" },
                    { 2, "Giỏi", "KTX Mỹ Đình", "KT-K19B", "K19", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2003, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "tranthib@example.com", "0901234567", "Kinh tế", "Trần Thị Bích", 8.0, "Nữ", null, "001203012346", "Tham gia nhiều hoạt động đoàn thể", "Thị trấn Hùng Sơn, Huyện Lâm Thao, Tỉnh Phú Thọ", "0987654321", null, "Hà Nội", "Ký túc xá", "An toàn", "Đang học", "SV002", 85, null, "Phường Dịch Vọng" },
                    { 3, "Khá", "Số 10, Đường Hùng Vương", "CNTT-K18C", "K18", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2002, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "levanc@example.com", "0912345679", "Công nghệ thông tin", "Lê Văn Cường", 6.5, "Nam", null, "001203012347", "Cần cố gắng hơn trong học tập", "Xã Tân Mỹ, Huyện Lạng Giang, Tỉnh Bắc Giang", "0901234567", null, "Bắc Giang", "Ở trọ", "An toàn", "Đang học", "SV003", 70, null, "Phường Ngô Quyền" },
                    { 4, "Giỏi", "Tổ 5, Khu dân cư số 3", "NNA-K20A", "K20", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2004, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "phamthid@example.com", "0934567890", "Ngoại ngữ", "Phạm Thị Dung", 8.8000000000000007, "Nữ", null, "001203012348", "Sinh viên giỏi tiếng Anh", "Phường Tân Thịnh, TP Thái Nguyên, Tỉnh Thái Nguyên", "0923456789", null, "Thái Nguyên", "Ở cùng gia đình", "An toàn", "Đang học", "SV004", 92, null, "Phường Tân Thịnh" },
                    { 5, "Yếu", "KTX khu B", "CNTT-K19A", "K19", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2003, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "hoangvane@example.com", "0956789012", "Công nghệ thông tin", "Hoàng Văn Em", 4.5, "Nam", null, "001203012349", "Cần theo dõi kết quả học tập sát sao", "Xã Cao Lâu, Huyện Cao Lộc, Tỉnh Lạng Sơn", "0945678901", null, "Lạng Sơn", "Ký túc xá", "Bị ảnh hưởng", "Cảnh báo học vụ", "SV005", 50, null, "Phường Tam Thanh" },
                    { 6, "Xuất sắc", "Số 15, Ngõ 100, Đường Chùa Láng", "KT-K18A", "K18", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2002, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ngothilan@example.com", "0978901234", "Kinh tế", "Ngô Thị Lan", 9.1999999999999993, "Nữ", null, "001203012350", "Lớp trưởng gương mẫu", "Phường Láng Thượng, Quận Đống Đa, Hà Nội", "0967890123", null, "Hà Nội", "Ở trọ", "An toàn", "Đang học", "SV006", 95, null, "Phường Láng Thượng" },
                    { 7, "Khá", "KTX khu C", "CK-K17C", "K17", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2001, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "dovanhung@example.com", "0990123456", "Cơ khí", "Đỗ Văn Hùng", 7.0, "Nam", null, "001203012351", "Thành viên CLB Robocon", "Xã Giao Thủy, Huyện Giao Thủy, Tỉnh Nam Định", "0989012345", null, "Nam Định", "Ký túc xá", "An toàn", "Đang học", "SV007", 75, null, "Phường Lộc Vượng" },
                    { 8, "Giỏi", "Số 20, Đường Lê Quý Đôn", "KT-K19C", "K19", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2003, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "buithimai@example.com", "0922345678", "Kế toán", "Bùi Thị Mai", 8.5, "Nữ", null, "001203012352", "Chăm chỉ, cẩn thận", "Xã Đông Hưng, Huyện Đông Hưng, Tỉnh Thái Bình", "0911234567", null, "Thái Bình", "Ở trọ", "An toàn", "Đang học", "SV008", 88, null, "Phường Đề Thám" },
                    { 9, "Khá", "KTX khu A", "CNTT-K20B", "K20", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2004, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "vuvanam@example.com", "0944567890", "Công nghệ thông tin", "Vũ Văn Nam", 7.5, "Nam", null, "001203012353", "Yêu thích lập trình web", "Phường Lạch Tray, Quận Ngô Quyền, TP Hải Phòng", "0933456789", null, "Hải Phòng", "Ký túc xá", "An toàn", "Đang học", "SV009", 80, null, "Phường Lạch Tray" },
                    { 10, "Giỏi", "Số 5, Ngõ 2, Đường Nguyễn Trãi", "DL-K18B", "K18", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2002, 4, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "dangthihoa@example.com", "0966789012", "Du lịch", "Đặng Thị Hoa", 8.1999999999999993, "Nữ", null, "001203012354", "Năng động, giao tiếp tốt", "Xã Khoái Châu, Huyện Khoái Châu, Tỉnh Hưng Yên", "0955678901", null, "Hưng Yên", "Ở trọ", "An toàn", "Đang học", "SV010", 85, null, "Phường Hiến Nam" },
                    { 11, "Trung bình", "KTX khu B", "CNTT-K19C", "K19", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2003, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "lyvankien@example.com", "0988901234", "Công nghệ thông tin", "Lý Văn Kiên", 5.5, "Nam", null, "001203012355", "Cần hỗ trợ thêm về môn Toán", "Xã Trùng Khánh, Huyện Trùng Khánh, Tỉnh Cao Bằng", "0977890123", null, "Cao Bằng", "Ký túc xá", "Chưa cập nhật", "Đang học", "SV011", 60, null, "Phường Hợp Giang" },
                    { 12, "Xuất sắc", "Số 12, Đường Võ Nguyên Giáp", "SP-K17A", "K17", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2001, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "truongthingoc@example.com", "0910123456", "Sư phạm", "Trương Thị Ngọc", 9.0, "Nữ", null, "001203012356", "Đạt giải Nhì nghiệp vụ sư phạm", "Xã Ba Bể, Huyện Ba Bể, Tỉnh Bắc Kạn", "0999012345", null, "Bắc Kạn", "Ở trọ", "An toàn", "Đang học", "SV012", 94, null, "Phường Đức Xuân" },
                    { 13, "Khá", "Tổ 10, Phường Thịnh Đán", "DT-K20A", "K20", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2004, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "nguyenvanminh@example.com", "0932345678", "Điện tử", "Nguyễn Văn Minh", 7.2000000000000002, "Nam", null, "001203012357", "Thích sửa chữa thiết bị điện tử", "Phường Thịnh Đán, TP Thái Nguyên, Tỉnh Thái Nguyên", "0921234567", null, "Thái Nguyên", "Ở cùng gia đình", "An toàn", "Đang học", "SV013", 78, null, "Phường Thịnh Đán" },
                    { 14, "Khá", "KTX khu C", "XD-K18C", "K18", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2002, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "tranvanlong@example.com", "0954567890", "Xây dựng", "Trần Văn Long", 6.7999999999999998, "Nam", null, "001203012358", "Tham gia đội bóng đá khoa", "Phường Thanh Xuân Trung, Quận Thanh Xuân, Hà Nội", "0943456789", null, "Hà Nội", "Ký túc xá", "An toàn", "Đang học", "SV014", 72, null, "Phường Thanh Xuân Trung" },
                    { 15, "Xuất sắc", "Số 8, Đường Lê Lai", "YD-K19A", "K19", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2003, 8, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "lethituyet@example.com", "0976789012", "Y dược", "Lê Thị Tuyết", 9.5999999999999996, "Nữ", null, "001203012359", "Thủ khoa đầu vào", "Xã Hoằng Hóa, Huyện Hoằng Hóa, Tỉnh Thanh Hóa", "0965678901", null, "Thanh Hóa", "Ở trọ", "An toàn", "Đang học", "SV015", 98, null, "Phường Đông Vệ" },
                    { 16, "Khá", "KTX khu A", "L-K17B", "K17", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2001, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "phamvanquyet@example.com", "0998901234", "Luật", "Phạm Văn Quyết", 7.7999999999999998, "Nam", null, "001203012360", "Thành viên CLB Lý luận trẻ", "Xã Nam Đàn, Huyện Nam Đàn, Tỉnh Nghệ An", "0987890123", null, "Nghệ An", "Ký túc xá", "An toàn", "Đang học", "SV016", 82, null, "Phường Hưng Dũng" },
                    { 17, "Giỏi", "Số 30, Đường Trần Phú", "KT-K20A", "K20", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2004, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "hoangthithu@example.com", "0920123456", "Kinh tế", "Hoàng Thị Thu", 8.0999999999999996, "Nữ", null, "001203012361", "Hát hay, múa giỏi", "Xã Kỳ Anh, Huyện Kỳ Anh, Tỉnh Hà Tĩnh", "0919012345", null, "Hà Tĩnh", "Ở trọ", "An toàn", "Đang học", "SV017", 86, null, "Phường Bắc Hà" },
                    { 18, "Trung bình", "KTX khu B", "CNTT-K19B", "K19", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2003, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "ngovantai@example.com", "0942345678", "Công nghệ thông tin", "Ngô Văn Tài", 6.0, "Nam", null, "001203012362", "Cần chú ý đi học đầy đủ", "Phường Bãi Cháy, TP Hạ Long, Tỉnh Quảng Ninh", "0931234567", null, "Quảng Ninh", "Ký túc xá", "An toàn", "Đang học", "SV018", 65, null, "Phường Bãi Cháy" },
                    { 19, "Giỏi", "Số 25, Đường Nguyễn Lương Bằng", "KT-K18C", "K18", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2002, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "dothihanh@example.com", "0964567890", "Kế toán", "Đỗ Thị Hạnh", 8.6999999999999993, "Nữ", null, "001203012363", "Cẩn thận, tỉ mỉ", "Xã Chí Linh, Huyện Chí Linh, Tỉnh Hải Dương", "0953456789", null, "Hải Dương", "Ở trọ", "An toàn", "Đang học", "SV019", 90, null, "Phường Thanh Bình" },
                    { 20, "Khá", "KTX khu C", "CK-K17A", "K17", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2001, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "buivandung@example.com", "0986789012", "Cơ khí", "Bùi Văn Dũng", 6.9000000000000004, "Nam", null, "001203012364", "Thích chế tạo máy", "Xã Tam Đảo, Huyện Tam Đảo, Tỉnh Vĩnh Phúc", "0975678901", null, "Vĩnh Phúc", "Ký túc xá", "An toàn", "Đang học", "SV020", 74, null, "Phường Liên Bảo" },
                    { 21, "Xuất sắc", "Số 40, Đường Hùng Vương", "SP-K19B", "K19", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2003, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "vuthithao@example.com", "0918901234", "Sư phạm", "Vũ Thị Thảo", 9.3000000000000007, "Nữ", null, "001203012365", "Giọng nói truyền cảm", "Xã Thanh Sơn, Huyện Thanh Sơn, Tỉnh Phú Thọ", "0997890123", null, "Phú Thọ", "Ở trọ", "An toàn", "Đang học", "SV021", 96, null, "Phường Gia Cẩm" },
                    { 22, "Khá", "KTX khu A", "CNTT-K20C", "K20", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2004, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "dangvanlam@example.com", "0930123456", "Công nghệ thông tin", "Đặng Văn Lâm", 7.5, "Nam", null, "001203012366", "Hòa đồng, vui vẻ", "Xã Na Hang, Huyện Na Hang, Tỉnh Tuyên Quang", "0929012345", null, "Tuyên Quang", "Ký túc xá", "An toàn", "Đang học", "SV022", 80, null, "Phường Tân Quang" },
                    { 23, "Trung bình", "KTX khu B", "DL-K18A", "K18", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2002, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "lythimo@example.com", "0952345678", "Du lịch", "Lý Thị Mơ", 6.2000000000000002, "Nữ", null, "001203012367", "Cần cải thiện kỹ năng tiếng Anh", "Xã Đồng Văn, Huyện Đồng Văn, Tỉnh Hà Giang", "0941234567", null, "Hà Giang", "Ký túc xá", "Chưa cập nhật", "Đang học", "SV023", 68, null, "Phường Trần Phú" },
                    { 24, "Khá", "Số 18, Đường Điện Biên", "DT-K19B", "K19", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2003, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "truongvanphuc@example.com", "0974567890", "Điện tử", "Trương Văn Phúc", 7.0, "Nam", null, "001203012368", "Chăm chỉ thực hành", "Xã Mù Cang Chải, Huyện Mù Cang Chải, Tỉnh Yên Bái", "0963456789", null, "Yên Bái", "Ở trọ", "An toàn", "Đang học", "SV024", 75, null, "Phường Đồng Tâm" },
                    { 25, "Giỏi", "KTX khu C", "YD-K17B", "K17", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2001, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "nguyenthixuan@example.com", "0996789012", "Y dược", "Nguyễn Thị Xuân", 8.9000000000000004, "Nữ", null, "001203012369", "Tích cực tham gia tình nguyện", "Xã Sa Pa, Thị xã Sa Pa, Tỉnh Lào Cai", "0985678901", null, "Lào Cai", "Ký túc xá", "An toàn", "Đang học", "SV025", 92, null, "Phường Cốc Lếu" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");
        }
    }
}
