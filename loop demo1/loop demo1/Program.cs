using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace loop_demo1
{
    class Program
    {
        static void Main(string[] args)
        {
            //    for (int i = 1; i <= 5; i++)
            //    {
            //        Console.WriteLine("enter your name");
            //        string name = (Console.ReadLine());
            //    }
            //    for (int i = 1; i <= 5; i++)
            //    {
            //        Console.WriteLine(i);

            //    }
            //    for (int i = 1; i <= 20; i++)
            //    {
            //        Console.WriteLine(i);
            //    }
            //    for (int i = 10; i <= 20; i++)
            //    {
            //        if (i % 2 == 0)
            //        {
            //            Console.WriteLine(i);
            //        }
            //    }

            //    for (int i = 1; i < 20; i++)
            //    {
            //        if (i % 2 == 1)
            //        {
            //            Console.WriteLine(i);
            //        }
            //    }

            //odd no. add value

            //int a = 0;
            //for (int j = 1; j < 20; j++)
            //{
            //    if (j % 2 == 1)
            //    {
            //        a = a + j;
            //    }
            //}
            //Console.WriteLine(a);

            //int sum = 0;
            //for (int i = 1; i <= 5; i++)
            //{
            //    sum = sum + i;
            //}
            //Console.WriteLine(sum);
            //}

            //numbers of a 3 modulus
            //for (int z = 1; z <= 20; z++)
            //{
            //    if (z % 3 == 0)
            //    {
            //        Console.WriteLine(z);
            //    }

            //}

            //numbers of a  -- modulus
            //for (int i = 20; i >= 2; i--)
            //{
            //    if (i % 2 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}

            //int i = 1;
            //for (; i <= 5; i++)
            //{
            //    Console.WriteLine(i);
            //}

            //for (int i = 1; i <= 5; i++)
            //{
            //    Console.WriteLine("*");
            //}

            //While Loop 

            //int i = 1;
            //while (i <= 5)
            //{
            //    Console.WriteLine(i);
            //    i++;           
            //}

            //while (true)
            //{
            //    Console.WriteLine("Hello World");
            //    break;
            //}

            //int i = 6;
            //while(i<=10)
            //{
            //Console.WriteLine(i);
            //    i++;
            // }

            //int i = 1;
            //while (i <= 10) 
            //{
            //    Console.WriteLine("SK");
            //    i++;
            //}

            //do-while 

            //        string response="";
            //        do
            //        {
            //            string name = Console.ReadLine();
            //            Console.WriteLine("Do u want to give again");
            //            response = Console.ReadLine();
            //        }
            //        while (response != "yes");

            //Console.WriteLine("enter the number");
            //int N = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= N; i++)
            //{
            //    Console.WriteLine(i);
            //}

            //Console.WriteLine("enter the number1");
            //int M = int.Parse(Console.ReadLine());
            //Console.WriteLine("enter the number2");
            //int N = int.Parse(Console.ReadLine());
            //for (int i = M; i <= N;i++ )
            //{
            //    Console.WriteLine(i);
            //}

            //Console.WriteLine("enter the number");
            //int N=int.Parse(Console.ReadLine());
            //for (int i=2;i<=N;i=i+2)
            //{                
            //        Console.WriteLine(i);                
            //}

            //Console.WriteLine("enter the number");
            //int N = int.Parse(Console.ReadLine());
            //for (int i = 2; i <= N;i++)
            //{
            //    if (i%2==0)
            //    {
            //        Console.WriteLine(i);  
            //    }               
            //}

            //Console.WriteLine("enter the number");
            //int n = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= n; i++)
            //{
            //    if (i % 2 == 1)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}



            //loopQ5();
            //loopQ6();
            //loopQ7();
            //loopQ8();
            //loopQ9();
            //loopQ10();
            //loopQ11();
            //loopQ12();
            //loopQ13();
            //loopQ14();
            //loopQ15();
            //loopQ16();
            //loopQ17();
            //loopQ18();
           // loopQ19();
            //loopQ20();

            array2();
        }


        public static void array1()
        {
            int[] a= new int[4];

            a[0] = 10;
            a[2] = 4;
            a[1] = 40;
            a[3] = 19;

           // Console.WriteLine(a[3]);
          //  Console.WriteLine(a.Length);

            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine(a[i]);
            }


        }

        public static void array2()
        {
            int[] b = new int[] { 2, 5, 8, 22, 1, 9 };
            for (int i = 0; i < b.Length; i++)
            {
                Console.WriteLine(b[i]);
            }

        }


        public static void loopQ5()
        {

            Console.WriteLine("enter a no.1");
            int M = int.Parse(Console.ReadLine());

            Console.WriteLine("enter a no.2");
            int N = int.Parse(Console.ReadLine());

            for (int i = M; i <= N; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }
        }

        public static void loopQ6()
        {

            Console.WriteLine("enter a no.1");
            int M = int.Parse(Console.ReadLine());

            Console.WriteLine("enter a no.2");
            int N = int.Parse(Console.ReadLine());

            for (int i = M; i <= N; i++)
            {
                if (i % 2 != 0)
                {
                    Console.WriteLine(i);
                }
            }
        }

        public static void loopQ8()
        {
            Console.WriteLine("enter a number");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 100; i++)
            {
                if (i % n == 0)
                {
                    Console.WriteLine(i);
                }
            }
        }
        public static void loopQ9()
        {
            Console.WriteLine("Enter the number");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 20; i++)
            {
                //  Console.WriteLine(i*n);
                Console.WriteLine(i + "X" + n + "=" + (i * n));
            }

        }

        public static void loopQ10()
        {
            Console.WriteLine("Enter the number");
            int N = int.Parse(Console.ReadLine());


            int sum = 0;
            //int sum = (N*(N+1))/2;      

            for (int i = 1; i <= N; i++)
            {
                sum = sum + i;
            }

            Console.WriteLine(sum);
        }

        public static void loopQ11()
        {
            Console.WriteLine("enter the number");
            int n = int.Parse(Console.ReadLine());

            int sum = 0;
            for (int i = 1; i <= n; i++)
            {
                if (i % 2 == 0)
                {
                    sum = sum + i;
                }

            }
            Console.WriteLine(sum);
        }

        public static void loopQ12()
        {
            Console.WriteLine("enter the number");
            int n = int.Parse(Console.ReadLine());

            int sum = 0;
            for (int i = 1; i <= n; i++)
            {
                if (i % 2 != 0)
                {
                    sum = sum + i;
                }

            }
            Console.WriteLine(sum);
        }
        public static void loopQ13()
        {
            Console.WriteLine("enter the K value");
            int K = int.Parse(Console.ReadLine());
            Console.WriteLine("enter the N value");
            int N = int.Parse(Console.ReadLine());
            int sum = 0;
            for (int i = K; i <= N; i++)
            {
                if (i % K == 0)
                {
                    sum = sum + i;
                }
            }
            Console.WriteLine(sum);
        }
        public static void loopQ14()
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
                for (int i = 1; i <= N; i++)
                {
                    Console.WriteLine(i);
                }
            }
        }
        public static void loopQ15()
        {
            Console.WriteLine("enter the Factorial number");
            int n = int.Parse(Console.ReadLine());

            int fact = 1;
            for (int i = 1; i <= n; i++)
            {
                fact = fact * i;
            }
            Console.WriteLine(fact);
        }
        public static void loopQ16()
        {
            Console.WriteLine("enter the number");
            int n = int.Parse(Console.ReadLine());

            int total = 0;
            for (int i = 1; i <= n; i++)
            {
                int mark = int.Parse(Console.ReadLine());
                total = total + mark;
            }
            Console.WriteLine(total);
            Console.WriteLine(total / n);
        }
        public static void loopQ17()
        {
            Console.WriteLine("enter the number");
            int n = int.Parse(Console.ReadLine());

            int sum = 0;
            for (int i = 1; i <= n; i++)
            {
                int score = int.Parse(Console.ReadLine());
                sum = sum + score;
                Console.WriteLine(sum);
            }

        }

        public static void loopQ18()
        {
            while (true)
            {
                Console.WriteLine("1.add");
                Console.WriteLine("2.sub");
                Console.WriteLine("3.mutiple");
                Console.WriteLine("4.division");
                Console.WriteLine("5.Modulus division");

                int choice = int.Parse(Console.ReadLine());

                Console.WriteLine("enter the no.1");
                int n1 = int.Parse(Console.ReadLine());

                Console.WriteLine("enter the no.2");
                int n2 = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    Console.WriteLine(n1 + n2);
                }
                else if (choice == 2)
                {
                    Console.WriteLine(n1 - n2);
                }
                else if (choice == 3)
                {
                    Console.WriteLine(n1 * n2);
                }
                else if (choice == 4)
                {
                    Console.WriteLine(n1 / n2);
                }
                else if (choice == 5)
                {
                    Console.WriteLine(n1 % n2);
                }

                Console.WriteLine("Press quit to exit");
                string res = Console.ReadLine();
                if (res == "Quit")
                {
                    break;
                }
            }
        }
        public static void loopQ19()
        {
            Console.WriteLine("enter the number");
            int N = int.Parse(Console.ReadLine());
            int usercount = 0;
            int computercount = 0;
            for (int i = 1; i <= N; i++)
            {
                Console.WriteLine("1.rock");
                Console.WriteLine("2.paper");
                Console.WriteLine("3.scissor");

                int UC = int.Parse(Console.ReadLine());

                Random R = new Random();
                int CC = R.Next(1, 3);

                if (UC==CC)
                {
                    Console.WriteLine("draw");
                }
                else if (UC==1 && CC==3)
                {
                    Console.WriteLine("user win");
                    usercount++;
                }
                else if  (UC==2 && CC==1)
                {
                    Console.WriteLine("user win");
                    usercount++;
                }
                else if (UC == 3 && CC == 2)
                {
                    Console.WriteLine("user win");
                    usercount++;
                }
                else
                {
                    usercount++;
                }
                if (UC > CC)
                {
                    Console.WriteLine("user win");
                }
            }
        }

        public static void loopQ20()
        {
            Random R=new Random();
            int C = R.Next(1, 20);

            while(true)
            {
                Console.WriteLine("Enter the  number");
                int N=int.Parse(Console.ReadLine());

                if (N==C)
                {
                    Console.WriteLine("congrats"+ N);
                    break;
                }
                else if (N > C)
                {
                    Console.WriteLine("biggest"+ N);
                }
                else if (N < C)
                {
                    Console.WriteLine("smallest"+ N);
                }
            }
        }


     }
}
    