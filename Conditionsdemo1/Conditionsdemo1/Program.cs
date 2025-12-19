using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conditionsdemo1
{
    class Program
    {
        static void Main(string[] args)
        {
            S2Q16();
        }
        public static void S2Q01()
        {
            Console.WriteLine("Enter the no.");
            int i = int.Parse(Console.ReadLine());

            if (i > 0)
            {
                Console.WriteLine("Positive");
            }
            else
            {
                Console.WriteLine("Negative");
            }
        }
        public static void S2Q02()
        {
            Console.WriteLine("enter the no.");
            int N = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.2");
            int N2 = int.Parse(Console.ReadLine());

            if (N == N2)
            {
                Console.WriteLine("Is equal");
            }
            else
            {
                Console.WriteLine("Is not equal");
            }       
        }
        public static void S2Q03()
        {
            Console.WriteLine("enter the no.");
            float N = float.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.2");
            float N2 = float.Parse(Console.ReadLine());

            if (N == N2)
            {
                Console.WriteLine("Equal");
            }
            else
            {
                Console.WriteLine("Not Equal");
            }        
        }
        public static void S2Q04()
        {
            Console.WriteLine("Enter a number");
            int N = int.Parse(Console.ReadLine());

            if (N % 2 == 0)
            {
                Console.WriteLine("Even");
            }
            else
            {
                Console.WriteLine("Odd");
            }
        }
        public static void S2Q05()
        {
            Console.WriteLine("enter the leap year");
            int year = int.Parse(Console.ReadLine());

            if (year % 4 == 0 && year % 100 != 0)
            {
                Console.WriteLine("Leap year");
            }
            else if (year % 400 == 0)
            {
                Console.WriteLine("Leap");
            }
            else
            {
                Console.WriteLine("Not Leap year");
            }
        }
        public static void S2Q06()
        {
            Console.WriteLine("enter the number");
            int age = int.Parse(Console.ReadLine());

            if (age > 18)
            {
                Console.WriteLine("Can vote");
            }
            else
            {
                Console.WriteLine("Cannot vote");
            }        
        }
        public static void S2Q07()
        {
            Console.WriteLine("enter the height value");
            float h = float.Parse(Console.ReadLine());

            if (h > 190)
            {
                Console.WriteLine("Tall");
            }
            else if (h >= 150 && h <= 190)
            {
                Console.WriteLine("Medium");
            }
            else if (h < 150 && h >= 0)
            {
                Console.WriteLine("Short");
            }           
        }
        public static void S2Q008()
        {
            Console.WriteLine("enter the no.1");
            int N1 = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.2");
            int N2 = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.3");
            int N3 = int.Parse(Console.ReadLine());

            Console.WriteLine("Largest number");

            if (N1>N2 && N1>N3)
            {
                Console.WriteLine(N1);
            }
            else if (N2>N3 && N2>N1)
            {
                Console.WriteLine(N2);   
            }
            else if (N3>N1 && N3>N2)
            {
                Console.WriteLine(N3);
            } 
        }
        public static void S2Q08()
        {
            Console.WriteLine("enter the no.1");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.2");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.3");
            int c = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.3");
            int d = int.Parse(Console.ReadLine());

            int biggest = a;
            if (biggest < b)
            {
                biggest = b;
            }
            if (biggest < c)
            {
                biggest = c;
            }
            if (biggest < d)
            {
                biggest = d;
            }
            Console.WriteLine("biggest value "+biggest);
        }
        public static void S2Q09()
        {

            Console.WriteLine("enter the no.3");
            int a = int.Parse(Console.ReadLine());


            Console.WriteLine("enter the no.3");
            int b = int.Parse(Console.ReadLine());


            Console.WriteLine("enter the no.3");
            int c = int.Parse(Console.ReadLine());

            int smallest = a;
            if (smallest > b)
            {
                smallest = b;
            }
            if (smallest > c)
            {
                smallest = c;
            }

            Console.WriteLine("smallest "+smallest); 
        }
        public static void S2Q13()
        {
            Console.WriteLine("enter a no.1");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("enter a no.2");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine("enter a no.3");
            int c = int.Parse(Console.ReadLine());  

            int biggest = 20;
            int smallest = 5;
            int middle = (a + b + c) - smallest - biggest;

            Console.WriteLine("biggest "+biggest);
            Console.WriteLine("middle "+middle);
            Console.WriteLine("smallest "+smallest);        
        }
        public static void S2Q14()
        {
            Console.WriteLine("enter the no.1");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.2");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.3");
            int c = int.Parse(Console.ReadLine());

            if ((a + b + c) == 180)
            {
                Console.WriteLine("Triangle can be formed");
            }
            else
            {
                Console.WriteLine("Triangle cannot be formed");
            }       
        }
        public static void S2Q16()
        {
            Console.WriteLine("enter the vowels");
            string ip = Console.ReadLine();

            if (ip == "a" || ip == "e" || ip == "i" || ip == "o" || ip == "s")
            {
                Console.WriteLine("Voewl");
            }
            else
            {
                Console.WriteLine("cannot vowel");
            }
        
        }


    }
}
