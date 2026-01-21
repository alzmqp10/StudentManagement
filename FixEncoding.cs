using System;
using System.IO;
using System.Text;

class FixEncoding
{
    static void Main()
    {
        string viewsPath = @"StudentsManagement\Views";
        
        foreach (string file in Directory.GetFiles(viewsPath, "*.cshtml", SearchOption.AllDirectories))
        {
            try
            {
                // ??c n?i dung file v?i encoding hi?n t?i
                string content = File.ReadAllText(file, Encoding.Default);
                
                // Ghi l?i v?i UTF-8 BOM
                File.WriteAllText(file, content, new UTF8Encoding(true));
                
                Console.WriteLine($"Fixed: {file}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fixing {file}: {ex.Message}");
            }
        }
        
        Console.WriteLine("\nDone! All files converted to UTF-8 with BOM.");
    }
}
