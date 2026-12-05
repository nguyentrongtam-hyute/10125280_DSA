using System;
namespace Buoi06_TimKiem
{
    class AD2C8
    {
        class Node
        {
            public string MaSV;
            public string TenSV;
            public double DiemTB;
            public Node left;
            public Node right;
        }
        static Node goc = null;
        static Node Them(Node T, string ma, string ten, double diem, ref bool ok)
        {
            if (T == null)
            {
                Node moi = new Node();
                moi.MaSV = ma;
                moi.TenSV = ten;
                moi.DiemTB = diem;
                ok = true;
                return moi;
            }
            int c = string.CompareOrdinal(ma, T.MaSV);
            if (c < 0)
                T.left = Them(T.left, ma, ten, diem, ref ok);
            else if (c > 0)
                T.right = Them(T.right, ma, ten, diem, ref ok);
            return T;
        }
        static Node TimKiem(Node T, string ma)
        {
            if (T == null)
                return null;
            int c = string.CompareOrdinal(ma, T.MaSV);
            if (c == 0)
                return T;
            if (c < 0)
                return TimKiem(T.left, ma);
            return TimKiem(T.right, ma);
        }
        static Node Xoa(Node T, string ma, ref bool daXoa)
        {
            if (T == null)
                return null;
            int c = string.CompareOrdinal(ma, T.MaSV);
            if (c < 0)
                T.left = Xoa(T.left, ma, ref daXoa);
            else if (c > 0)
                T.right = Xoa(T.right, ma, ref daXoa);
            else
            {
                daXoa = true;
                if (T.left == null)
                    return T.right;
                if (T.right == null)
                    return T.left;
                Node min = T.right;
                while (min.left != null)
                    min = min.left;
                T.MaSV = min.MaSV;
                T.TenSV = min.TenSV;
                T.DiemTB = min.DiemTB;
                bool tam = false;
                T.right = Xoa(T.right, min.MaSV, ref tam);
            }
            return T;
        }
        static void HienThi(Node T)
        {
            if (T == null)
                return;
            HienThi(T.left);
            Console.WriteLine("{0,-8}{1,-22}{2,8}", T.MaSV, T.TenSV, T.DiemTB.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
            HienThi(T.right);
        }
        static bool LaBST(Node T, string min, string max)
        {
            if (T == null)
                return true;
            if (min != null && string.CompareOrdinal(T.MaSV, min) <= 0)
                return false;
            if (max != null && string.CompareOrdinal(T.MaSV, max) >= 0)
                return false;
            return LaBST(T.left, min, T.MaSV) && LaBST(T.right, T.MaSV, max);
        }
        static void KiemTra()
        {
            Console.WriteLine("Cây vẫn giữ tính chất BST: " + (LaBST(goc, null, null) ? "Đúng" : "Sai"));
        }
        static void NapMau()
        {
            goc = null;
            bool ok = false;
            goc = Them(goc, "SV003", "Nguyễn Trọng Tâm", 8.25, ref ok);
            goc = Them(goc, "SV001", "Nguyễn Ngọc Sơn", 9.10, ref ok);
            goc = Them(goc, "SV004", "Lê Xuân Hoan", 7.40, ref ok);
            goc = Them(goc, "SV002", "Dương Tấn Lực", 6.85, ref ok);
            Console.WriteLine("Đã nạp 4 sinh viên mẫu");
            KiemTra();
        }
        public static void Run()
        {
            goc = null;
            string chon;
            do
            {
                Console.WriteLine("\nQUẢN LÝ SINH VIÊN");
                Console.WriteLine("1. Thêm sinh viên");
                Console.WriteLine("2. Tìm kiếm sinh viên theo mã");
                Console.WriteLine("3. Xóa sinh viên theo mã");
                Console.WriteLine("4. Hiển thị danh sách (mã tăng dần)");
                Console.WriteLine("5. Nạp danh sách mẫu");
                Console.WriteLine("0. Quay lại menu");
                Console.Write("Chọn: ");
                chon = Console.ReadLine();
                if (chon == "1")
                {
                    Console.Write("Mã sinh viên: ");
                    string ma = Console.ReadLine();
                    Console.Write("Tên sinh viên: ");
                    string ten = Console.ReadLine();
                    Console.Write("Điểm trung bình: ");
                    double diem = double.Parse(Console.ReadLine().Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                    bool ok = false;
                    goc = Them(goc, ma, ten, diem, ref ok);
                    if (ok)
                        Console.WriteLine("Đã thêm sinh viên");
                    else
                        Console.WriteLine("Mã sinh viên đã tồn tại");
                    KiemTra();
                }
                else if (chon == "2")
                {
                    Console.Write("Nhập mã sinh viên cần tìm: ");
                    string ma = Console.ReadLine();
                    Node p = TimKiem(goc, ma);
                    if (p == null)
                        Console.WriteLine("Không tìm thấy mã " + ma);
                    else
                        Console.WriteLine("Tìm thấy: " + p.MaSV + " - " + p.TenSV + " - " + p.DiemTB.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
                }
                else if (chon == "3")
                {
                    Console.Write("Nhập mã sinh viên cần xóa: ");
                    string ma = Console.ReadLine();
                    bool daXoa = false;
                    goc = Xoa(goc, ma, ref daXoa);
                    if (daXoa)
                        Console.WriteLine("Đã xóa sinh viên " + ma);
                    else
                        Console.WriteLine("Không tìm thấy mã " + ma);
                    KiemTra();
                }
                else if (chon == "4")
                {
                    if (goc == null)
                        Console.WriteLine("Danh sách rỗng");
                    else
                    {
                        Console.WriteLine("{0,-8}{1,-22}{2,8}", "Mã SV", "Tên sinh viên", "ĐiểmTB");
                        HienThi(goc);
                    }
                }
                else if (chon == "5")
                    NapMau();
            } while (chon != "0");
        }
    }
}
