using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dic
{
    class Program
    {
        static void Main(string[] args)
        {
            //search operation
            //key value pair
            //key must be unique

            Dictionary<int, string> mydic = new Dictionary<int, string>();

            mydic.Add(101, "santhosh");
            mydic.Add(102, "kumar");
            mydic.Add(103, "shiva");
          //  mydic.Add(101, "vikram"); error

            if (mydic.ContainsKey(106))
            {
                Console.WriteLine("it already exist");
            }
            else
            {
                Console.WriteLine("it does not exist");
            }

            //To get a value by key
            Console.WriteLine("First record" + mydic[102]);

            foreach (var item in mydic)
            {
                Console.WriteLine(item); 
            }

            foreach (int item in mydic.Keys)
            {
                Console.WriteLine(item);
            }
            foreach (var item in mydic.Values)
            {
                Console.WriteLine(item);
            }

            if (mydic.ContainsValue("kumar"))
            {
                Console.WriteLine("Contains kumar");
            }
            else
            {
                Console.WriteLine("Does not contains");
            }

            //to change the values
            mydic[101] = "vikram";
            Console.WriteLine("After change");
            for (int i = 0; i < mydic.Count; i++)
            {
                var res = mydic.ElementAt(i);
                Console.WriteLine(res.Key + "" + res.Value);
            }
            //foreach (var item in mydic)
            //{
            //    Console.WriteLine(item.Key+""+item.Value);
            //}

            //it will add instead of update
            mydic[110] = "meeran";
            Console.WriteLine("After change");
            foreach (var item in mydic)
            {
                Console.WriteLine(item);
            }

            if (mydic.ContainsKey(121))
            {
                Console.WriteLine(mydic[121]="kannan");
            }
            else
            {
                Console.WriteLine("key does not exist");
            }

            Console.WriteLine(mydic.Count);

            mydic.Remove(101);
            Console.WriteLine("After remove");

            foreach (var item in mydic)
            {
                Console.WriteLine(item.Key+""+item.Value);
            }           
        }
    }
}
