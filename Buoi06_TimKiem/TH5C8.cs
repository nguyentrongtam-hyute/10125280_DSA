using System;
namespace Buoi06_TimKiem
{
    class TH5C8
    {
        static int LinearSearch(int[] arr, int x)
        {
            for (int i = 0; i < arr.Length; i++)
                if (arr[i] == x)
                    return i;
            return -1;
        }
        static bool DaSapXep(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
                if (arr[i] > arr[i + 1])
                    return false;
            return true;
        }
        static int BinarySearch(int[] arr, int x)
        {
            int left = 0, right = arr.Length - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (arr[mid] == x)
                    return mid;
                if (arr[mid] > x)
                    right = mid - 1;
                else
                    left = mid + 1;
            }
            return -1;
        }
        static void InKetQua(string ten, int x, int vt)
        {
            if (vt == -1)
                Console.WriteLine(ten + ": không tồn tại " + x + " trong mảng");
            else
                Console.WriteLine(ten + ": tìm thấy " + x + " tại chỉ số " + vt + " (vị trí thứ " + (vt + 1) + ")");
        }
        public static void Run()
        {
            Console.WriteLine("Nhập các số nguyên cách nhau bởi dấu cách");
            Console.Write("Mảng: ");
            string s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s))
                s = "5 11 12 22 25 64 90";
            string[] p = s.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int[] arr = new int[p.Length];
            for (int i = 0; i < p.Length; i++)
                arr[i] = int.Parse(p[i]);
            Console.Write("Nhập giá trị X cần tìm (để trống dùng X = 25): ");
            string t = Console.ReadLine();
            int x = string.IsNullOrWhiteSpace(t) ? 25 : int.Parse(t);
            InKetQua("Tìm tuần tự (Linear Search)", x, LinearSearch(arr, x));
            if (DaSapXep(arr))
                InKetQua("Tìm nhị phân (Binary Search)", x, BinarySearch(arr, x));
            else
                Console.WriteLine("Mảng chưa sắp xếp tăng dần nên không dùng được Binary Search");
        }
    }
}
