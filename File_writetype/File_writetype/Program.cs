using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace File_writetype
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] mydata = new string[] { "Welcome", "kumar", "Welcome to", "Trichy" };
            File.WriteAllLines(@"D:\Myfolder\demo.txt", mydata);
        }
    }
}
