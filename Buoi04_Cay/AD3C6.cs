using System;
namespace Buoi04_Cay
{
    class AD3C6
    {
        class Node
        {
            public int info;
            public Node left;
            public Node right;
        }
        static Node Them(Node T, int x)
        {
            if (T == null)
            {
                Node moi = new Node();
                moi.info = x;
                return moi;
            }
            if (x < T.info)
                T.left = Them(T.left, x);
            else
                T.right = Them(T.right, x);
            return T;
        }
        static Node TaoCay()
        {
            Console.WriteLine("Nhập các giá trị (cách nhau bởi dấu cách): ");
            Console.Write("Dãy: ");
            string s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s))
                s = "8 3 10 1 6 14 4 7 13";
            Node T = null;
            foreach (string p in s.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                T = Them(T, int.Parse(p));
            return T;
        }
        static void VeCay(Node T, int mucDo)
        {
            if (T == null)
                return;
            VeCay(T.right, mucDo + 1);
            Console.WriteLine(new string(' ', mucDo * 4) + T.info);
            VeCay(T.left, mucDo + 1);
        }
        static void HienThi(Node T)
        {
            if (T == null)
                return;
            HienThi(T.left);
            Console.Write(T.info + " ");
            HienThi(T.right);
        }
        public static void Run()
        {
            Node T = TaoCay();
            Console.WriteLine("Hình dạng cây (xoay ngang, gốc ở bên trái, nhánh phải ở trên):");
            VeCay(T, 0);
            Console.Write("Giá trị các nút (LNR): ");
            HienThi(T);
            Console.WriteLine();
        }
    }
}
