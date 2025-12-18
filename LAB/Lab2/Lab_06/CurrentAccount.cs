using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_06
{
    public class CurrentAccount : IAccount
    {
        public string AccountNumber {get; set;}
        private decimal balance;
        private decimal overdraftLimit;
        public CurrentAccount(string accountNumber, decimal overdraftLimit)
        {
            AccountNumber = accountNumber;
            this.overdraftLimit = overdraftLimit;
            balance = 0;
        }
        public void Deposit(decimal amount)
        {
            balance += amount;
            Console.WriteLine($"Deposited {amount:C} to Current Account {AccountNumber}");
        }
        public void Withdraw(decimal amount)
        {
            if (amount <= balance + overdraftLimit)
            {
                balance -= amount;
                Console.WriteLine($"Withdrew {amount:C} from Current Account {AccountNumber}");
            }
            else
            {
                Console.WriteLine("Overdraft limit exceeded.");
            }
        }
        public decimal CalculateInterest()
        {
            Console.WriteLine("No interest for Current Account.");
            return 0;
        }
        public void ViewBalance()
        {
            Console.WriteLine($"Current Account {AccountNumber} Balance: {balance:C}");
        }
    }
}
