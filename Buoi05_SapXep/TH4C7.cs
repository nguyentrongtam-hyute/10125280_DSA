using System;
using System.Globalization;
namespace Buoi05_SapXep
{
    class TH4C7
    {
        struct SinhVien
        {
            public string MaSV;
            public string Ten;
            public string NgaySinh;
            public string QueQuan;
            public string Lop;
            public double DiemTB;
        }
        static SinhVien[] ds = new SinhVien[0];
        static SinhVien TaoSV(string ma, string ten, string ns, string que, string lop, double diem)
        {
            SinhVien v = new SinhVien();
            v.MaSV = ma;
            v.Ten = ten;
            v.NgaySinh = ns;
            v.QueQuan = que;
            v.Lop = lop;
            v.DiemTB = diem;
            return v;
        }
        static void NhapDS()
        {
            Console.Write("Nhập số sinh viên: ");
            int n = int.Parse(Console.ReadLine());
            ds = new SinhVien[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Sinh viên thứ " + (i + 1));
                Console.Write(" Mã sinh viên: ");
                ds[i].MaSV = Console.ReadLine();
                Console.Write(" Tên: ");
                ds[i].Ten = Console.ReadLine();
                Console.Write(" Ngày sinh (dd/MM/yyyy): ");
                ds[i].NgaySinh = Console.ReadLine();
                Console.Write(" Quê quán: ");
                ds[i].QueQuan = Console.ReadLine();
                Console.Write(" Lớp: ");
                ds[i].Lop = Console.ReadLine();
                Console.Write("  Điểm TB: ");
                ds[i].DiemTB = double.Parse(Console.ReadLine().Replace(',', '.'), CultureInfo.InvariantCulture);
            }
        }
        static void NapMau()
        {
            ds = new SinhVien[]
            {
                TaoSV("SV003", "Nguyễn Văn An", "12/05/2005", "Hà Nội", "CNTT1", 8.25),
                TaoSV("SV001", "Trần Thị Bình", "03/11/2005", "Hải Phòng", "CNTT2", 9.10),
                TaoSV("SV005", "Lê Hoàng Cường", "21/07/2004", "Nam Định", "CNTT1", 7.40),
                TaoSV("SV002", "Phạm Minh Đức", "30/01/2005", "Thái Bình", "CNTT3", 6.85),
                TaoSV("SV004", "Vũ Thu Hà", "17/09/2005", "Hưng Yên", "CNTT2", 8.25)
            };
            Console.WriteLine("Đã nạp " + ds.Length + " sinh viên mẫu");
        }
        static void HienThi()
        {
            if (ds.Length == 0)
            {
                Console.WriteLine("Danh sách rỗng");
                return;
            }
            Console.WriteLine("{0,-8}{1,-20}{2,-13}{3,-14}{4,-8}{5,6}", "Mã SV", "Tên", "Ngày sinh", "Quê quán", "Lớp", "ĐiểmTB");
            for (int i = 0; i < ds.Length; i++)
                Console.WriteLine("{0,-8}{1,-20}{2,-13}{3,-14}{4,-8}{5,6}", ds[i].MaSV, ds[i].Ten, ds[i].NgaySinh, ds[i].QueQuan, ds[i].Lop, ds[i].DiemTB.ToString("0.00", CultureInfo.InvariantCulture));
        }
        static void HoanDoi(ref SinhVien a, ref SinhVien b)
        {
            SinhVien tam = a;
            a = b;
            b = tam;
        }
        static void SapXepTheoTen()
        {
            for (int i = 0; i < ds.Length - 1; i++)
            {
                int vt = i;
                for (int j = i + 1; j < ds.Length; j++)
                    if (ds[j].Ten.CompareTo(ds[vt].Ten) < 0)
                        vt = j;
                if (vt != i)
                    HoanDoi(ref ds[i], ref ds[vt]);
            }
        }
        static void SapXepTheoMaSV()
        {
            for (int i = 0; i < ds.Length - 1; i++)
                for (int j = 0; j < ds.Length - 1 - i; j++)
                    if (string.CompareOrdinal(ds[j].MaSV, ds[j + 1].MaSV) > 0)
                        HoanDoi(ref ds[j], ref ds[j + 1]);
        }
        static void SapXepGiamTheoDiemTB()
        {
            for (int i = 1; i < ds.Length; i++)
            {
                int j = i;
                while (j > 0 && ds[j].DiemTB > ds[j - 1].DiemTB)
                {
                    HoanDoi(ref ds[j], ref ds[j - 1]);
                    j--;
                }
            }
        }
        public static void Run()
        {
            ds = new SinhVien[0];
            string chon;
            do
            {
                Console.WriteLine("\nQUẢN LÝ SINH VIÊN");
                Console.WriteLine("1. Nhập danh sách sinh viên");
                Console.WriteLine("2. Nạp danh sách mẫu");
                Console.WriteLine("3. Hiển thị danh sách");
                Console.WriteLine("4. Sắp xếp theo Tên (alphabet)");
                Console.WriteLine("5. Sắp xếp theo MaSV (tăng dần)");
                Console.WriteLine("6. Sắp xếp theo ĐiểmTB (giảm dần)");
                Console.WriteLine("0. Quay lại menu");
                Console.Write("Chọn: ");
                chon = Console.ReadLine();
                if (chon == "1")
                    NhapDS();
                else if (chon == "2")
                    NapMau();
                else if (chon == "3")
                    HienThi();
                else if (chon == "4" || chon == "5" || chon == "6")
                {
                    if (ds.Length == 0)
                    {
                        Console.WriteLine("Danh sách rỗng, hãy nhập hoặc nạp danh sách trước");
                        continue;
                    }
                    if (chon == "4")
                        SapXepTheoTen();
                    else if (chon == "5")
                        SapXepTheoMaSV();
                    else
                        SapXepGiamTheoDiemTB();
                    HienThi();
                }
            } while (chon != "0");
        }
    }
}
