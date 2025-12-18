using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Create an interface IVehicle with methods StartEngine() and StopEngine(). Implement this interface in two classes: Car and Bike. 
             * Demonstrate calling the methods using interface reference.*/
            IVehicle vehicle = new Car();
            vehicle.StartEngine();
            vehicle.StopEngine();
            Console.WriteLine();
            vehicle = new Bike();
            vehicle.StartEngine();
            vehicle.StopEngine();
        }
    }
}
