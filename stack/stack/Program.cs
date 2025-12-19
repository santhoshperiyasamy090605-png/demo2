using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stack
{
    class Program
    {
        static void Main(string[] args)
        {
            Stack<int> numbers = new Stack<int>();
            numbers.Push(10);
            numbers.Push(5);
            numbers.Push(7);
            numbers.Push(15);

            foreach (int item in numbers)
            {
                Console.WriteLine(item);
            }

            //remove an element
            Console.WriteLine("remove the element");
            Console.WriteLine(numbers.Pop());
            Console.WriteLine(numbers.Pop());

            Console.WriteLine("After the remove");
            foreach (int item in numbers)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("to peek the element");
            Console.WriteLine(numbers.Peek());

        }
    }
}
