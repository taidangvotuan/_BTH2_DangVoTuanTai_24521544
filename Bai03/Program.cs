using System;
using System.Net.Sockets;

namespace Bai03
{
    internal class Program
    {
        static int [,] NhapMaTran(int SoHang, int SoCot)
        {
            int[,] matrix = new int[SoHang, SoCot];
            for (int i = 0; i < SoHang; i++)
            {
                for (int j = 0; j < SoCot; j++)
                {
                    Console.Write($"Nhập phần tử [{i},{j}]: ");
                    matrix[i, j] = int.Parse(Console.ReadLine());
                }
            }
            return matrix;
        }

        static void XuatMaTran(int[,] matrix, int SoHang, int SoCot)
        {
            Console.WriteLine("\nMa trận vừa nhập là:");
            for (int i = 0; i < SoHang; i++)
            {
                for (int j = 0; j < SoCot; j++)
                    Console.Write(matrix[i, j] + " ");
                Console.WriteLine();
            }
        }

        static bool TimPhanTuTrongMaTran(int[,] matrix, int SoHang, int SoCot, int x)
        {
            // Tạo mảng 1 chiều tạm từ ma trận (không thay đổi ma trận gốc)
            int n = SoHang * SoCot;
            int[] temp = new int[n];
            int k = 0;
            for (int i = 0; i < SoHang; i++)
                for (int j = 0; j < SoCot; j++)
                    temp[k++] = matrix[i, j];

            // Sắp xếp mảng tạm tăng dần
            Array.Sort(temp);

            // Binary search trên mảng tạm
            int left = 0, right = n - 1;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                if (temp[mid] == x) return true;
                else if (temp[mid] < x) left = mid + 1;
                else right = mid - 1;
            }
            return false;
        }

        static bool KiemTraNguyenTo(int n)
        {
            if (n < 2)
                return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i == 0)
                    return false;
            return true;
        }

        static List<int> DongCoNhieuSoNguyenToNhat(int[,] matrix, int SoHang, int SoCot)
        {
            int SoNguyenToMax = 0;
            List<int> dsDong = new List<int>();
            for (int i = 0; i < SoHang; i++)
            {
                int Dem = 0;
                for (int j = 0; j < SoCot; j++)
                {
                    if (KiemTraNguyenTo(matrix[i, j]))
                        Dem++;
                }
                if (Dem > SoNguyenToMax)
                {
                    SoNguyenToMax = Dem;
                    dsDong.Clear();      // xóa danh sách cũ vì tìm thấy dòng có nhiều hơn
                    dsDong.Add(i);
                }
                else if (Dem == SoNguyenToMax && SoNguyenToMax > 0)
                {
                    dsDong.Add(i);     // chỉ thêm nếu có ít nhất 1 số nguyên tố
                }
            }
            return dsDong;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            // Câu 3a
            int SoHang, SoCot;
            do
            {
                Console.Write("Nhập số hàng của ma trận: ");
                SoHang = int.Parse(Console.ReadLine());
                if (SoHang <= 0)
                    Console.WriteLine("Số hàng của ma trận phải lớn hơn 0. Vui lòng nhập lại!");
            }
            while (SoHang <= 0);

            do
            {
                Console.Write("Nhập số cột của ma trận: ");
                SoCot = int.Parse(Console.ReadLine());
                if (SoCot <= 0)
                    Console.WriteLine("Số cột của ma trận phải lớn hơn 0. Vui lòng nhập lại!");
            }
            while (SoCot <= 0);
            int[,] MaTran = NhapMaTran(SoHang, SoCot);
            XuatMaTran(MaTran, SoHang, SoCot);

            // Câu 3b
            Console.Write("Nhập phần tử cần tìm kiếm: ");
            int x = int.Parse(Console.ReadLine());
            if (TimPhanTuTrongMaTran(MaTran, SoHang, SoCot, x))
                Console.WriteLine($"Tìm thấy {x} trong ma trận.");
            else
                Console.WriteLine($"Không tìm thấy {x} trong ma trận.");

            // Câu 3c
            Console.Write("Các phần tử trong ma trận là số nguyên tố: ");
            bool coNguyenTo = false;
            for (int i = 0; i < MaTran.GetLength(0); i++)
            {
                for (int j = 0; j < MaTran.GetLength(1); j++)
                {
                    if (KiemTraNguyenTo(MaTran[i, j]))
                    {
                        Console.Write(MaTran[i, j] + " ");
                        coNguyenTo = true; // Đánh dấu có ít nhất 1 số nguyên tố
                    }
                }
            }
            if (!coNguyenTo)
                Console.WriteLine("Không có số nguyên tố trong ma trận.");
            else
                Console.WriteLine(); // Xuống dòng sau khi in xong

            // Câu 3d
            var CacDong = DongCoNhieuSoNguyenToNhat(MaTran, SoHang, SoCot);
            if (CacDong.Count == 0)
                Console.WriteLine("Không có dòng nào chứa số nguyên tố trong ma trận.");
            else
            {
                foreach (var dong in CacDong)
                    Console.WriteLine($"\nDòng có nhiều số nguyên tố nhất trong ma trận là dòng {dong + 1}.\n");
            }
        }
    }
}
