using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loopsdemo1
{
    class Program
    {
        static void Main(string[] args)
        {
            S3Q15();
        }
        public static void S3Q01()
        {
            Console.WriteLine("enter a number");
            int N = int.Parse(Console.ReadLine());

            Console.WriteLine("Print all numbers");

            for (int i = 0; i <= N; i++)
            {
                Console.WriteLine(i);
            }
        }
        public static void S3Q02()
        {
            Console.WriteLine("enter a number 1");
            int M = int.Parse(Console.ReadLine());

            Console.WriteLine("enter a number 2");
            int N = int.Parse(Console.ReadLine());

            Console.WriteLine("Print all numbers");

            for (int i = M; i <= N; i++)
            {
                Console.WriteLine(i);
            }
        }
        public static void S3Q03()
        {
            Console.WriteLine("Enter the number");
            int i = int.Parse(Console.ReadLine());

            if (i % 2 == 0)
            {
                Console.WriteLine("Even");
            }
        }
        public static void S3Q04()
        {
            Console.WriteLine("Enter the number");
            int i = int.Parse(Console.ReadLine());

            if (i % 2 != 0)
            {
                Console.WriteLine("Odd");
            }
        }
        public static void S3Q05()
        {
            Console.WriteLine("enter the no.1");
            int M = int.Parse(Console.ReadLine());

            Console.WriteLine("ente the no.2");
            int N = int.Parse(Console.ReadLine());

            Console.WriteLine("Print all even numbers");

            //for (int i = 2; i <= N; i = i + 2)
            //{
            //    Console.WriteLine(i);
            //}

            for (int i = 0; i <=N ; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }
        }
        public static void S3Q06()
        {
            Console.WriteLine("enter the no.1");
            int M = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.2");
            int N = int.Parse(Console.ReadLine());

            Console.WriteLine("Print all odd numbers");

            for (int i = 0; i <= N; i++)
            {
                if (i % 2 != 0)
                {
                    Console.WriteLine(i);
                }
            }
        }
        public static void S3Q07()
        {
            Console.WriteLine("enter the number");
            int N = int.Parse(Console.ReadLine());

            Console.WriteLine("Print all numbers");

            for (int i = 1; i <= 100; i++)
            {
                if (i % N == 0)
                {
                    Console.WriteLine(i);
                }
            }
        }
        public static void S3Q08()
        {
            Console.WriteLine("enter a number");
            int N = int.Parse(Console.ReadLine());

            Console.WriteLine("Display the Multiplication Table");

            for (int i = 1; i <= 20; i++)
            {
                Console.WriteLine(i * N);
                Console.WriteLine(i + "x" + N + "=" + (i * N));
            }
        }
        public static void S3Q09()
        {
            //Console.WriteLine("enter a no.1");
            //int N1 = int.Parse(Console.ReadLine());

            //Console.WriteLine("enter a no.2");
            //int N2 = int.Parse(Console.ReadLine());

            //Console.WriteLine("enter a no.3");
            //int N3 = int.Parse(Console.ReadLine());

            //Console.WriteLine("enter a no.4");
            //int N4 = int.Parse(Console.ReadLine());

            //Console.WriteLine("enter a no.5");
            //int N5 = int.Parse(Console.ReadLine());

            //Console.WriteLine("Print all numbers");
            //Console.WriteLine("Table 1");

            for (int num = 1; num <= 5; num++)
            {
                for (int i = 1; i <= 20; i++)
                {
                    Console.WriteLine(i + "x" + num + "=" + (i * num));
                }
            }
        }
            

        //    Console.WriteLine("Table 2");

        //    for (int i = 1; i <= 20; i++)
        //    {
        //        Console.WriteLine(i + "x" + N2 + "=" + (i * N2));
        //    }

        //    Console.WriteLine("Table 3");

        //    for (int i = 1; i <= 20; i++)
        //    {
        //        Console.WriteLine(i + "x" + N3 + "=" + (i * N3));
        //    }

        //    Console.WriteLine("Table 4");

        //    for (int i = 1; i <= 20; i++)
        //    {
        //        Console.WriteLine(i + "x" + N4 + "=" + (i * N4));
        //    }

        //    Console.WriteLine("Table 5");

        //    for (int i = 1; i <= 20; i++)
        //    {
        //        Console.WriteLine(i + "x" + N5 + "=" + (i * N5));
        //    }
        //}

        public static void S3Q10()
        {
            Console.WriteLine("enter the number");
            int N = int.Parse(Console.ReadLine());

            int sum = 0;

            for (int i = 1; i <= N; i++)
            {
                sum = sum + i;
            }
            Console.WriteLine(sum); 
        }
        public static void S3Q11()
        {
            Console.WriteLine("enter the number");
            int N=int.Parse(Console.ReadLine());

            int sum = 0;

            for (int i = 0; i <= N; i++)
            {

                if (i % 2 == 0)
                {
                    sum = sum + i;
                }
            }
            Console.WriteLine(sum); 
        }
        public static void S3Q12()
        {
            Console.WriteLine("enter the number");
            int N = int.Parse(Console.ReadLine());

            int sum = 0;

            for (int i = 1; i <= N; i++)
            {
                if (i % 2 != 0)
                {
                    sum = sum + i;
                }
            }
            Console.WriteLine(sum);
        }
        public static void S3Q13()
        {
            Console.WriteLine("enter the number1");
            int N = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the number2");
            int K = int.Parse(Console.ReadLine());

            int sum = 0;

            for (int i = 0; i <= N ; i++)
            {
                if (i % K == 0)
                {
                    sum = sum + i;
                }
               
            }
            Console.WriteLine(sum);
        }
        public static void S3Q14()
        {
            Console.WriteLine("enter the number");
            int N = int.Parse(Console.ReadLine());

            if (N % 3 == 0 && N % 5 == 0)
            {
                Console.WriteLine("FizzBuzz");
            }
            else if (N % 3 == 0)
            {
                Console.WriteLine("Fizz");
            }
            else if (N % 5 == 0)
            {
                Console.WriteLine("Buzz");
            }
            else
            {
                for (int i = 0; i <= N; i++)
                {
                    Console.WriteLine(i);
                }
            }
        }
        public static void S3Q15()
        {
            Console.WriteLine("enter the number");
            int N = int.Parse(Console.ReadLine());

            int fact = 1;

            for (int i = 1; i <= N; i++)
            {
                fact = fact * i;
            }
            Console.WriteLine("Factorial number"+":"+fact);        
        }
    }
}
