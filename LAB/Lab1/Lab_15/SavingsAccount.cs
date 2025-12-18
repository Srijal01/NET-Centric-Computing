using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_15
{
    public class SavingsAccount : BankAccount
    {
        public SavingsAccount(decimal initialBalance) : base(initialBalance) { }
        public override void Withdraw(decimal amount)
        {
            if (balance - amount < 100)
            {
                Console.WriteLine($"Withdraw: ${amount}");
                Console.WriteLine("Withdrawal denied! Minimum balance of $100 must be maintained.");
            }
            else
            {
                base.Withdraw(amount);
            }
        }
    }
}
