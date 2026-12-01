using System;
namespace Buoi04_Cay
{
    class TH8C6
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
        static void Inorder(Node T)
        {
            if (T == null)
                return;
            Inorder(T.left);
            Console.Write(T.info + " ");
            Inorder(T.right);
        }
        public static void PrintLeftSubtree(Node T)
        {
            if (T == null || T.left == null)
            {
                Console.WriteLine("Gốc rỗng hoặc cây con trái rỗng, không có gì để in");
                return;
            }
            Inorder(T.left);
            Console.WriteLine();
        }
        public static void Run()
        {
            Node T = TaoCay();
            Console.WriteLine("Các giá trị trên cây con trái của gốc (LNR):");
            PrintLeftSubtree(T);
        }
    }
}
