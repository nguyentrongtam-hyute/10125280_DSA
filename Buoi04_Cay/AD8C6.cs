using System;
namespace Buoi04_Cay
{
    class AD8C6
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
        static void NLR(Node T)
        {
            if (T == null)
                return;
            Console.Write(T.info + " ");
            NLR(T.left);
            NLR(T.right);
        }
        static void LNR(Node T)
        {
            if (T == null)
                return;
            LNR(T.left);
            Console.Write(T.info + " ");
            LNR(T.right);
        }
        static void LRN(Node T)
        {
            if (T == null)
                return;
            LRN(T.left);
            LRN(T.right);
            Console.Write(T.info + " ");
        }
        public static void Run()
        {
            Node T = TaoCay();
            Console.Write("NLR (Pre-order):  ");
            NLR(T);
            Console.WriteLine();
            Console.Write("LNR (In-order):   ");
            LNR(T);
            Console.WriteLine();
            Console.Write("LRN (Post-order): ");
            LRN(T);
            Console.WriteLine();
        }
    }
}
