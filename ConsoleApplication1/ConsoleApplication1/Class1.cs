using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1
{
    class student
    {
        //property  or data member
        public string name;
        public int age;

        public void WelcomeStudent()
        {
            Console.WriteLine("Welcome" + name);
        }

        public override string ToString()
        {
            return name + "-" + age;
        }
    }
}
