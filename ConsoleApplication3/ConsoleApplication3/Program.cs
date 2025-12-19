using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication3
{
    class Program
    {
        static void Main(string[] args)
        {
            student s = new student();
            s.Name = "santhosh";
            s.Age = 20;
            s.DisplayStudent();

            Hostelstudent hs = new Hostelstudent();
            hs.Name = "kumar";
            hs.Age = 21;
            hs.Hostelfees = 30000;
            hs.DisplayStudent();
            hs.DisplayHostelStudent();
            

        }
    }
}
