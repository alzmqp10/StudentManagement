using ClosedXML.Excel;
using System;
using System.IO;

namespace GenerateTemplate
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Template");
                    var currentRow = 1;

                    // Header
                    worksheet.Cell(currentRow, 1).Value = "Mã SV";
                    worksheet.Cell(currentRow, 2).Value = "Họ và tên";
                    worksheet.Cell(currentRow, 3).Value = "Ngày sinh";
                    worksheet.Cell(currentRow, 4).Value = "Email";
                    worksheet.Cell(currentRow, 5).Value = "SĐT";
                    worksheet.Cell(currentRow, 6).Value = "Lớp";
                    worksheet.Cell(currentRow, 7).Value = "GPA";
                    worksheet.Cell(currentRow, 8).Value = "Địa chỉ";

                    // Sample Data 1
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = "SV_TEST_01";
                    worksheet.Cell(currentRow, 2).Value = "Nguyễn Văn Thử Nghiệm";
                    worksheet.Cell(currentRow, 3).Value = new DateTime(2003, 5, 15);
                    worksheet.Cell(currentRow, 4).Value = "test01@example.com";
                    worksheet.Cell(currentRow, 5).Value = "0912345678";
                    worksheet.Cell(currentRow, 6).Value = "CNTT-K20";
                    worksheet.Cell(currentRow, 7).Value = 8.5;
                    worksheet.Cell(currentRow, 8).Value = "Hà Nội";

                    // Sample Data 2
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = "SV_TEST_02";
                    worksheet.Cell(currentRow, 2).Value = "Trần Thị Demo";
                    worksheet.Cell(currentRow, 3).Value = new DateTime(2004, 8, 20);
                    worksheet.Cell(currentRow, 4).Value = "test02@example.com";
                    worksheet.Cell(currentRow, 5).Value = "0987654321";
                    worksheet.Cell(currentRow, 6).Value = "KT-K20";
                    worksheet.Cell(currentRow, 7).Value = 7.2;
                    worksheet.Cell(currentRow, 8).Value = "Thái Nguyên";

                    var outputPath = Path.Combine("..", "MauNhapLieu_Test.xlsx");
                    workbook.SaveAs(outputPath);
                    Console.WriteLine($"Successfully created template file at: {Path.GetFullPath(outputPath)}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}