using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Write a C# programming to create a banking system with three classes - Bank, Account, SavingsAccount, and CurrentAccount. The bank
             * should have a list of accounts and methods for adding them. Accounts should be an interface with methods to deposit, withdraw, 
             * calculate interest, and view balances. SavingsAccount and CurrentAccount should implement the Account interface and have their 
             * own unique methods.*/
            Bank bank = new Bank();
            SavingsAccount savings = new SavingsAccount("SA001", 5.0m);
            CurrentAccount current = new CurrentAccount("CA001", 500);
            bank.AddAccount(savings);
            bank.AddAccount(current);
            savings.Deposit(1000);
            savings.Withdraw(200);
            current.Deposit(500);
            current.Withdraw(800); // Within overdraft
            bank.ShowAllBalances();
            bank.CalculateAllInterest();
        }
    }
}
