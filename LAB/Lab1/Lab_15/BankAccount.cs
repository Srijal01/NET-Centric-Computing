using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_15
{
    public class BankAccount
    {
        protected decimal balance;
        public BankAccount(decimal initialBalance)
        {
            balance = initialBalance;
        }
        public void Deposit(decimal amount)
        {
            balance += amount;
            Console.WriteLine("Deposited: $" + amount);
        }
        public virtual void Withdraw(decimal amount)
        {
            balance -= amount;
            Console.WriteLine("Withdrawn: $" + amount);
        }
        public void DisplayBalance()
        {
            Console.WriteLine("Current Balance: $" + balance);
        }
    }
}
