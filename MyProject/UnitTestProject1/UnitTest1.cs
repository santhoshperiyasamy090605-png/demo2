using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MyProject;

namespace MyUnitTestProject
{
    [TestClass]
    public class UniTtest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            MyMaths m = new MyMaths();
            int actual = m.Add(10, 20);
            int expected = 40;
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Testmethod2()
        {
            MyMaths m = new MyMaths();
            int actual = m.Add(10, 40);
            int expected = 50;
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Testmethod3()
        {
            MyMaths m = new MyMaths();
            int actual = m.Diff(10, 40);
            int expected = 30;
            Assert.AreEqual(expected, actual);
        }
    }
}
