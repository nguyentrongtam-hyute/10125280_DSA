using System;
using System.Text;
namespace Buoi06_TimKiem
{
    class Program
    {
        static void HienMenu()
        {
            Console.WriteLine("--- Bài tập áp dụng ---");
            Console.WriteLine("1. Bài 1 Chương 8 (áp dụng)");
            Console.WriteLine("2. Bài 2 Chương 8 (áp dụng)");
            Console.WriteLine("--- Bài tập tự thực hành ---");
            Console.WriteLine("3. Bài 5 Chương 8 (tự thực hành)");
            Console.WriteLine("4. Bài 6 Chương 8 (tự thực hành)");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn: ");
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            string chon;
            do
            {
                HienMenu();
                chon = Console.ReadLine();
                Console.WriteLine();
                try
                {
                    switch (chon)
                    {
                        case "1": AD1C8.Run(); break;
                        case "2": AD2C8.Run(); break;
                        case "3": TH5C8.Run(); break;
                        case "4": TH6C8.Run(); break;
                        case "0": break;
                        default:
                            Console.WriteLine("Lựa chọn không hợp lệ");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Dữ liệu nhập không đúng định dạng");
                }
                if (chon != "0" && chon != null)
                {
                    Console.Write("\nNhấn phím bất kì để tiếp tục...");
                    Console.ReadLine();
                }
            } while (chon != "0" && chon != null);
        }
    }
}
