using System;
namespace Buoi04_Cay
{
    class TH4C6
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
            Console.WriteLine("Nhập các giá trị (cách nhau bởi dấu cách):");
            Console.Write("Dãy: ");
            string s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s))
                s = "8 3 10 1 6 14 4 7 13";
            Node T = null;
            foreach (string p in s.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                T = Them(T, int.Parse(p));
            return T;
        }
        static Node TaoNgauNhien()
        {
            Console.Write("Nhập số nút n: ");
            int n = int.Parse(Console.ReadLine());
            Random rd = new Random();
            Node T = null;
            Console.Write("Các giá trị sinh ra: ");
            for (int i = 0; i < n; i++)
            {
                int x = rd.Next(1, 100);
                Console.Write(x + " ");
                T = Them(T, x);
            }
            Console.WriteLine();
            return T;
        }
        static void Preorder(Node T)
        {
            if (T != null)
            {
                Console.Write(T.info + " ");
                Preorder(T.left);
                Preorder(T.right);
            }
        }
        static void Inorder(Node T)
        {
            if (T != null)
            {
                Inorder(T.left);
                Console.Write(T.info + " ");
                Inorder(T.right);
            }
        }
        static void Postorder(Node T)
        {
            if (T != null)
            {
                Postorder(T.left);
                Postorder(T.right);
                Console.Write(T.info + " ");
            }
        }
        public static void Run()
        {
            Console.WriteLine("1. Tạo cây thủ công");
            Console.WriteLine("2. Tạo cây ngẫu nhiên");
            Console.Write("Chọn: ");
            string chon = Console.ReadLine();
            Node T;
            if (chon == "1")
                T = TaoCay();
            else if (chon == "2")
                T = TaoNgauNhien();
            else
            {
                Console.WriteLine("Lựa chọn không hợp lệ");
                return;
            }
            Console.Write("NLR (Pre-order):  ");
            Preorder(T);
            Console.WriteLine();
            Console.Write("LNR (In-order):   ");
            Inorder(T);
            Console.WriteLine();
            Console.Write("LRN (Post-order): ");
            Postorder(T);
            Console.WriteLine();
        }
    }
}
