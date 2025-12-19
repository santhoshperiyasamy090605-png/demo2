using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array_demo2
{
    class Program
    {
        static void Main(string[] args)
        {
            //demo();
            S4Q04();
        }
        public static void demo()
        {
            string[] a = new string[6];
            a[0] = "Santhosh";
            a[1] = "Shiva";
            a[2] = "Vikram";
            a[3] = "Naveen";
            a[4] = "Udhya";
            a[5] = "Meeran";

            Console.WriteLine(a[5]);
            Console.WriteLine(a.Length);

        }
        public static void S4Q01()
        {
            Console.WriteLine("Enter the number");
            int N = int.Parse(Console.ReadLine());

            int[] a = new int[N];

            Console.WriteLine("Enter the number2");
            int K = int.Parse(Console.ReadLine());

            for (int i = 0; i < a.Length; i++)
            {
                a[i] = K;
            }
            Console.WriteLine("Print all the elements");
            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine(a[i]);
            }
        }
        public static void S4Q02()
        {
            Console.WriteLine("enter the number");
            int N = int.Parse(Console.ReadLine());

            int[] a = new int[N];

            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine("Enter the value");
                a[i] = int.Parse(Console.ReadLine());
            }
            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine(a[i]);
            }
        }
        public static void S4Q03()
        {
            Console.WriteLine("Enter the number");
            int N = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the number2");
            int x = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the number3");
            int y = int.Parse(Console.ReadLine());

            int[] a = new int[N];
            Random r = new Random();
            for (int i = 0; i < a.Length; i++)
            {
                a[i] = r.Next(x, y);
                Console.WriteLine("Array" + a[i]);
            }
        }
        public static void S4Q04()
        {
            int x = 1;
            int y = 10;
            int i = 10;
            int j = 100;

            Random r = new Random();
            int N = r.Next(x, y);
            Console.WriteLine("enter the no");
            int[] a = new int[N];

            for (int K = 0; K < a.Length; K++)
            {
                a[K] = r.Next(i, j);
            }
            for (int K = 0; K < N; K++)
            {
                Console.WriteLine(a[K]);
            }
        }
        public static void S4Q05()
        {
            //Console.WriteLine("enter the no");
            //int N = int.Parse(Console.ReadLine());

            int[] a = new int[5] { 5, 88, 9, 4, 14 };

            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine(a[i]);
            }
        }
        public static void S4Q06()
        {
            int[] a = new int[6]{2,7,9,11,17,18};

            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine(a[i]);
            }

            Console.WriteLine("Print the reverse numbers");

            for (int i = a.Length - 1; i >= 0; i--)
            {
                Console.WriteLine(a[i]);
            }
        
        }
    }
}
