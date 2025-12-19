using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    class Program
    {
        static void Main(string[] args)
        {
            Vechicle v = new Vechicle();
            v.Regno = "TN 81 AY 5342";
            v.NOOFLitre = 10;
            v.NOOFWheel = 4;

            Console.WriteLine(v);
        } 
    }
    public class Vechicle
    {
        private int no_of_litre;
        private int no_of_wheels;
        public string Regno;
        public int total;



        public int NOOFLitre
        {
            get
            {
                return no_of_litre;
            }
            set
            {
                if (value>0 && value<50)
                {
                    no_of_litre = value;   
                }
                
            }
        }
        public int NOOFWheel
        {
            get
            {
                return no_of_wheels;
            }
            set
            {
                if (value>0 && value<20)
                {
                    no_of_wheels = value;
                }
                
            }
        }
        private int CalculatesAirCost()
        {
            int fuel = 102;
            return no_of_litre * fuel;
        }

        private int CalculatesFuelCost()
        {
            int wheel = 5;
            return no_of_wheels * wheel;
        }
        private int CalculatesTotal()
        {
            return CalculatesAirCost() + CalculatesFuelCost();
        }

        public override string ToString()
        {
            return "Date:" + DateTime.Now.ToString() + "\nRegNo:" + Regno + "\nNo of litre:" + no_of_litre + "\nNo of wheels:" + no_of_wheels + "\nTotal:" + CalculatesTotal();
            
        }
    }
   
}