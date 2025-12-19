using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication6
{
    class Program
    {
        static void Main(string[] args)
        {
            //Single line comment
            //Multi line comment

            //Console.WriteLine("Hello World");   //string type
            //Console.WriteLine(7);               //int type
            //Console.WriteLine(true);            //boolean type
            //Console.WriteLine('A');             //character type

            string name = "Santhosh kumar";
            int age = 20;
            string height = "174cm";
            double weight = 63;
            bool marriedstatus = false;

            string name2 = "Vikram";
            int age2 = 20;
            string height2 = "170cm";
            double weight2 = 74;
            bool marriedstatus2 = false;

            string name3 = "Shiva";
            int age3 = 21;
            string height3 = "172cm";
            double weight3 = 55;
            bool marriedstatus3 = true;


            Console.WriteLine(name);
            Console.WriteLine(age);
            Console.WriteLine(height);
            Console.WriteLine(weight);
            Console.WriteLine(marriedstatus);

            Console.WriteLine("Your name is "+name);

            Console.WriteLine(name2);
            Console.WriteLine(age2);
            Console.WriteLine(height2);
            Console.WriteLine(weight2);
            Console.WriteLine(marriedstatus2);

            Console.WriteLine("Your name is "+name2);

            Console.WriteLine(name3);
            Console.WriteLine(age3);
            Console.WriteLine(height3);
            Console.WriteLine(weight3);
            Console.WriteLine(marriedstatus3);

            Console.WriteLine("Your name is "+name3);
        }
    }
}
