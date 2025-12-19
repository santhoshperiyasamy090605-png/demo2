using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Functiondemo.s1Q1
{
    class Program
    {
        static void Main(string[] args)
        {
            S1Q17();
        }
        public static bool IsEven(int n)

        {
            return n % 2 == 0;
        }
        public static void S1Q01()
        {

            Console.WriteLine("enter the no1");
            int n1 = int.Parse(Console.ReadLine());

            if (IsEven(n1))
            {
                Console.WriteLine("Even");
            }
            else
            {
                Console.WriteLine("Odd");
            }
        }

            public static bool IsOdd(int n)
             {
                 return n % 2 == 1;
             }
             public static void s2Q2()
             {           
              Console.WriteLine("enter the no2");
              int n2 = int.Parse(Console.ReadLine());
                
              if (IsOdd(n2))
               {
                 Console.WriteLine("Odd");
               }
               else
               {
                Console.WriteLine("Even");
               }     
        }
             public static void S1Q02()
             {
                 Console.WriteLine("Enter the number1");
                 int n1 = int.Parse(Console.ReadLine());
                 Console.WriteLine("Enter the number2");
                 int n2 = int.Parse(Console.ReadLine());

                 int addresult = Add(n1, n2);
                 int diffresult = Diff(n1, n2);
                 int prodresult = Prod(n1, n2);

                 Console.WriteLine(addresult);
                 Console.WriteLine(prodresult);
                 Console.WriteLine(diffresult);
             }

             public static int Add(int a, int b)
             {
                 return a + b;
             }
             public static int Diff(int a, int b)
             {
                 return a - b;
             }
             public static int Prod(int a, int b)
             {
                 return a * b;
             }

             public static void S1Q15()
             {
                 Console.WriteLine("Enter the bill amount");
                 int amount = int.Parse(Console.ReadLine());
                 int tips = 5;

                 int tipamount = Calculate_Percetage(amount, tips);
                 Console.WriteLine(tipamount);
             }
             public static int Calculate_Percetage(int x, int Percentage)
             {
                 return x * Percentage / 100;
             }

             public static void S1Q17()
             {        
        //Console.WriteLine("enter the basicpay");
        //int bp=int.Parse(Console.ReadLine());
                 int bp = GetIntInput("enter the basic pay");

        //Console.WriteLine("enter the DA");
        //int DA=int.Parse(Console.ReadLine());
                 int DA = GetIntInput("enter the DA");

        //Console.WriteLine("enter the TA");
        //int TA=int.Parse(Console.ReadLine());
                 int TA = GetIntInput("enter the TA");

        int PF=8;

        //int daamount=bp*DA/100;
        //int taamount=bp*TA/100;
        //int pfamount=bp*PF/100;

        int daamount = Calculate_Percetage(bp, DA);
        int taamount = Calculate_Percetage(bp, TA);
        int pfamount = Calculate_Percetage(bp, PF);

        Console.WriteLine(bp + daamount + taamount- pfamount);
         }
          public static int GetIntInput(String message)
       {
        Console.WriteLine(message);
        int input=int.Parse(Console.ReadLine());
        return input;
       }
    }
}
