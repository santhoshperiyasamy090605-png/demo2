using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
us
namespace MyUnitTestProject
{
    class Program
    {
        static void Main(string[] args)
        {

        }
    }

    public class MyMaths
    {
        public int Add(int a, int b)
        {
            return a + b;
        }
        public int Sub(int a, int b)
        {
            return a - b;
        }
        public int Diff(int a, int b)
        {
            return Math.Abs(a - b);
        }
    
    }
}
