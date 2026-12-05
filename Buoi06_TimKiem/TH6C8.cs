using System;
using System.Globalization;
namespace Buoi06_TimKiem
{
    class TH6C8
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
        class Node
        {
            public SinhVien sv;
            public Node left;
            public Node right;
        }
        static SinhVien[] ds = new SinhVien[0];
        static Node goc = null;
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
        static string F(double d)
        {
            return d.ToString("0.00", CultureInfo.InvariantCulture);
        }
        static void NhapDS()
        {
            Console.Write("Nhập số sinh viên: ");
            int n = int.Parse(Console.ReadLine());
            ds = new SinhVien[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Sinh viên thứ " + (i + 1));
                Console.Write("  Mã sinh viên: ");
                ds[i].MaSV = Console.ReadLine();
                Console.Write("  Tên: ");
                ds[i].Ten = Console.ReadLine();
                Console.Write("  Ngày sinh (dd/MM/yyyy): ");
                ds[i].NgaySinh = Console.ReadLine();
                Console.Write("  Quê quán: ");
                ds[i].QueQuan = Console.ReadLine();
                Console.Write("  Lớp: ");
                ds[i].Lop = Console.ReadLine();
                Console.Write("  Điểm TB: ");
                ds[i].DiemTB = double.Parse(Console.ReadLine().Replace(',', '.'), CultureInfo.InvariantCulture);
            }
            goc = null;
        }
        static void NapMau()
        {
            ds = new SinhVien[]
            {
                TaoSV("SV003", "Nguyễn Trọng Tâm", "12/05/2005", "Hà Nội", "CNTT1", 8.25),
                TaoSV("SV001", "Nguyễn Ngọc Sơn", "03/11/2005", "Hải Phòng", "CNTT2", 9.10),
                TaoSV("SV004", "Lê Xuân Hoan", "21/07/2004", "Nam Định", "CNTT1", 7.40),
                TaoSV("SV002", "Dương Tấn Lực", "30/01/2005", "Thái Bình", "CNTT3", 6.85)
            };
            goc = null;
            Console.WriteLine("Đã nạp " + ds.Length + " sinh viên mẫu");
        }
        static void InTieuDe()
        {
            Console.WriteLine("{0,-8}{1,-20}{2,-13}{3,-14}{4,-8}{5,6}", "Mã SV", "Tên", "Ngày sinh", "Quê quán", "Lớp", "ĐiểmTB");
        }
        static void InSV(SinhVien v)
        {
            Console.WriteLine("{0,-8}{1,-20}{2,-13}{3,-14}{4,-8}{5,6}", v.MaSV, v.Ten, v.NgaySinh, v.QueQuan, v.Lop, F(v.DiemTB));
        }
        static void InDiemTren7()
        {
            InTieuDe();
            int dem = 0;
            for (int i = 0; i < ds.Length; i++)
                if (ds[i].DiemTB > 7)
                {
                    InSV(ds[i]);
                    dem++;
                }
            Console.WriteLine("Số sinh viên có ĐiểmTB > 7: " + dem);
        }
        static Node Chen(Node T, SinhVien v, ref bool ok)
        {
            if (T == null)
            {
                Node moi = new Node();
                moi.sv = v;
                ok = true;
                return moi;
            }
            int c = string.CompareOrdinal(v.MaSV, T.sv.MaSV);
            if (c < 0)
                T.left = Chen(T.left, v, ref ok);
            else if (c > 0)
                T.right = Chen(T.right, v, ref ok);
            return T;
        }
        static void XayCay()
        {
            goc = null;
            int dem = 0;
            for (int i = 0; i < ds.Length; i++)
            {
                bool ok = false;
                goc = Chen(goc, ds[i], ref ok);
                if (ok)
                    dem++;
                else
                    Console.WriteLine("Bỏ qua mã trùng: " + ds[i].MaSV);
            }
            Console.WriteLine("Đã xây BST gồm " + dem + " nút");
        }
        static Node TimKiem(Node T, string ma, out int buoc)
        {
            buoc = 0;
            while (T != null)
            {
                buoc++;
                int c = string.CompareOrdinal(ma, T.sv.MaSV);
                if (c == 0)
                    return T;
                if (c < 0)
                    T = T.left;
                else
                    T = T.right;
            }
            return null;
        }
        static void DuyetLNR(Node T)
        {
            if (T == null)
                return;
            DuyetLNR(T.left);
            InSV(T.sv);
            DuyetLNR(T.right);
        }
        public static void Run()
        {
            ds = new SinhVien[0];
            goc = null;
            string chon;
            do
            {
                Console.WriteLine("\nQUẢN LÝ SINH VIÊN");
                Console.WriteLine("1. Nhập danh sách sinh viên");
                Console.WriteLine("2. Nạp danh sách mẫu");
                Console.WriteLine("3. In danh sách sinh viên có ĐiểmTB > 7");
                Console.WriteLine("4. Xây dựng BST theo MaSV");
                Console.WriteLine("5. Tìm kiếm sinh viên theo MaSV trong cây");
                Console.WriteLine("6. Hiển thị cây (duyệt LNR, MaSV tăng dần)");
                Console.WriteLine("0. Quay lại menu");
                Console.Write("Chọn: ");
                chon = Console.ReadLine();
                if (chon == "1")
                    NhapDS();
                else if (chon == "2")
                    NapMau();
                else if (chon == "3" || chon == "4")
                {
                    if (ds.Length == 0)
                    {
                        Console.WriteLine("Danh sách rỗng, hãy nhập hoặc nạp danh sách trước");
                        continue;
                    }
                    if (chon == "3")
                        InDiemTren7();
                    else
                        XayCay();
                }
                else if (chon == "5" || chon == "6")
                {
                    if (goc == null)
                    {
                        Console.WriteLine("Chưa có cây, hãy chọn 4 để xây dựng BST");
                        continue;
                    }
                    if (chon == "5")
                    {
                        Console.Write("Nhập MaSV cần tìm: ");
                        string ma = Console.ReadLine();
                        int buoc;
                        Node p = TimKiem(goc, ma, out buoc);
                        if (p == null)
                            Console.WriteLine("Không tìm thấy mã " + ma + " (đã duyệt " + buoc + " nút)");
                        else
                        {
                            InTieuDe();
                            InSV(p.sv);
                            Console.WriteLine("Số nút đã duyệt: " + buoc);
                        }
                    }
                    else
                    {
                        InTieuDe();
                        DuyetLNR(goc);
                    }
                }
            } while (chon != "0");
        }
    }
}
