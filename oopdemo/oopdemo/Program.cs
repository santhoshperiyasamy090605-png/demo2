using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopdemo
{
    class Program
    {
        static void Main(string[] args)
        {

            Student s = new Student();
            s.Name = "anand";
            s.Age = 39;
            s.Display();


            Student s2 = new Student();
            s2.Name = "ravi";
            s2.Age = 33;
            s2.Display();

            Student s3 = new Student();
            s3.Name = "mani";
            s3.Age = 39;
            s3.Display();
        }
    }
}
