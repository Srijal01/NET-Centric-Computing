using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Write a C# program to create a class known as "BankAccount" with methods called deposit() and withdraw(). 
            Create a subclass called SavingsAccount that overrides the withdraw() method to prevent withdrawals if the 
            account balance falls below one hundred.*/
            SavingsAccount myAccount = new SavingsAccount(500);
            myAccount.DisplayBalance();
            myAccount.Withdraw(200);
            myAccount.DisplayBalance();
            myAccount.Withdraw(250);
            myAccount.DisplayBalance();
            myAccount.Deposit(100);
            myAccount.Withdraw(250);
            myAccount.DisplayBalance();
        }
    }
}
