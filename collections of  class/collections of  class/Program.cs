using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace collections_of__class
{
    class Program
    {
        static void Main(string[] args)
        {
            //Creating a list of integers
            List<int> numbers = new List<int>();

            //Adding Elements
            numbers.Add(10);
            numbers.Add(20);
            numbers.Add(30);
            numbers.Add(40);

            Console.WriteLine("Elements at index 0:"+numbers[1]); //0:20

            //Iterating through the list
            Console.WriteLine("List Elements");
            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }

            //Iterating using for
            Console.WriteLine("List Elements 2");
            for (int i = 0; i < numbers.Count; i++)
            {
                Console.WriteLine(numbers[i]);
            }

            //Removing an element
            numbers.Remove(20);

            //Remove by index value
            numbers.RemoveAt(0); //10,40

            Console.WriteLine("List Elements after remove");
            for (int i = 0; i < numbers.Count; i++)
            {
                Console.WriteLine(numbers[i]);
            }

            //Checking if an element exists in the list
            for (int i = 0; i < numbers.Count; i++)
            {
                if (numbers.Contains(20))
                {
                    Console.WriteLine("20 is in the list");
                }
                else
                {
                    Console.WriteLine("20 is not in  the list");
                } 
            }

            //Getting the number of elemente in the lists
            Console.WriteLine("Number of elements in the list:"+numbers.Count);

            //Inserting Elements
            //Inserting an 
            numbers.Insert(1, 15);

            //Finding Elements
            //Finding the first index  of an element
            int index = numbers.IndexOf(30);

            //Find the last index of an element
            int lastIndex = numbers.LastIndexOf(30);

            //Sorting
            //sorting the list order
            numbers.Sort();

            //Sorting in reverse order
            numbers.Sort((a, b) => b.CompareTo(a));

            //Range Operations
            //Getting a range of elements
            //Get elements from indes 1 to 2(inclusive)
            List<int> range = numbers.GetRange(1, 2);

            //Removing  a range of elements
            numbers.RemoveRange(0, 2);

            //Remove elements from index 0 to 1(inclusive)

            //Checking for conditions
            //Checking if all elements satisfy a condition
            bool allGreaterThanZero = numbers.All(n => n > 0);

            //Converting to Array
            //Converting the list to an array
            int[] array = numbers.ToArray();

            //Copying Elements
            //Copying elements to another list
            List<int> copy = new List<int>(numbers);

            //ForEach Method
            //Using the ForEach method to perform an action on each element
            numbers.ForEach(n=>Console.WriteLine(n));

            //Clearing the list
            numbers.Clear();
            Console.WriteLine("Number of elements after clearing the list:" + numbers.Count);
        }
    }
}
