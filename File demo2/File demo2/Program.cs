using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace File_demo2
{
    class Program
    {
        static void Main(string[] args)
        {
            string path = @"D:\Myfolder";
            Directory.CreateDirectory(path);

            DirectoryInfo dir = new DirectoryInfo(path);

            for (int i = 1; i <= 100; i++)
            {
                dir.CreateSubdirectory("Folder" + i);
            }
            if (Directory.Exists(@"D:\Myfolder\folder1001"))
            {
                Directory.Delete(@"D:\Myfolder\folder1001");
            }

            Console.WriteLine(dir.CreationTime);
            Console.WriteLine(dir.FullName);
        }
    }
}