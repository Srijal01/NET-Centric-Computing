using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_04
{
    // ❌ This code will not compile because BankAccount is sealed
    public class SavingsAccount : BankAccount
    {
        public SavingsAccount(string accountHolder, string accountNumber, double initialBalance)
            : base(accountHolder, accountNumber, initialBalance)
        {
        }
        public void AddInterest()
        {
            Deposit(GetBalance() * 0.05); // Adds 5% interest
        }
    }

}
