using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_12
{
    public class Temperature
    {
        private int celsius;
        // Parameterized constructor
        public Temperature(int c)
        {
            celsius = c;
        }
        public void ConvertToFahrenheit()
        {
            int fahrenheit = (celsius * 9 / 5) + 32;
            Console.WriteLine("Celsius: " + celsius);
            Console.WriteLine("Fahrenheit: " + fahrenheit);
        }
    }
}
