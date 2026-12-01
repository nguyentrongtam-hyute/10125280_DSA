using System;
namespace Buoi04_Cay
{
    class TH3C6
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
        static int Count(Node T)
        {
            if (T == null)
                return 0;
            else
                return Count(T.left) + Count(T.right) + 1;
        }
        public static void Run()
        {
            Node T = TaoCay();
            Console.WriteLine("Tổng số nút của cây: " + Count(T));
        }
    }
}
