using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_06
{
    public class SavingsAccount : IAccount
    {
        public string AccountNumber{get; set; }
        private decimal balance;
        private decimal interestRate;
        public SavingsAccount(string accountNumber, decimal interestRate)
        {
            AccountNumber = accountNumber;
            this.interestRate = interestRate;
            balance = 0;
        }
        public void Deposit(decimal amount)
        {
            balance += amount;
            Console.WriteLine($"Deposited {amount:C} to Savings Account {AccountNumber}");
        }
        public void Withdraw(decimal amount)
        {
            if (amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"Withdrew {amount:C} from Savings Account {AccountNumber}");
            }
            else
            {
                Console.WriteLine("Insufficient funds in Savings Account.");
            }
        }
        public decimal CalculateInterest()
        {
            decimal interest = balance * interestRate / 100;
            Console.WriteLine($"Interest for Savings Account {AccountNumber}: {interest:C}");
            return interest;
        }
        public void ViewBalance()
        {
            Console.WriteLine($"Savings Account {AccountNumber} Balance: {balance:C}");
        }
    }
}
