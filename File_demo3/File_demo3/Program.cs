using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace File_demo3
{
    class Program
    {
        static void Main(string[] args)
        {
            string path = @"D:\Myfolder\demofile.txt";
            //File.Create(Path);
            string message = "Hello Santhosh kumar \n Welcome to Coimbatore";
            File.WriteAllText(path, message);

            string newpath=@"D:\Myfolder\demofile2.txt";

            //Append true avoid overwriting

            StreamWriter writer = new StreamWriter(newpath, true);

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine("Enter your Name");
                string name = Console.ReadLine();

                Console.WriteLine("Enter your Age");
                int age = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter your City");
                string city = Console.ReadLine();

                writer.WriteLine(name + "," + age + "," + city);

            }

            writer.Close();
        }
    }
}
