using System;
using System.Text.Unicode;
using System.Collections.Generic;
using System.Linq;

namespace Bai05
{
    // ===== Lớp cơ sở KhuDat =====
    // Biểu diễn thông tin chung của một khu đất (bất động sản)
    class KhuDat
    {
        // Các thuộc tính protected cho phép lớp dẫn xuất kế thừa
        protected string DiaDiem;   // Địa điểm khu đất
        protected long GiaBan;        // Giá bán (VND)
        protected double DienTich;   // Diện tích (m2)

        // Hàm tạo mặc định
        public KhuDat()
        {
            DiaDiem = "";
            GiaBan = 0;
            DienTich = 0;
        }

        // Hàm tạo có tham số
        public KhuDat(string DiaDiem, long GiaBan, double DienTich)
        {
            this.DiaDiem = DiaDiem;
            this.GiaBan = GiaBan;
            this.DienTich = DienTich;
        }

        // ===== Các phương thức getter ảo =====
        public virtual long LayGiaBan() => GiaBan;
        public virtual double LayDienTich() => DienTich;
        public virtual string LayDiaDiem() => DiaDiem;

        // ===== Nhập thông tin cơ bản của khu đất =====
        public virtual void Nhap()
        {
            Console.Write("Nhập địa điểm: ");
            DiaDiem = Console.ReadLine();

            // Nhập giá bán hợp lệ (phải > 0)
            do
            {
                Console.Write("Nhập giá bán (VND): ");
                GiaBan = long.Parse(Console.ReadLine());
                if (GiaBan <= 0)
                    Console.WriteLine("Giá bán phải lớn hơn 0. Vui lòng nhập lại!");
            }
            while (GiaBan <= 0);

            // Nhập diện tích hợp lệ (phải > 0)
            do
            {
                Console.Write("Nhập diện tích (m2): ");
                DienTich = double.Parse(Console.ReadLine());
                if (DienTich <= 0)
                    Console.WriteLine("Diện tích phải lớn hơn 0. Vui lòng nhập lại!");
            }
            while (DienTich <= 0);
        }

        // ===== Xuất thông tin khu đất =====
        public virtual void Xuat()
        {
            Console.WriteLine($"Địa điểm: {DiaDiem}");
            Console.WriteLine($"Giá bán: {GiaBan}");
            Console.WriteLine($"Diện tích: {DienTich}");
        }

        // ===== Kiểm tra điều kiện đặc biệt (ảo) =====
        // Khu đất được xem là "đặc biệt" nếu diện tích > 100 m2
        public virtual bool ThoaDieuKienDacBiet()
        {
            return (DienTich > 100);
        }

        // ===== Kiểm tra điều kiện tìm kiếm =====
        // Trả về true nếu khu đất thỏa 3 điều kiện:
        //  - Địa điểm chứa chuỗi tìm kiếm (không phân biệt hoa thường)
        //  - Giá bán <= giá tối đa
        //  - Diện tích >= diện tích tối thiểu
        public virtual bool ThoaDieuKienTimKiem(string DiaDiem, long GiaMax, double DienTichMin)
        {
            return LayDiaDiem().ToLower().Contains(DiaDiem.ToLower())
                && LayGiaBan() <= GiaMax
                && LayDienTich() >= DienTichMin;
        }
    }

    // ===== Lớp dẫn xuất NhaPho =====
    // Kế thừa từ KhuDat, bổ sung thông tin về năm xây dựng và số tầng
    class NhaPho : KhuDat
    {
        private int NamXayDung;
        private int SoTang;

        public NhaPho() : base()
        {
            NamXayDung = 0;
            SoTang = 0;
        }

        public NhaPho(string DiaDiem, long GiaBan, double DienTich, int NamXayDung, int SoTang)
        : base(DiaDiem, GiaBan, DienTich)
        {
            this.NamXayDung = NamXayDung;
            this.SoTang = SoTang;
        }

