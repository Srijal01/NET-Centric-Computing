using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_13
{
    public class Vehicle
    {
        public string Brand;
        public string Model;
        public int Year;
        // Constructor to initialize values
        public Vehicle(string brand, string model, int year)
        {
            this.Brand = brand;
            this.Model = model;
            this.Year = year;
        }
        public void DisplayInfo()
        {
            Console.WriteLine("Vehicle Information:");
            Console.WriteLine("Brand: " + Brand);
            Console.WriteLine("Model: " + Model);
            Console.WriteLine("Year: " + Year);
        }
        public void ClearData()
        {
            Brand = null;
            Model = null;
            Year = 0;
            Console.WriteLine("\nVehicle data cleared.");
        }
    }
}
