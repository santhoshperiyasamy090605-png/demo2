using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication3
{
    class Hostelstudent: student
    {
       
            public int Hostelfees;

            public void DisplayHostelStudent()
            {
                Console.WriteLine("Hostel Student");
                Console.WriteLine(Name);
                Console.WriteLine(Age);
                Console.WriteLine(Hostelfees);

            }
        
    }
}
