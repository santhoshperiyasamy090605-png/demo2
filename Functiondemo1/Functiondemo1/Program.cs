using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Functiondemo1
{
    class Program
    {
        static void Main(string[] args)
        {

            sq5();
        }
        public static void add()
        {
            Console.WriteLine("enter the number1");
            int n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("enter the number2");
            int n2 = int.Parse(Console.ReadLine());
            Console.WriteLine("sum of numbers "+(n1 + n2));
            Console.WriteLine("two numbers of sub"+(n1 - n2));
            Console.WriteLine("two numbers of multi"+(n1 * n2));
            Console.WriteLine("two numbers of divison"+(n1 / n2));
            Console.WriteLine("two numbers of modulus division"+(n1 % n2));
        }
        public static void sq1()
        {
            Console.WriteLine("1.Rock");
            Console.WriteLine("2.Paper");
            Console.WriteLine("3.Scissors");

            Console.WriteLine("enter your choice");
            int uc = int.Parse(Console.ReadLine());

            Random r = new Random();
            int cc = r.Next(1, 3);

            if (uc == cc)
            {
                Console.WriteLine("draw");
            }
            else if ((uc == 1 && cc == 3) || (uc == 2 && cc == 1) || (uc == 3 && cc == 2))
            {
                Console.WriteLine("user win");
            }
            else
            {
                Console.WriteLine("com win");
            }
        }

        public static void sq3()
        {
            Console.WriteLine("enter your number 1-8");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("enter a letter");
            char b = char.Parse(Console.ReadLine()); ;

            if ((a + b) % 2 != 0)
            {
                Console.WriteLine("white");

            }
            else
            {
                Console.WriteLine("black");
            }
        }
        public static void sq4()
        {
            Console.WriteLine("enter the number");
            int a = int.Parse(Console.ReadLine());

            if (a >=90)
            {
                Console.WriteLine("a");
            }
            else if (a >= 80)
            {
                Console.WriteLine("b");
            }
            else if (a >= 60)
            {
                Console.WriteLine("c");
            }
            else if (a >= 50)
            {
                Console.WriteLine("d");
            }
            else if (a < 50)
            {
                Console.WriteLine("f");
            }
        }

        public static void sq5()
        {
            add(5,3);
            add(5,5,5);
            Console.WriteLine(add(5,3));
        }

        //without return type with parameter
        public static void add(int a, int b,int c)
        {
            Console.WriteLine(a+b+c);
        }
        //with return type without parameter
         public static int add1()
        {
            Console.WriteLine("enter the number");
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine()); ;
            return a + b;   
        }
        //with return type with parameter
        public static int add(int a, int b)
        {
            return a + b;
        }           
    }
}