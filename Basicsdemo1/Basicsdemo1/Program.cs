using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basicsdemo1
{
    class Program
    {
        static void Main(string[] args)
        {
            S1Q07();
        }
        //public static void S1Q02()
        //{
        //    Console.WriteLine("enter the number");
        //    int a = int.Parse(Console.ReadLine());

        //    Console.WriteLine(Math.Pow(N));

        //}

        public static void S1Q03()
        {
            Console.WriteLine("enter the no.1");
            int l = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.2");
            int w = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.3");
            int h = int.Parse(Console.ReadLine());

            Console.WriteLine(l * w * h);

        }
        public static void S1Q06()
        {
            Console.WriteLine("enter the no.1");
            int N1 = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.2");
            int N2 = int.Parse(Console.ReadLine());

            Console.WriteLine(N1/N2);
            Console.WriteLine(N1 % N2);     
        }
        public static void S1Q07()
        {
            Console.WriteLine("enter the given no.");
            int N = int.Parse(Console.ReadLine());

            Console.WriteLine(Math.Sqrt(N));        
        }

        public static void S1Q08()
        {
            Console.WriteLine("enter the no.2");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.3");
            int h = int.Parse(Console.ReadLine());

            Console.WriteLine(1 / 2 * (b * h));        
        }
        public static void S1Q09()
        {
            Console.WriteLine("enter the value");
            int km = int.Parse(Console.ReadLine());

            double kmtomile = 0.6213171;

            Console.WriteLine(km*kmtomile);
        }
        public static void S1Q10()
        {
            Console.WriteLine("enter the no.1");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.2");
            int b = int.Parse(Console.ReadLine());

            int temp = a;
            a = b;
            b = temp;

            Console.WriteLine(a);
            Console.WriteLine(b);
        }

        public static void S1Q15()
        {
            int length = 1000;
            int width = 1000;

            Console.WriteLine(length*width/43560);
        
        }

        public static void S1Q16()
        {
            Console.WriteLine("enter the natural number");
            int N = int.Parse(Console.ReadLine());

            Console.WriteLine(N*(N+1)/2);       
        }

        public static void S1Q17()
        {
            Console.WriteLine("enter the no.1");
            int N1 = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.2");
            int N2 = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.3");
            int N3 = int.Parse(Console.ReadLine());

            Console.WriteLine("Average");
            Console.WriteLine((N1 + N2 + N3 )/ 3);
        }

        public static void S1Q18()
        {
            Console.WriteLine("enter the bill amount");
            int billamount = 1000;

            Console.WriteLine(billamount*5/100);
        }

        public static void S1Q20()
        {
            Console.WriteLine("enter the basicpay");
            int BP = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the DA");
            int DA = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the TA");
            int TA = int.Parse(Console.ReadLine());

            int PF = 8;

            Console.WriteLine("Calculate the gross pay");
            //Console.WriteLine(BP+DA+TA-PF); this is a wrong
            Console.WriteLine(BP + (BP * DA / 100) + (BP * TA / 100) - (BP * PF / 100));
        }

        public static void S1Q21()
        {
            Console.WriteLine("enter the no.1");
            int P = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.2");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.3");
            int r=int.Parse(Console.ReadLine());

            Console.WriteLine("Simple interest");
            Console.WriteLine(P * n * r / 100);
        }

        public static void S1Q22()
        {
            Console.WriteLine("enter the principal balance");
            int p = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the interest rate");
            float r = float.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.of times");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("enter the no.of time periods");
            int t = int.Parse(Console.ReadLine());

            Console.WriteLine(p*Math.Pow((1+r/n),(n*t)));       
        }

        public static void S1Q24()
        {
            Console.WriteLine("enter the height value");
            float height = float.Parse(Console.ReadLine());

            Console.WriteLine("enter the weight value");
            float weight = float.Parse(Console.ReadLine());

            Console.WriteLine(weight / height * height);       
        }

        public static void S1Q25()
        {
            Console.WriteLine("Roll.no");
            int rn = int.Parse(Console.ReadLine());

            Console.WriteLine("Name");
            string n = Console.ReadLine();

            Console.WriteLine("enter your tamil marks");
            int tam = int.Parse(Console.ReadLine());

            Console.WriteLine("enter your english mark");
            int eng = int.Parse(Console.ReadLine());

            Console.WriteLine("enter your maths mark");
            int mat = int.Parse(Console.ReadLine());

            int total = tam + eng + mat;

            float avg = total/3;

            Console.WriteLine("Total "+total);

            Console.WriteLine("Average "+avg);
        
        }        
    }
}
