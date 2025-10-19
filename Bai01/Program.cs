using System;

namespace Bai01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            int Thang, Nam;
            do
            {
                Console.Write("Nhập tháng: ");
                Thang = int.Parse(Console.ReadLine());
                if (Thang < 1 || Thang > 12)
                    Console.WriteLine("Tháng phải nằm trong khoảng từ 1 đến 12. Vui lòng nhập lại.");
            }
            while (Thang < 1 || Thang > 12);

            do
            {
                Console.Write("Nhập năm: ");
                Nam = int.Parse(Console.ReadLine());
                if (Nam <= 0)
                    Console.WriteLine("Năm phải lớn hơn 0. Vui lòng nhập lại.");
            }
            while (Nam <= 0);

            // Xuất ra lịch của tháng đó
            Console.WriteLine($"\nMonth: {Thang:D2}/{Nam}");
            string[] ThuTrongTuan = { "Sun ", "Mon ", "Tue ", "Wed ", "Thu ", "Fri ", "Sat " };
            int NgayTrongThang = DateTime.DaysInMonth(Nam, Thang);
            DateTime NgayDauTien = new DateTime(Nam, Thang, 1);
            int NgayBatDau = (int)NgayDauTien.DayOfWeek;

            // In tiêu đề bảng
            PrintLine();
            foreach (string day in ThuTrongTuan)
                Console.Write($"| {day,-3}");
            Console.WriteLine("|");
            PrintLine();

            int NgayHienTai = 1;

            // Duyệt qua 6 hàng (nhiều nhất 6 tuần)
            for (int week = 0; week < 6; week++)
            {
                for (int dayOfWeek = 0; dayOfWeek < 7; dayOfWeek++)
                {
                    if (week == 0 && dayOfWeek < NgayBatDau || NgayHienTai > NgayTrongThang)
                    {
                        Console.Write("|     ");
                    }
                    else
                    {
                        Console.Write($"| {NgayHienTai,2}  ");
                        NgayHienTai++;
                    }
                }
                Console.WriteLine("|");
                PrintLine();

                if (NgayHienTai > NgayTrongThang) break;
            }
        }

        static void PrintLine()
        {
            Console.WriteLine("-------------------------------------------");
        }
    }
}
