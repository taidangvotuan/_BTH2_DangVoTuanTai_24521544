using System;

namespace Bai04
{
    class PhanSo
    {
        // Các thuộc tính
        private int TuSo;
        private int MauSo;

        // Các phương thức
        public PhanSo()
        {
            TuSo = 0;
            MauSo = 1;
        }

        public PhanSo(int TuSo, int MauSo)
        {
            this.TuSo = TuSo;
            this.MauSo = (MauSo == 0) ? 1 : MauSo;
        }

        public void NhapPhanSo()
        {
            Console.Write("Nhập tử số: ");
            TuSo = int.Parse(Console.ReadLine());
            do
            {
                Console.Write("Nhập mẫu số: ");
                MauSo = int.Parse(Console.ReadLine());
                if (MauSo == 0)
                    Console.WriteLine("Mẫu số phải khác 0. Vui lòng nhập lại!");
            }
            while (MauSo == 0);
            PhanSo.RutGon(this);
        }

        public void XuatPhanSo()
        {
            if (TuSo == 0)
                Console.WriteLine($"{0}");
            else if (MauSo == 1)
                Console.WriteLine($"{TuSo}");
            else
                Console.WriteLine($"{TuSo}/{MauSo}");
        }

        public override string ToString()
        {
            // Nếu mẫu âm → đổi dấu cả tử và mẫu
            if (TuSo == 0)
                return $"{0}";
            else if (MauSo == 1)
                return $"{TuSo}";
            else
                return $"{TuSo}/{MauSo}";
        }

        public static bool operator >(PhanSo a, PhanSo b)
        {
            return (a.TuSo * b.MauSo > b.TuSo * a.MauSo);
        }

        public static bool operator <(PhanSo a, PhanSo b)
        {
            return (a.TuSo * b.MauSo < b.TuSo * a.MauSo);
        }

        public static int UocChungLonNhat(int a, int b)
        {
            if (b == 0)
                return Math.Abs(a);
            return UocChungLonNhat(b, a % b);
        }

        public static PhanSo RutGon(PhanSo a)
        {
            if (a.MauSo < 0)
            {
                a.TuSo = -a.TuSo;
                a.MauSo = -a.MauSo;
            }

            int ucln = UocChungLonNhat(a.TuSo, a.MauSo);
            a.TuSo /= ucln;
            a.MauSo /= ucln;
            return a;
        }

        public static PhanSo operator+(PhanSo a, PhanSo b)
        {
            PhanSo Tong = new PhanSo();
            Tong.TuSo = a.TuSo * b.MauSo + b.TuSo * a.MauSo;
            Tong.MauSo = a.MauSo * b.MauSo;
            return RutGon(Tong);
        }

        public static PhanSo operator -(PhanSo a, PhanSo b)
        {
            PhanSo Hieu = new PhanSo();
            Hieu.TuSo = a.TuSo * b.MauSo - b.TuSo * a.MauSo;
            Hieu.MauSo = a.MauSo * b.MauSo;
            return RutGon(Hieu);
        }

        public static PhanSo operator *(PhanSo a, PhanSo b)
        {
            PhanSo Tich = new PhanSo();
            Tich.TuSo = a.TuSo * b.TuSo;
            Tich.MauSo = a.MauSo * b.MauSo;
            return RutGon(Tich);
        }

        public static PhanSo operator /(PhanSo a, PhanSo b)
        {
            if (b.TuSo == 0)
                return null;
            PhanSo Thuong = new PhanSo();
            Thuong.TuSo = a.TuSo * b.MauSo;
            Thuong.MauSo = a.MauSo * b.TuSo;
            return RutGon(Thuong);
        }

        // Trả về giá trị số thực của phân số
        public double GiaTri()
        {
            return (double)TuSo / MauSo;
        }
    }

    class DanhSachPhanSo
    {
        private List<PhanSo> ds = new List<PhanSo>();

        public void NhapDanhSachPhanSo()
        {
            int n;
            do
            {
                Console.Write("\nNhập số lượng phân số: ");
                n = int.Parse(Console.ReadLine());

                if (n <= 0)
                    Console.WriteLine("Số lượng phân số phải lớn hơn 0. Vui lòng nhập lại.");
            }
            while (n <= 0);
            
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nNhập phân số thứ {i + 1}:");
                PhanSo ps = new PhanSo();
                ps.NhapPhanSo();
                ds.Add(PhanSo.RutGon(ps));
            }
        }

        public void XuatDanhSachPhanSo()
        {
            Console.WriteLine("\nDanh sách phân số sau khi sắp xếp tăng dần:");
            for (int i = 0; i < ds.Count; i++)
                Console.WriteLine($"Phân số {i + 1}: {ds[i]}");
        }

        public PhanSo TimPhanSoLonNhat()
        {
            PhanSo PsLonNhat = ds[0];
            foreach (var ps in ds)
            {
                if (ps > PsLonNhat)
                    PsLonNhat = ps;
            }
            return PsLonNhat;
        }

        // Hàm sắp xếp danh sách tăng dần theo giá trị thực
        public void SapXepPhanSoTang()
        {
            ds.Sort((a, b) => a.GiaTri().CompareTo(b.GiaTri()));
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            PhanSo ps1 = new PhanSo();
            PhanSo ps2 = new PhanSo();

            // Nhập 2 phân số
            ps1.NhapPhanSo();
            ps2.NhapPhanSo();

            // Xuất 2 phân số
            Console.Write("Phân số thứ nhất: ");
            ps1.XuatPhanSo();

            Console.Write("Phân số thứ hai: ");
            ps2.XuatPhanSo();

            // Xuất các giá trị tổng, hiệu, tich, thương 2 phân số
            Console.WriteLine($"Tổng 2 phân số đó là: {ps1 + ps2}");
            Console.WriteLine($"Hiệu 2 phân số đó là: {ps1 - ps2}");
            Console.WriteLine($"Tích 2 phân số đó là: {ps1 * ps2}");

            PhanSo Thuong = ps1 / ps2;

            if (Thuong != null) // Chỉ xuất khi phép chia hợp lệ
            {
                Console.Write("Thương 2 phân số đó là: ");
                Thuong.XuatPhanSo();
            }      
            else
                Console.WriteLine("Phép chia không hợp lệ do có tử số bằng 0.");

            DanhSachPhanSo dsp = new DanhSachPhanSo();

            // Cho phép nhập một dãy các phân số
            dsp.NhapDanhSachPhanSo();

            // Tìm phần số lớn nhất
            Console.WriteLine($"\nPhân số lớn nhất trong danh sách là: {dsp.TimPhanSoLonNhat()}");

            // Sắp xếp các phân số trong dãy tăng dần
            dsp.SapXepPhanSoTang();
            dsp.XuatDanhSachPhanSo();
        }
    }
}
