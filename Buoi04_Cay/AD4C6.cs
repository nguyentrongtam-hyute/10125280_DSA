using System;
namespace Buoi04_Cay
{
    class AD4C6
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
        static int InChan(Node T)
        {
            if (T == null)
                return 0;
            int d = InChan(T.left);
            if (T.info % 2 == 0)
            {
                Console.Write(T.info + " ");
                d++;
            }
            return d + InChan(T.right);
        }
        public static void Run()
        {
            Node T = TaoCay();
            Console.Write("Các nút có giá trị chẵn (LNR): ");
            int d = InChan(T);
            Console.WriteLine();
            if (d == 0)
                Console.WriteLine("Không có nút nào có giá trị chẵn");
        }
    }
}
