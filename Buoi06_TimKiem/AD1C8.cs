using System;
using System.Collections.Generic;
namespace Buoi06_TimKiem
{
    class AD1C8
    {
        struct LienLac
        {
            public string Ten;
            public string SDT;
        }
        static List<LienLac> ds = new List<LienLac>();
        static bool daSapXep = false;
        static LienLac Tao(string ten, string sdt)
        {
            LienLac v = new LienLac();
            v.Ten = ten;
            v.SDT = sdt;
            return v;
        }
        static void NhapDS()
        {
            Console.Write("Nhập số người dùng: ");
            int n = int.Parse(Console.ReadLine());
            ds = new List<LienLac>();
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Người dùng thứ " + (i + 1));
                Console.Write("  Tên: ");
                string ten = Console.ReadLine();
                Console.Write("  Số điện thoại: ");
                string sdt = Console.ReadLine();
                ds.Add(Tao(ten, sdt));
            }
            daSapXep = false;
        }
        static void NapMau()
        {
            ds = new List<LienLac>();
            ds.Add(Tao("Nguyễn Trọng Tâm", "0912345678"));
            ds.Add(Tao("Nguyễn Ngọc Sơn", "0987654321"));
            ds.Add(Tao("Lê Xuân Hoan", "0901234567"));
            ds.Add(Tao("Dương Tấn Lực", "0933445566"));
            daSapXep = false;
            Console.WriteLine("Đã nạp " + ds.Count + " người dùng mẫu");
        }
        static void HienThi()
        {
            if (ds.Count == 0)
            {
                Console.WriteLine("Danh bạ rỗng");
                return;
            }
            Console.WriteLine("{0,-5}{1,-20}{2,-14}", "STT", "Tên", "Số điện thoại");
            for (int i = 0; i < ds.Count; i++)
                Console.WriteLine("{0,-5}{1,-20}{2,-14}", i + 1, ds[i].Ten, ds[i].SDT);
        }
        static void InKetQua(int i)
        {
            Console.WriteLine("Tìm thấy tại vị trí " + (i + 1) + ": " + ds[i].Ten + " - " + ds[i].SDT);
        }
        static void TimTuanTuSDT(string sdt)
        {
            bool thay = false;
            for (int i = 0; i < ds.Count; i++)
                if (ds[i].SDT == sdt)
                {
                    InKetQua(i);
                    thay = true;
                }
            if (!thay)
                Console.WriteLine("Không tìm thấy số điện thoại " + sdt);
        }
        static void TimTuanTuTen(string ten)
        {
            bool thay = false;
            for (int i = 0; i < ds.Count; i++)
                if (ds[i].Ten == ten)
                {
                    InKetQua(i);
                    thay = true;
                }
            if (!thay)
                Console.WriteLine("Không tìm thấy tên " + ten);
        }
        static void SapXepTheoTen()
        {
            for (int i = 1; i < ds.Count; i++)
            {
                LienLac x = ds[i];
                int j = i - 1;
                while (j >= 0 && ds[j].Ten.CompareTo(x.Ten) > 0)
                {
                    ds[j + 1] = ds[j];
                    j--;
                }
                ds[j + 1] = x;
            }
            daSapXep = true;
        }
        static int TimNhiPhanTheoTen(string ten)
        {
            int left = 0, right = ds.Count - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int c = ds[mid].Ten.CompareTo(ten);
                if (c == 0)
                    return mid;
                if (c < 0)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return -1;
        }
        static void Them()
        {
            Console.Write("Tên: ");
            string ten = Console.ReadLine();
            Console.Write("Số điện thoại: ");
            string sdt = Console.ReadLine();
            ds.Add(Tao(ten, sdt));
            daSapXep = false;
            Console.WriteLine("Đã thêm " + ten);
        }
        static void Xoa(string sdt)
        {
            for (int i = 0; i < ds.Count; i++)
                if (ds[i].SDT == sdt)
                {
                    Console.WriteLine("Đã xóa " + ds[i].Ten);
                    ds.RemoveAt(i);
                    return;
                }
            Console.WriteLine("Không tìm thấy số điện thoại " + sdt);
        }
        public static void Run()
        {
            ds = new List<LienLac>();
            daSapXep = false;
            string chon;
            do
            {
                Console.WriteLine("\nQUẢN LÝ DANH BẠ");
                Console.WriteLine("1. Nhập danh sách người dùng");
                Console.WriteLine("2. Nạp danh sách mẫu");
                Console.WriteLine("3. Hiển thị danh sách");
                Console.WriteLine("4. Tìm tuần tự theo số điện thoại");
                Console.WriteLine("5. Tìm tuần tự theo tên");
                Console.WriteLine("6. Sắp xếp danh sách theo tên");
                Console.WriteLine("7. Tìm nhị phân theo tên");
                Console.WriteLine("8. Thêm người dùng");
                Console.WriteLine("9. Xóa người dùng (theo số điện thoại)");
                Console.WriteLine("0. Quay lại menu");
                Console.Write("Chọn: ");
                chon = Console.ReadLine();
                if (chon == "1")
                    NhapDS();
                else if (chon == "2")
                    NapMau();
                else if (chon == "3")
                    HienThi();
                else if (chon == "4")
                {
                    Console.Write("Nhập số điện thoại cần tìm: ");
                    TimTuanTuSDT(Console.ReadLine());
                }
                else if (chon == "5")
                {
                    Console.Write("Nhập tên cần tìm: ");
                    TimTuanTuTen(Console.ReadLine());
                }
                else if (chon == "6")
                {
                    SapXepTheoTen();
                    HienThi();
                }
                else if (chon == "7")
                {
                    if (!daSapXep)
                    {
                        Console.WriteLine("Danh bạ chưa sắp xếp theo tên, hãy chọn 6 trước");
                        continue;
                    }
                    Console.Write("Nhập tên cần tìm: ");
                    string ten = Console.ReadLine();
                    int vt = TimNhiPhanTheoTen(ten);
                    if (vt == -1)
                        Console.WriteLine("Không tìm thấy tên " + ten);
                    else
                        InKetQua(vt);
                }
                else if (chon == "8")
                    Them();
                else if (chon == "9")
                {
                    Console.Write("Nhập số điện thoại cần xóa: ");
                    Xoa(Console.ReadLine());
                }
            } while (chon != "0");
        }
    }
}