        // ===== Nhập thông tin nhà phố =====
        public override void Nhap()
        {
            base.Nhap(); // Gọi nhập thông tin cơ bản từ lớp cha

            // Nhập năm xây dựng hợp lệ
            do
            {
                Console.Write("Nhập năm xây dựng: ");
                NamXayDung = int.Parse(Console.ReadLine());
                if (NamXayDung <= 0 || NamXayDung > DateTime.Now.Year)
                    Console.WriteLine("Năm xây dựng không hợp lệ. Vui lòng nhập lại!");
            }
            while (NamXayDung <= 0 || NamXayDung > DateTime.Now.Year);

            // Nhập số tầng hợp lệ
            do
            {
                Console.Write("Nhập số tầng: ");
                SoTang = int.Parse(Console.ReadLine());
                if (SoTang <= 0)
                    Console.WriteLine("Số tầng phải lớn hơn 0. Vui lòng nhập lại!");
            }
            while (SoTang <= 0);
        }

        // ===== Xuất thông tin nhà phố =====
        public override void Xuat()
        {
            Console.WriteLine(">>> Nhà Phố:");
            base.Xuat();
            Console.WriteLine($"Năm xây dựng: {NamXayDung}");
            Console.WriteLine($"Số tầng: {SoTang}");
        }

        // ===== Điều kiện đặc biệt cho Nhà Phố =====
        // Thỏa nếu diện tích > 60 m2 và năm xây dựng >= 2019
        public override bool ThoaDieuKienDacBiet()
        {
            return (DienTich > 60 && NamXayDung >= 2019);
        }
    }

    // ===== Lớp dẫn xuất ChungCu =====
    // Biểu diễn thông tin căn hộ chung cư
    class ChungCu : KhuDat
    {
        private int Tang; // Tầng của căn hộ

        public ChungCu() : base()
        {
            Tang = 0;
        }

        public ChungCu(string DiaDiem, long GiaBan, double DienTich, int Tang)
        : base(DiaDiem, GiaBan, DienTich)
        {
            this.Tang = Tang;
        }

        // ===== Nhập thông tin chung cư =====
        public override void Nhap()
        {
            base.Nhap();
            do
            {
                Console.Write("Nhập tầng chung cư: ");
                Tang = int.Parse(Console.ReadLine());
                if (Tang <= 0)
                    Console.WriteLine("Số tầng phải lớn hơn 0. Vui lòng nhập lại!");
            }
            while (Tang <= 0);
        }

        // ===== Xuất thông tin chung cư =====
        public override void Xuat()
        {
            Console.WriteLine(">>> Chung Cư:");
            base.Xuat();
            Console.WriteLine($"Chung cư tầng: {Tang}");
        }
    }

    // ===== Lớp DanhSachKhuDat =====
    // Quản lý danh sách các bất động sản (khu đất, nhà phố, chung cư)
    class DanhSachKhuDat
    {
        private List<KhuDat> DsBatDongSan = new List<KhuDat>(); // Danh sách đa hình

        // ===== Nhập danh sách bất động sản =====
        public void Nhap()
        {
            int chon;
            do
            {
                Console.WriteLine("1. Nhập Khu Đất");
                Console.WriteLine("2. Nhập Nhà Phố");
                Console.WriteLine("3. Nhập Chung Cư");
                Console.WriteLine("0. Thoát nhập");
                Console.Write("Chọn loại muốn nhập: ");

                // Kiểm tra đầu vào hợp lệ
                if (!int.TryParse(Console.ReadLine(), out chon))
                {
                    Console.WriteLine("Vui lòng nhập số nguyên từ 0 đến 3!");
                    continue;
                }

                if (chon < 0 || chon > 3)
                {
                    Console.WriteLine("Bạn chỉ được nhập 0, 1, 2 hoặc 3. Vui lòng nhập lại!");
                    continue;
                }

                if (chon == 0)
                {
                    Console.WriteLine("Kết thúc nhập!");
                    break;
                }

                // Tạo đối tượng tương ứng theo lựa chọn
                KhuDat k = null;
                switch (chon)
                {
                    case 1: k = new KhuDat(); break;
                    case 2: k = new NhaPho(); break;
                    case 3: k = new ChungCu(); break;
                }

                // Nhập thông tin và thêm vào danh sách
                if (k != null)
                {
                    Console.WriteLine($"\n--- Nhập thông tin {k.GetType().Name} ---");
                    k.Nhap();
                    DsBatDongSan.Add(k);
                }
            } 
            while (true);
        }

