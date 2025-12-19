using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main(string[] args)
        {
            //object
            student s1 = new student();
            s1.name = "anand";
            s1.age = 39;

            Console.WriteLine(s1.name);
            Console.WriteLine(s1.age);
            s1.WelcomeStudent();

            student s2 = new student();
            s2.name = "ravi";
            s2.age = 38;
            s2.WelcomeStudent();

            Console.WriteLine(s1);
            Console.WriteLine(s2);
        }
    }
}
