using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace File_read
{
    class Program
    {
        static void Main(string[] args)
        {
            //read to a file
            string path = @"D:\Myfolder\demo.txt";
            string result = File.ReadAllText(path);
            Console.WriteLine(result);

            string[] res = File.ReadAllLines(path);
            Console.WriteLine("Second line " + res[1]);


            Console.WriteLine("Print all lines");
            for (int i = 0; i < res.Length; i++)
            {
                Console.WriteLine(res[i]);
            }

            Console.WriteLine("Stream Reader");
            StreamReader reader = new StreamReader(path);
            string res1 = reader.ReadToEnd();
            Console.WriteLine(res1);

        }
    }
}
