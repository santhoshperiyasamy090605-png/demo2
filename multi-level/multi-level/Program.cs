using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace multi_level
{
    class Program
    {
        static void Main(string[] args)
        {
            SportsCar sp = new SportsCar();
            sp.brand = "TZU";
            sp.color = "WHITE";
            sp.price = 100000000;
            sp.Accelerate(100);
            sp.DisplaySportsCar();
            sp.Accelerate(150);
            sp.DisplaySportsCar();
            sp.StartEngine();
            sp.StopEngine();
            sp.Accelerate(-20);
            sp.DisplaySportsCar();
        }
    }

    class vehicle
    {
        public string brand;
        public string color;
        public int price;
        public int CurrentSpeed;
        public void DisplayVehicle()
        {
        
        }
    }

    class car : vehicle
    {
        public void StartEngine()
        {
            Console.WriteLine("Car engine started");
        }
        public void StopEngine()
        {
            Console.WriteLine("Car engine stopped");
        }
        public void Accelerate(int value)
        {
            CurrentSpeed = CurrentSpeed + value;
        }
    }

    class Bike:vehicle
    {

    }

    class SportsCar : car
    {
        public void DisplaySportsCar()
        {
            Console.WriteLine(brand);
            Console.WriteLine(color);
            Console.WriteLine(price);
            Console.WriteLine(CurrentSpeed);
        
        }
    
    }
}
