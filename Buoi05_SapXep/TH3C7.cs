using System;
namespace Buoi05_SapXep
{
    class TH3C7
    {
        static void In(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
                Console.Write(arr[i] + " ");
            Console.WriteLine();
        }
        static void BubbleSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
                for (int j = 0; j < arr.Length - 1 - i; j++)
                    if (arr[j] > arr[j + 1])
                    {
                        int tam = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = tam;
                    }
        }
        static void InsertionSort(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int x = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > x)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = x;
            }
        }
        static void SelectionSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int vt = i;
                for (int j = i + 1; j < arr.Length; j++)
                    if (arr[j] < arr[vt])
                        vt = j;
                int tam = arr[i];
                arr[i] = arr[vt];
                arr[vt] = tam;
            }
        }
        public static void Run()
        {
            Console.WriteLine("Nhập các số nguyên cách nhau bởi dấu cách:");
            Console.Write("Mảng: ");
            string s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s))
                s = "64 25 12 22 11 90 5";
            string[] p = s.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int[] arr = new int[p.Length];
            for (int i = 0; i < p.Length; i++)
                arr[i] = int.Parse(p[i]);
            Console.WriteLine("1. Bubble Sort");
            Console.WriteLine("2. Insertion Sort");
            Console.WriteLine("3. Selection Sort");
            Console.Write("Chọn thuật toán: ");
            string chon = Console.ReadLine();
            if (chon == "1")
                BubbleSort(arr);
            else if (chon == "2")
                InsertionSort(arr);
            else if (chon == "3")
                SelectionSort(arr);
            else
            {
                Console.WriteLine("Lựa chọn không hợp lệ");
                return;
            }
            Console.Write("Mảng sau khi sắp xếp tăng dần: ");
            In(arr);
        }
    }
}
