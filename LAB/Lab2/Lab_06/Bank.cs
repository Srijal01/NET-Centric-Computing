using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_06
{
    public class Bank
    {
        private List<IAccount> accounts;
        public Bank()
        {
            accounts = new List<IAccount>();
        }
        public void AddAccount(IAccount account)
        {
            accounts.Add(account);
            Console.WriteLine($"Account {account.AccountNumber} added to the bank.");
        }
        public void ShowAllBalances()
        {
            Console.WriteLine("\n--- All Account Balances ---");
            foreach (var account in accounts)
            {
                account.ViewBalance();
            }
        }
        public void CalculateAllInterest()
        {
            Console.WriteLine("\n--- Calculating Interest for All Accounts ---");
            foreach (var account in accounts)
            {
                account.CalculateInterest();
            }
        }
    }
}
