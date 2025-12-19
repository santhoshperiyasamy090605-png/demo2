using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication4
{
    class car:bike
    {
        public int Vehicleamount;

        public void DisplayCar()
        {
            Console.WriteLine("Car Details");
            Console.WriteLine(Name);
            Console.WriteLine(Color);
            Console.WriteLine(Wheeles);
            Console.WriteLine(TopSpeed);
            Console.WriteLine(Number);
            Console.WriteLine(FuelType);
            Console.WriteLine(Vehicleamount);
        }
    }
}
