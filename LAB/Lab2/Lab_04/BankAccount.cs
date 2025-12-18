using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_04
{
    public sealed class BankAccount
    {
        public string AccountHolder;
        public string AccountNumber;
        public double Balance;
        public BankAccount(string accountHolder, string accountNumber, double initialBalance)
        {
            AccountHolder = accountHolder;
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }
        public void Deposit(double amount)
        {
            if (amount > 0)
                Balance += amount;
        }
        public bool Withdraw(double amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }
        public double GetBalance()
        {
            return Balance;
        }
    }
}
