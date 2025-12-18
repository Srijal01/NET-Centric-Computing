/*Write a generic class Box<T> with methods SetValue(T val) and GetValue(). Test it with int, string and double.*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_05
{
    // Generic class Box<T> with SetValue and GetValue methods
    class Box<T>
    {
        private T value;

        public void SetValue(T val)
        {
            value = val;
        }

        public T GetValue()
        {
            return value;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Test with int
            Box<int> intBox = new Box<int>();
            Console.Write("Enter an integer value: ");
            int intInput;
            while (!int.TryParse(Console.ReadLine(), out intInput))
            {
                Console.Write("Invalid input. Please enter a valid integer: ");
            }
            intBox.SetValue(intInput);
            Console.WriteLine("Int value stored in Box: " + intBox.GetValue());

            // Test with string
            Box<string> strBox = new Box<string>();
            Console.Write("Enter a string value: ");
            string strInput = Console.ReadLine();
            strBox.SetValue(strInput);
            Console.WriteLine("String value stored in Box: " + strBox.GetValue());

            // Test with double
            Box<double> doubleBox = new Box<double>();
            Console.Write("Enter a double value: ");
            double doubleInput;
            while (!double.TryParse(Console.ReadLine(), out doubleInput))
            {
                Console.Write("Invalid input. Please enter a valid double: ");
            }
            doubleBox.SetValue(doubleInput);
            Console.WriteLine("Double value stored in Box: " + doubleBox.GetValue());

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
