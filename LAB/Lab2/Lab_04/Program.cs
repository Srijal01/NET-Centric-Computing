using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Create a class BankAccount with some basic properties.Make it a sealed class so it cannot be inherited.Try to inherit from it and 
             observe the error.*/
            BankAccount account = new BankAccount("John Doe", "123456789", 1000.0);
            Console.WriteLine("Initial Balance: $" + account.GetBalance());
            account.Deposit(500.0);
            Console.WriteLine("After Deposit: $" + account.GetBalance());
            if (account.Withdraw(300.0))
            {
                Console.WriteLine("After Withdrawal: $" + account.GetBalance());
            }
            else
            {
                Console.WriteLine("Withdrawal failed due to insufficient funds.");
            }
            // Uncommenting the next line will result in a compile-time error:
            SavingsAccount sa = new SavingsAccount("Jane Doe", "987654321", 1500.0);
        }
    }
}
