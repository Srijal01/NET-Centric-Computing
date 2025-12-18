using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Write a C# program to change the temperature from degree to Fahrenheit with parameterized constructor.*/
            Console.Write("Enter temperature in Celsius: ");
            int celsiusInput = int.Parse(Console.ReadLine());
            Temperature temp = new Temperature(celsiusInput);
            temp.ConvertToFahrenheit();
        }
    }
}
