using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Leetcode
{
    class Program
    {
        static void Main(string[] args)
        {
            //L1();
            L209();

        }
        public static void L1()
        {
            Dictionary<int, string> fruits = new Dictionary<int, string>();
            fruits.Add(1, "Apple");
            fruits.Add(2, "Orange");
            fruits.Add(3, "Mango");
            fruits.Add(4, "Strawberry");
            fruits.Add(5, "Blueberry");
            fruits.Add(6, "Cherry");
            fruits.Add(7, "Banana");

            Console.WriteLine("Enter the no.");
            int n = int.Parse(Console.ReadLine());

            if (fruits.ContainsKey(n))
            {
                Console.WriteLine("key values : " + fruits[n]);
            }
            else
            {
                Console.WriteLine("Key not found");
            }
        }
        public static void L2()
        {
            Dictionary<int, string> fruits = new Dictionary<int, string>();
            fruits.Add(1, "Apple");
            fruits.Add(2, "orange");
            fruits.Add(3, "Mango");

            foreach (var item in fruits)
            {
                Console.WriteLine(item);
            }
        }
        public static void L209()
        {
            int target = 7;  
            int[] n = { 2, 3, 1, 2, 4, 3 };
            int left = 0;
            int right = n.Length - 1;
            int sum = 0;

            while (left < right)
            {
                //sum = n[left] + n[right];

                for (int i = 0; i < n.Length - 1; i++)
                {
                    sum = sum + i;
                }

                Console.WriteLine(sum);
            }


        }
 
    }
}
