using System;
using System.Text;
namespace Buoi04_Cay
{
    class Program
    {
        static void HienMenu()
        {
            Console.WriteLine("Bài tập áp dụng");
            Console.WriteLine("1. Bài 1 Chương 6 (áp dụng)");
            Console.WriteLine("2. Bài 2 Chương 6 (áp dụng)");
            Console.WriteLine("3. Bài 3 Chương 6 (áp dụng)");
            Console.WriteLine("4. Bài 4 Chương 6 (áp dụng)");
            Console.WriteLine("5. Bài 5 Chương 6 (áp dụng)");
            Console.WriteLine("6. Bài 6 Chương 6 (áp dụng)");
            Console.WriteLine("7. Bài 7 Chương 6 (áp dụng)");
            Console.WriteLine("8. Bài 8 Chương 6 (áp dụng)");
            Console.WriteLine("Bài tập tự thực hành");
            Console.WriteLine("9. Bài 3 Chương 6 (tự thực hành)");
            Console.WriteLine("10. Bài 4 Chương 6 (tự thực hành)");
            Console.WriteLine("11. Bài 5 Chương 6 (tự thực hành)");
            Console.WriteLine("12. Bài 6 Chương 6 (tự thực hành)");
            Console.WriteLine("13. Bài 7 Chương 6 (tự thực hành)");
            Console.WriteLine("14. Bài 8 Chương 6 (tự thực hành)");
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
                        case "1": AD1C6.Run(); break;
                        case "2": AD2C6.Run(); break;
                        case "3": AD3C6.Run(); break;
                        case "4": AD4C6.Run(); break;
                        case "5": AD5C6.Run(); break;
                        case "6": AD6C6.Run(); break;
                        case "7": AD7C6.Run(); break;
                        case "8": AD8C6.Run(); break;
                        case "9": TH3C6.Run(); break;
                        case "10": TH4C6.Run(); break;
                        case "11": TH5C6.Run(); break;
                        case "12": TH6C6.Run(); break;
                        case "13": TH7C6.Run(); break;
                        case "14": TH8C6.Run(); break;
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
