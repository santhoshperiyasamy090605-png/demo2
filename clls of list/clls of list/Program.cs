using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clls_of_list
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            numbers.Add(10);
            numbers.Add(98);
            numbers.Add(96);
            numbers.Add(8);
            numbers.Add(9);
            numbers.Add(1);

            Console.WriteLine(numbers[2]);
            Console.WriteLine("Capacity" + "" + numbers.Capacity);
            Console.WriteLine("Count" + "" + numbers.Count);

            Console.WriteLine("to print all numbers");
            for (int i = 0; i < numbers.Count; i++)
            {
                Console.WriteLine(numbers[i]);
            }

            Console.WriteLine("Print the first element");
            Console.WriteLine(numbers[0]);

            Console.WriteLine("Print the middle element");
            Console.WriteLine(numbers[3]);

            Console.WriteLine("Print the last element");
            Console.WriteLine(numbers[5]);

            //Last Element
            Console.WriteLine(numbers[numbers.Count-1]);

            foreach (int data in numbers)
            {
                Console.WriteLine(data);
            }

            //to remove a element
            Console.WriteLine("to remove");
            numbers.Remove(10);
            numbers.Remove(98);

            Console.WriteLine("After remove");
            foreach (int data in numbers)
            {
                Console.WriteLine(data);
            }

            //to check if exits
            if (numbers.Contains(8))
            {
                Console.WriteLine("It contains 8");
            }
            else
            {
                Console.WriteLine("It doesn't exist");
            }

            //sum of the values
            Console.WriteLine("total");
            int total = numbers.Sum();
            Console.WriteLine(total);

            //remove by 1st index value
            numbers.RemoveAt(2);

            //After remove 2nd index value
            Console.WriteLine("After remove 2nd index value");
            foreach  (int data in numbers)
            {
                Console.WriteLine(data);
            }

            //sort in the order line
            Console.WriteLine("Sorted");
            numbers.Sort();
            foreach (int data in numbers)
            {
                Console.WriteLine(data);
            }

            //reverse
            Console.WriteLine("Reverse");
            numbers.Reverse();
            foreach (int  data in numbers)
            {
                Console.WriteLine(data);
            }

            Console.WriteLine("Biggest number"+""+numbers.Max());
            Console.WriteLine("Smallest number"+""+numbers.Min());



            List<string>names=new List<string>();

            names.Add("santhosh");
            names.Add("kumar");
            names.Add("shiva");
            names.Add("vikram");
            names.Add("udhaya");
            names.Add("prakash");
            Console.WriteLine(names[1]);
            Console.WriteLine("Capacity" + " " + numbers.Capacity);
            Console.WriteLine("Count" + " " + numbers.Count);
            foreach (string data in names)
            {
                Console.WriteLine(data);
            }

        }
    }
}