using System;
using System.Globalization;

namespace Bai02
{
    internal class Program
    {
        static long totalFiles = 0;
        static long totalBytes = 0;
        static long totalDirs = 0;

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Nhập đường dẫn thư mục (ví dụ C:\\Users\\User\\Documents): ");
            string path = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(path))
            {
                Console.WriteLine("Không có đường dẫn hợp lệ. Thoát.");
                return;
            }

            if (!Directory.Exists(path))
            {
                Console.WriteLine($"Thư mục '{path}' không tồn tại.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Directory of " + Path.GetFullPath(path));
            Console.WriteLine();

            try
            {
                ListDirectory(path);
                Console.WriteLine();

                DriveInfo drive = new DriveInfo(Path.GetPathRoot(path));
                long freeBytes = drive.AvailableFreeSpace;

                Console.WriteLine($"    {totalFiles} file(s)\t{FormatBytes(totalBytes)}");
                Console.WriteLine($"    {totalDirs} dir(s)\t{FormatBytes(freeBytes)} free");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Đã xảy ra lỗi: " + ex.Message);
            }
        }

        static void ListDirectory(string path)
        {
            // Liệt kê các file ở thư mục hiện tại
            string[] files;
            try
            {
                files = Directory.GetFiles(path);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Không có quyền truy cập: {path}");
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi đọc files của {path}: {ex.Message}");
                return;
            }

            foreach (var f in files)
            {
                try
                {
                    var fi = new FileInfo(f);
                    string date = fi.LastWriteTime.ToString("MM/dd/yyyy  hh:mm tt", CultureInfo.InvariantCulture);
                    string sizeStr = fi.Length.ToString().PadLeft(15);
                    Console.WriteLine($"{date}    {sizeStr}    {fi.Name}");
                    totalFiles++;
                    totalBytes += fi.Length;
                }
                catch (UnauthorizedAccessException)
                {
                    Console.WriteLine($"(Không có quyền) {f}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"(Lỗi) {f} : {ex.Message}");
                }
            }

            // Liệt kê các thư mục con (để in thư mục hiện tại trước khi đệ quy)
            string[] dirs;
            try
            {
                dirs = Directory.GetDirectories(path);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Không có quyền truy cập thư mục con: {path}");
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi đọc thư mục con của {path}: {ex.Message}");
                return;
            }

            foreach (var d in dirs)
            {
                try
                {
                    var di = new DirectoryInfo(d);
                    string date = di.LastWriteTime.ToString("MM/dd/yyyy  hh:mm tt", CultureInfo.InvariantCulture);
                    Console.WriteLine($"{date}    {"<DIR>".PadLeft(7)}            {di.Name}");
                    totalDirs++;

                    // Đệ quy
                    ListDirectory(d);
                }
                catch (UnauthorizedAccessException)
                {
                    Console.WriteLine($"(Không có quyền) {d}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"(Lỗi) {d} : {ex.Message}");
                }
            }
        }

        static string FormatBytes(long bytes)
        {
            // Trả về chuỗi dễ đọc (ví dụ: "1,234 bytes")
            return bytes.ToString("N0") + " bytes";
        }
    }
}