        // ===== Xuất toàn bộ danh sách =====
        public void Xuat()
        {
            Console.WriteLine("\n===== DANH SÁCH BẤT ĐỘNG SẢN =====");
            foreach (var k in DsBatDongSan)
            {
                k.Xuat();
                Console.WriteLine();
            }
        }

        // ===== Tính tổng giá bán theo từng loại =====
        public void TongGiaBanTheoLoai()
        {
            long TongKhuDat = 0, TongNhaPho = 0, TongChungCu = 0;

            // Cộng tổng theo kiểu đối tượng
            foreach (var k in DsBatDongSan)
            {
                if (k.GetType() == typeof(KhuDat)) TongKhuDat += k.LayGiaBan();
                else if (k.GetType() == typeof(NhaPho)) TongNhaPho += k.LayGiaBan();
                else if (k.GetType() == typeof(ChungCu)) TongChungCu += k.LayGiaBan();
            }

            Console.WriteLine("\n===== TỔNG GIÁ BÁN THEO LOẠI =====");
            Console.WriteLine($"Khu đất: {TongKhuDat:N0} VND");
            Console.WriteLine($"Nhà phố: {TongNhaPho:N0} VND");
            Console.WriteLine($"Chung cư: {TongChungCu:N0} VND");
        }

        // ===== Xuất danh sách các khu đất thỏa điều kiện đặc biệt =====
        public void XuatTheoDieuKienDacBiet()
        {
            bool CoBDS = false;
            Console.WriteLine("\n===== CÁC BẤT ĐỘNG SẢN ĐẶC BIỆT =====");
            var kq = DsBatDongSan.Where(k => k.ThoaDieuKienDacBiet());
            foreach (var k in kq)
            {
                k.Xuat();
                CoBDS = true;
            }
            if (!CoBDS)
                Console.WriteLine("Không có bất động sản nào thỏa điều kiện đặc biệt.");
            else
                Console.WriteLine();
        }

        // ===== Tìm kiếm bất động sản theo tiêu chí =====
        public void TimKiem(string DiaDiem, long GiaMax, double DienTichMin)
        {
            Console.WriteLine("\n===== KẾT QUẢ TÌM KIẾM =====");
            var kq = DsBatDongSan.Where(k => (k is NhaPho || k is ChungCu) && k.ThoaDieuKienTimKiem(DiaDiem, GiaMax, DienTichMin));

            if (!kq.Any())
                Console.WriteLine("Không có kết quả phù hợp.");
            else
                foreach (var k in kq)
                    k.Xuat();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Tạo danh sách bất động sản và nhập dữ liệu
            DanhSachKhuDat ds = new DanhSachKhuDat();
            ds.Nhap();

            // Xuất toàn bộ danh sách
            ds.Xuat();

            // Tính tổng giá bán theo loại
            ds.TongGiaBanTheoLoai();

            // Xuất các bất động sản đặc biệt
            ds.XuatTheoDieuKienDacBiet();

            // Chức năng tìm kiếm
            Console.WriteLine("\n===== TÌM KIẾM =====");
            Console.Write("Nhập địa điểm cần tìm: ");
            string DiaDiem = Console.ReadLine();
            Console.Write("Nhập giá tối đa: ");
            long GiaMax = long.Parse(Console.ReadLine());
            Console.Write("Nhập diện tích tối thiểu: ");
            double DienTichMin = double.Parse(Console.ReadLine());

            ds.TimKiem(DiaDiem, GiaMax, DienTichMin);
        }
    }
}
