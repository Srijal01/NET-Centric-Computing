using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_Basics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //WAP to get the value from user and check whether the provided number is even or odd.
            Console.WriteLine("Enter a number: ");
            int num;
            if (int.TryParse(Console.ReadLine(), out num))
            {
                if (num % 2 == 0)
                {
                    Console.WriteLine("The number " + num + " is even.");
                }
                else
                {
                    Console.WriteLine("The number " + num + " is odd.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }

            //WAP to display the prime number from 1 to 100. (using for and while loop)
            //For loop
            Console.WriteLine("Prime numbers from 1 to 100 using for loop:");
            for (int i = 2; i <= 100; i++)
            {
                bool isPrime = true;
                for (int j = 2; j <= Math.Sqrt(i); j++)
                {
                    if (i % j == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
                if (isPrime)
                {
                    Console.Write(i + " ");
                }
            }
            Console.WriteLine();

            // Using while loop
            Console.WriteLine("Prime numbers from 1 to 100 using while loop:");
            int num2 = 2;
            while (num2 <= 100)
            {
                bool isPrime = true;
                int j = 2;
                while (j <= Math.Sqrt(num2))
                {
                    if (num2 % j == 0)
                    {
                        isPrime = false;
                        break;
                    }
                    j++;
                }
                if (isPrime)
                {
                    Console.Write(num2 + " ");
                }
                num2++;
            }
            Console.WriteLine();


            //WAP to check whether the user provided value is palindrome or not.
            Console.WriteLine("Enter a string:");
            string input = Console.ReadLine();
            string reversed = new string(input.Reverse().ToArray());
            if (input.Equals(reversed, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"\"{input}\" is a palindrome.");
            }
            else
            {
                Console.WriteLine($"\"{input}\" is not a palindrome.");
            }


            //WAP to declare an array of string type and insert your five friends name in array and display them.
            string[] friends = { "Basab", "Ujjwal", "Abishek", "Suyog", "Kunal" };
            Console.WriteLine("My friends are:");
            foreach (string friend in friends)
            {
                Console.WriteLine(friend);
            }


            //WAP to get the value from user and display them in lower and upper case.
            Console.WriteLine("Enter a string:");
            string userInput = Console.ReadLine();
            Console.WriteLine("Lower case: " + userInput.ToLower());
            Console.WriteLine("Upper case: " + userInput.ToUpper());
        }
    }
}
