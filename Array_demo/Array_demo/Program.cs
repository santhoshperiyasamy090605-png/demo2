using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array_demo
{
    class Program
    {
        static void Main(string[] args)
        {
            arrayQ4();
        }
        public static void array1()
        {
            int[] a = new int[4];
            a[0] = 2;
            a[1] = 3;
            a[2] = 4;
            a[3] = 5;
            //Console.WriteLine(a[1]);
            //Console.WriteLine(a.Length);

            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine(a[i]);
            }
        }
        public static void array2()
        {
            int[] b = new int[] { 89, 96, 04, 05, 14 };

            for (int i = 0; i < b.Length; i++)
            {
                Console.WriteLine(b[i]);
            }
            for (int i = b.Length - 1; i >= 0; i--)
            {
                Console.WriteLine(b[i]);
            }
        }
        public static void array3()
        {
            string[] a = new string[3];
            a[0] = ("SANTHOSH KUMAR");
            a[1] = ("SHIVA");
            a[2] = ("VIKRAM");

            //Console.WriteLine(a[0]);
            //onsole.WriteLine(a.Length);

            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine(a[i]);
            }
        }
        public static void arrayQ1()
        {
            int n = 5;
            int[] a = new int[n];
            int K = 3;

            for (int i = 0; i < a.Length; i++)
            {
                a[i] = K;
            }


            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine(a[i]);
            }
        }
        public static void arrayQ2()
        {
            int n = 5;
            int[] a = new int[n];
            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine("enter the value");
                a[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("print");
            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine(a[i]);
            }
        }

        public static void arrayQ3()
        {
            Console.WriteLine("Enter the value");
            int n = int.Parse(Console.ReadLine());
            int[] a = new int[n];
            Console.WriteLine("Enter the no.1");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the no.2");
            int j = int.Parse(Console.ReadLine());
            Random R = new Random();
            for (int i = 0; i < a.Length; i++)
            {
                a[i] = R.Next(x, j);
                Console.WriteLine(a[i]);
            }
        }
        public static void arrayQ4()
        {
            Random R = new Random();
            Console.WriteLine("enter the value1");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine("enter the value2");
            int y = int.Parse(Console.ReadLine());
            Console.WriteLine("enter the value3");
            int s = int.Parse(Console.ReadLine());
            Console.WriteLine("enter the value4");
            int j = int.Parse(Console.ReadLine());
            int N = R.Next(x, y);
            int[] a = new int[N];
            for (int i = 0; i < a.Length; i++)
            {
                a[i] = R.Next(s, j);
            }

            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine(a[i]);

            }
        }
        public static void arrayQ5()
        {
            int[] a = new int[4];
            a[0] = 1;
            a[1] = 2;
            a[2] = 3;
            a[3] = 4;
            Console.WriteLine(a[1]);
            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine(a[i]);
            }
        }
        public static void arrayQ6()
        {
            int[] A = new int[] { 89, 96, 04, 05, 14 };

            for (int i = A.Length - 1; i >= 0; i--)
            {
                Console.WriteLine(A[i]);
            }
        }
        public static void arrayQ7()
        {
            int[] a = new int[] { 2, 4, 6, 8, 9, 10 };
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] % 2 == 0)
                {
                    Console.WriteLine(a[i] + "even");
                }
                else
                {
                    Console.WriteLine(a[i] + "ODD");
                }
            }
        }
        public static void arrayQ8()
        {
            int[] a = new int[] { 2, 3, 4, 5, 6 };
            int k = 3;

            for (int i = 0; i < a.Length; i++)
            {
                a[i] = a[i];
            }
            for (int i = 0; i < k; i++)
            {
                Console.WriteLine(a[i]);
            }

        }
        public static void arrayQ9()
        {
            int[] a = new int[] { 2, 4, 9, 10, 12, 16, 9, 15 };
            Console.WriteLine("Enter the no.");
            int k = int.Parse(Console.ReadLine());

            for (int i = 0; i < a.Length; i++)
            {
                a[i] = a[i];
            }
            for (int i = k; i < a.Length; i++)
            {
                Console.WriteLine(a[i]);
            }
        }

        public static void arrayQ10()
        {
            int[] a = new int[] { 2, 4, 8, 10, 12, 16, 9, 5 };
            Console.WriteLine("Enter the no.");
            int k = int.Parse(Console.ReadLine());

            for (int i = 0; i < a.Length; i += 2)
            {
                a[i] = a[i];
            }
            for (int i = k; i < a.Length; i += 2)
            {
                Console.WriteLine(a[i]);
            }
        }
        public static void arrayQ11()
        {
            int[] a = new int[]{10,12,14,16};

            for (int i = 0; i < a.Length-1; i++)
            {
                Console.WriteLine(i+":"+a[i] +",");
            }             
        }
        public static void arrayQ13()
        {
            int[] a = new int[] { 20, 10, 8, 4, 2 };

            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine(a[0] - a[i]);
            }
        }
        public static void arrayQ14()
        {
            int[] a = new int[] { 1, 5, 7, 10, 6 };
            int sum = 0;
            for (int i = 0; i < a.Length; i++)
            {
                sum = sum + i;
            }
            Console.WriteLine(sum);
        }
        public static void arrayQ15()
        {
            int[] a = new int[] { 1, 5, 7, 10, 6 };
            int evensum=0;
            int oddsum = 0;
            for (int i = 0; i < a.Length; i++)
            {
                if (i % 2 == 0)
                {
                    evensum = evensum + a[i];
                }
                else
                {
                    oddsum = oddsum + a[i];
                }   
            }
            Console.WriteLine(oddsum);
        }
        public static void arrayQ16()
        {
            int[] a = new int[] { 1, 5, 7, 10, 6 };
            int oddsum = 0;
            int evensum = 0;
            for (int i = 0; i < a.Length; i++)
            {
                if (i % 2 == 0)
                {
                    evensum = evensum + a[i];
                }
                else
                {
                    oddsum = oddsum + a[i];
                }
            }
            if (oddsum == evensum)
            {
                Console.WriteLine("Equal");
            }
            else
            {
                Console.WriteLine("Not equal");
            }
        }
        public static void arrayQ17()
        {
            int[] a = new int[] { 1, 5, 7, 10, 6 };
            int sum = 0;
            for (int i = 0; i < a.Length; i++)
            {
                sum = sum / a.Length;
            }
            Console.WriteLine(a.Length);
        }
        public static void arrayQ18()
        {
            int[] a = new int[] { 7, 0, 9, 0, 8, 5, 6 };
            int count = 0;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] > 0)
                {
                   count++;
                }
            }
            Console.WriteLine(count);

        }
    }
}