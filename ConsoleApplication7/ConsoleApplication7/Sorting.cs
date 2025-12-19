using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication7
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] a = new int[] { 2, 4, 1, 5, 6, 3, 5, 9, 8, 7 };
            Console.WriteLine("Before sort");

            foreach (var item in a)
            {
                Console.WriteLine(item);
            }
            Array.Sort(a);

            Array.Sort(a, new MyCustomsort());
            Console.WriteLine("After sort");

            foreach (int item in a)
            {
                Console.WriteLine(item);
            }

            string[] b = new string[] { "Lagu", "Aj", "Arun", "Santo", "ayu", "Zohya" };
            Array.Sort(b, new MyCustomstringsort());

            foreach (var item in b)
            {
                Console.WriteLine(item);
            }
        }
    }
    
    //Descending order

    class MyCustomsort : IComparer<int>
    {
        public int Compare(int x, int y)
        {
            return y.CompareTo(x);  //Positive Negative 0
        }
    }
    class MyCustomstringsort : IComparer<string>
    {
        public int Compare(string  x, string y)
        {
            return y.CompareTo(x);
        }
    }
}
