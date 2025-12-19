using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace multiple_inheritance
{
    class Program
    {
        static void Main(string[] args)
        {
            SportsBike sb = new SportsBike();
            sb.Customer_name = "Arun";
            sb.Brand="YAMAHA RX100";
            sb.Color = "RED";
            sb.Price = 75000;
          //  sb.Acceleration(200);
            sb.DisplaySportsBike();

            //IEngine e = new IEngine(); default value of a error

            IEngine e = new car();
            e.StartEngine();
            e.StopEngine();

            
        }
    }
    class Vehicle
    {
        public string Customer_name;
        public string Brand;
        public string Color;
        public int Price;
        public int TopSpeed;
        public int CurrentSpeed;
        

        public void DisplayVehicle()
        { 
        
        }
    }
    class car: IEngine
    {
        public void StartEngine()
        {
            Console.WriteLine("Car engine started");
        }
        public void StopEngine()
        {
            Console.WriteLine("Car engine stopped");
        }
        
    }
    class Bike:Vehicle
    {
        public void StartEngine()
        {
            Console.WriteLine("Bike engine started");
        }
        public void StopEngine()
        {
            Console.WriteLine("Bike engine stopped");
        }
        public void Accelertion(int value)
        {
            CurrentSpeed = CurrentSpeed + value;
        }
     
    }
    class SportsBike : Vehicle, IEngine
    {
        public void DisplaySportsBike()
        {
            Console.WriteLine(Customer_name);
            Console.WriteLine(Brand);
            Console.WriteLine(Color);
            Console.WriteLine(Price);
            Console.WriteLine(TopSpeed);

        }
        public void StartEngine()
        {
            Console.WriteLine("Bike engine started");
        }
        public void StopEngine()
        {
            Console.WriteLine("Bike engine stopped");
        }


    }

    interface IEngine
    { 
        //can not create an object
        //only abstract method

        void StartEngine();
        void StopEngine();
        //void Accelertion();
    }
}
