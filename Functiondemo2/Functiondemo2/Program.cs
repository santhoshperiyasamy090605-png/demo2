using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Functiondemo2
{
    class Program
    {
        static void Main(string[] args)
        {
            add(5,3);
            add(); 
            Console.WriteLine(add(5,3));
        }

        //without return type with parameter
        public static void add(int a, int b,int c)
        {
            Console.WriteLine(a+b+c);
        }
        //with return type without parameter
         public static int add()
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
