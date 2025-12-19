using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication4
{
    class bike
    {
        public string Name;
        public string Color;
        public int Wheeles;
        public string TopSpeed;
        public string Number;
        public string FuelType;
        public int bikeprice;
       
        public void Displaybike()
        {
            Console.WriteLine("Bike Details");
            Console.WriteLine(Name);
            Console.WriteLine(Color);
            Console.WriteLine(Wheeles);
            Console.WriteLine(TopSpeed);
            Console.WriteLine(Number);
            Console.WriteLine(FuelType);
            Console.WriteLine(bikeprice);
            
        }
    }
}
