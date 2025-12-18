/*Define a struct Complex with fields real and imag. Write methods to add and subtract two complex numbers using the struct.*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_02
{
    internal class Program
    {
        struct Complex
        {
            public double real;
            public double imag;

            public Complex(double real, double imag)
            {
                this.real = real;
                this.imag = imag;
            }

            public static Complex Add(Complex c1, Complex c2)
            {
                return new Complex(c1.real + c2.real, c1.imag + c2.imag);
            }

            public static Complex Subtract(Complex c1, Complex c2)
            {
                return new Complex(c1.real - c2.real, c1.imag - c2.imag);
            }

            public static Complex Multiply(Complex c1, Complex c2)
            {
                double realPart = c1.real * c2.real - c1.imag * c2.imag;
                double imagPart = c1.real * c2.imag + c1.imag * c2.real;
                return new Complex(realPart, imagPart);
            }

            public static Complex Divide(Complex c1, Complex c2)
            {
                double denominator = c2.real * c2.real + c2.imag * c2.imag;
                if (denominator == 0)
                    throw new DivideByZeroException("Cannot divide by zero complex number.");

                double realPart = (c1.real * c2.real + c1.imag * c2.imag) / denominator;
                double imagPart = (c1.imag * c2.real - c1.real * c2.imag) / denominator;
                return new Complex(realPart, imagPart);
            }

            public double Magnitude()
            {
                return Math.Sqrt(real * real + imag * imag);
            }

            public double Phase()
            {
                return Math.Atan2(imag, real);
            }

            public override string ToString()
            {
                string sign = imag >= 0 ? "+" : "-";
                return $"{real} {sign} {Math.Abs(imag)}i";
            }
        }

        static Complex ReadComplex(string prompt)
        {
            Console.WriteLine(prompt);
            double real, imag;

            while (true)
            {
                Console.Write("Enter real part: ");
                if (double.TryParse(Console.ReadLine(), out real))
                    break;
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }

            while (true)
            {
                Console.Write("Enter imaginary part: ");
                if (double.TryParse(Console.ReadLine(), out imag))
                    break;
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }

            return new Complex(real, imag);
        }

        static void Main(string[] args)
        {
            Complex c1 = ReadComplex("Enter the first complex number:");
            Complex c2 = ReadComplex("Enter the second complex number:");

            Complex sum = Complex.Add(c1, c2);
            Complex diff = Complex.Subtract(c1, c2);
            Complex prod = Complex.Multiply(c1, c2);
            Complex quot = Complex.Divide(c1, c2);

            Console.WriteLine($"\nFirst Complex Number: {c1}");
            Console.WriteLine($"Second Complex Number: {c2}");
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Difference: {diff}");
            Console.WriteLine($"Product: {prod}");
            Console.WriteLine($"Quotient: {quot}");
            Console.WriteLine($"|{c1}| = {c1.Magnitude():F2}, Phase = {c1.Phase():F2} radians");
            Console.WriteLine($"|{c2}| = {c2.Magnitude():F2}, Phase = {c2.Phase():F2} radians");

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
