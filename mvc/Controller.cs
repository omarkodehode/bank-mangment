using System.Collections.Generic;
using System.Linq;
using Model;
using Views;

namespace BankSystem.Controller
{
    public class BankController
    {
        private readonly List<Account> accounts = new();
        private readonly BankView view;
        private int nextAccountNumber = 1000;

        public BankController(BankView view)
        {
            this.view = view;
        }

        public void CreateAccount(string owner)
        {
            var account = new Account(nextAccountNumber++, owner);
            accounts.Add(account);
            view.DisplayMessage($"Account created successfully! Account Number: {account.AccountNumber}");
        }

        public void Deposit(int accNum, double amount)
        {
            var acc = accounts.FirstOrDefault(a => a.AccountNumber == accNum);
            if (acc == null)
            {
                view.DisplayMessage("Account not found.");
                return;
            }
            if (acc.Deposit(amount))
                view.DisplayMessage("Deposit successful.");
            else
                view.DisplayMessage("Invalid amount.");
        }

        public void Withdraw(int accNum, double amount)
        {
            var acc = accounts.FirstOrDefault(a => a.AccountNumber == accNum);
            if (acc == null)
            {
                view.DisplayMessage("Account not found.");
                return;
            }
            if (acc.Withdraw(amount))
                view.DisplayMessage("Withdrawal successful.");
            else
                view.DisplayMessage("Invalid amount or insufficient balance.");
        }

        public void Transfer(int fromAccNum, int toAccNum, double amount)
        {
            var fromAcc = accounts.FirstOrDefault(a => a.AccountNumber == fromAccNum);
            var toAcc = accounts.FirstOrDefault(a => a.AccountNumber == toAccNum);
            if (fromAcc == null || toAcc == null)
            {
                view.DisplayMessage("One or both accounts not found.");
                return;
            }
            if (amount <= 0 || fromAcc.Balance < amount)
            {
                view.DisplayMessage("Invalid amount or insufficient balance.");
                return;
            }
            fromAcc.Withdraw(amount);
            toAcc.Deposit(amount);
            view.DisplayMessage("Transfer completed successfully.");
        }

        public void ShowAccount(int accNum)
        {
            var acc = accounts.FirstOrDefault(a => a.AccountNumber == accNum);
            if (acc == null)
            {
                view.DisplayMessage("Account not found.");
                return;
            }
            view.DisplayAccount(acc);
        }
    }
}
