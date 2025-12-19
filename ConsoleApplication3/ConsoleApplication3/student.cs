using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication3
{
    class student
    {
        public string Name;
        public int Age;

        public void DisplayStudent()
        {
            Console.WriteLine("Student details");
            Console.WriteLine(Name);
            Console.WriteLine(Age);
        }
    }
}
