/*Write a delegate Calculator that refers to methods Add and Subtract. Demonstrate calling methods using the delegate.*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_06
{
    internal class Program
    {
        // Define the delegate
        delegate int Calculator(int a, int b);

        // Add method
        static int Add(int a, int b)
        {
            return a + b;
        }

        // Subtract method
        static int Subtract(int a, int b)
        {
            return a - b;
        }

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\nSimple Calculator");
                Console.WriteLine("1. Add");
                Console.WriteLine("2. Subtract");
                Console.WriteLine("0. Exit");
                Console.Write("Choose an operation: ");
                string opInput = Console.ReadLine();

                if (opInput == "0")
                {
                    Console.WriteLine("Exiting calculator.");
                    break;
                }

                int x, y;
                Console.Write("Enter the first integer: ");
                while (!int.TryParse(Console.ReadLine(), out x))
                {
                    Console.Write("Invalid input. Please enter a valid integer: ");
                }

                Console.Write("Enter the second integer: ");
                while (!int.TryParse(Console.ReadLine(), out y))
                {
                    Console.Write("Invalid input. Please enter a valid integer: ");
                }

                Calculator calc = null;
                switch (opInput)
                {
                    case "1":
                        calc = Add;
                        Console.WriteLine($"Result: {x} + {y} = {calc(x, y)}");
                        break;
                    case "2":
                        calc = Subtract;
                        Console.WriteLine($"Result: {x} - {y} = {calc(x, y)}");
                        break;
                    default:
                        Console.WriteLine("Invalid operation. Please choose 1, 2, or 0.");
                        break;
                }
            }
        }
    }
}
