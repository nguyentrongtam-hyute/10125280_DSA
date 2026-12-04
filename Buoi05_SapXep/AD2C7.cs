using System;
using System.Globalization;
namespace Buoi05_SapXep
{
    class AD2C7
    {
        struct SinhVien
        {
            public string MaSV;
            public string HoTen;
            public double Diem1;
            public double Diem2;
            public double Diem3;
            public double DiemTB;
        }
        static string F(double d)
        {
            return d.ToString("0.00", CultureInfo.InvariantCulture);
        }
        static double DocDiem(string nhan)
        {
            Console.Write(nhan);
            return double.Parse(Console.ReadLine().Replace(',', '.'), CultureInfo.InvariantCulture);
        }
        static SinhVien TaoSV(string ma, string ten, double d1, double d2, double d3)
        {
            SinhVien v = new SinhVien();
            v.MaSV = ma;
            v.HoTen = ten;
            v.Diem1 = d1;
            v.Diem2 = d2;
            v.Diem3 = d3;
            v.DiemTB = (d1 + d2 + d3) / 3;
            return v;
        }
        static SinhVien[] NhapDS(int n)
        {
            SinhVien[] ds = new SinhVien[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Sinh viên thứ " + (i + 1));
                Console.Write(" Mã sinh viên: ");
                string ma = Console.ReadLine();
                Console.Write("  Họ tên: ");
                string ten = Console.ReadLine();
                double d1 = DocDiem(" Điểm môn 1: ");
                double d2 = DocDiem(" Điểm môn 2: ");
                double d3 = DocDiem(" Điểm môn 3: ");
                ds[i] = TaoSV(ma, ten, d1, d2, d3);
            }
            return ds;
        }
        static SinhVien[] DanhSachMau()
        {
            return new SinhVien[]
            {
                TaoSV("SV01", "Trần Thị Bình", 6.5, 7, 7.5),
                TaoSV("SV02", "Nguyễn Văn An", 8, 7, 9),
                TaoSV("SV03", "Lê Hoàng Cường", 9, 9.5, 8.5),
                TaoSV("SV04", "Phạm Minh Đức", 5, 6, 4),
                TaoSV("SV05", "Vũ Thu Hà", 7, 8, 8)
            };
        }
        static SinhVien[] LayDanhSach()
        {
            Console.Write("Nhập số sinh viên: ");
            string s = Console.ReadLine();
            int n = string.IsNullOrWhiteSpace(s) ? 0 : int.Parse(s);
            if (n > 0)
                return NhapDS(n);
            return DanhSachMau();
        }
        static void In(SinhVien[] ds)
        {
            Console.WriteLine("{0,-8}{1,-22}{2,8}{3,8}{4,8}{5,10}", "Mã SV", "Họ tên", "Môn 1", "Môn 2", "Môn 3", "ĐTB");
            for (int i = 0; i < ds.Length; i++)
                Console.WriteLine("{0,-8}{1,-22}{2,8}{3,8}{4,8}{5,10}", ds[i].MaSV, ds[i].HoTen, F(ds[i].Diem1), F(ds[i].Diem2), F(ds[i].Diem3), F(ds[i].DiemTB));
        }
        static void SapXepTheoHoTen(SinhVien[] ds)
        {
            for (int i = 0; i < ds.Length - 1; i++)
                for (int j = 0; j < ds.Length - 1 - i; j++)
                    if (ds[j].HoTen.CompareTo(ds[j + 1].HoTen) > 0)
                    {
                        SinhVien tam = ds[j];
                        ds[j] = ds[j + 1];
                        ds[j + 1] = tam;
                    }
        }
        public static void Run()
        {
            SinhVien[] ds = LayDanhSach();
            Console.WriteLine("Danh sách ban đầu:");
            In(ds);
            SapXepTheoHoTen(ds);
            Console.WriteLine("Danh sách sau khi sắp xếp theo họ tên:");
            In(ds);
        }
    }
}
