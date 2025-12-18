using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Write a C# class called 'Vehicle' with properties like 'brand', 'model', and 'year'. Initiate the variable 
             through constructor and display the value and then free up the initiated values.*/
            Vehicle car = new Vehicle("Toyota", "Corolla", 2020);
            car.DisplayInfo();
            car.ClearData();
        }
    }
}
