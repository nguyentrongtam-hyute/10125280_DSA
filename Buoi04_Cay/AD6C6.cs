using System;
namespace Buoi04_Cay
{
    class AD6C6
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
        static Node TimNut(Node T, int x)
        {
            if (T == null || T.info == x)
                return T;
            Node kq = TimNut(T.left, x);
            if (kq != null)
                return kq;
            return TimNut(T.right, x);
        }
        static int DemCon(Node p)
        {
            int d = 0;
            if (p.left != null)
                d++;
            if (p.right != null)
                d++;
            return d;
        }
        public static void Run()
        {
            Node T = TaoCay();
            Console.Write("Nhập giá trị của nút cần đếm số con: ");
            int x = int.Parse(Console.ReadLine());
            Node p = TimNut(T, x);
            if (p == null)
            {
                Console.WriteLine("Không tìm thấy nút " + x);
                return;
            }
            Console.WriteLine("Nút " + x + " có " + DemCon(p) + " con");
            if (p.left != null)
                Console.WriteLine("Con trái: " + p.left.info);
            if (p.right != null)
                Console.WriteLine("Con phải: " + p.right.info);
        }
    }
}
