using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication4
{
    class Program
    {
        static void Main(string[] args)
        {
            bike b = new bike();
            b.Name = "YAMAHA R15 v3";
            b.Color = "Black";
            b.Wheeles = 2;
            b.TopSpeed = @"140 to 150km\h";
            b.Number="TN 45 SG 0908";
            b.FuelType="Perol";
            b.bikeprice = 150000;
            b.Displaybike();

            bike b1 = new bike();
            b1.Name = "KAWASAKI NINJA H2R";
            b1.Color = "BLACK & GREEN";
            b1.Wheeles = 2;
            b1.TopSpeed = @"258 to 400km\h";
            b1.Number = "TN 45 GS 0809";
            b1.FuelType = "Perol";
            b1.bikeprice = 9200000;
            b1.Displaybike();
            


            car c = new car();
            c.Name = "Ferrari";
            c.Color = "Red";
            c.Wheeles = 4;
            c.TopSpeed= @"310 km\h";
            c.Number = "SG 98 AA 7000";
            c.FuelType = "Petrol";
            c.Vehicleamount = 30000000;
            c.DisplayCar();

        }
    }
}
