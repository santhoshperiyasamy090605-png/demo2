using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sorted
{
    class Program
    {
        static void Main(string[] args)
        {
            //key values pair
            SortedList<int, string> studlist = new SortedList<int, string>();
            studlist.Add(110, "anand");
            studlist.Add(101,"vicky");
            studlist.Add(105, "sivash");
            studlist.Add(106, "kumar");

            Console.WriteLine(studlist[101]);
            Console.WriteLine("Print all value");
            foreach (var item in studlist)
            {
                Console.WriteLine(item.Key + "" + item.Value);
            }

            studlist.Remove(106);
            studlist.RemoveAt(1);

            Console.WriteLine("After remove");
            foreach (var item in studlist)
           {
                Console.WriteLine(item.Key+""+item.Value);
           }

            Console.WriteLine(studlist.Count);
            Console.WriteLine(studlist.Capacity);

            studlist.Clear();

            if (studlist.ContainsKey(101))
            {
                Console.WriteLine("it contains");
            }
            else
            {
                Console.WriteLine("it does not exist");
            }
        }
    }
}
