using System;
using Model;

namespace Views
{
    public class BankView
    {
        public void DisplayAccount(Account account)
        {
            Console.WriteLine($"Account #{account.AccountNumber}, Owner: {account.OwnerName}, Balance: {account.Balance:C}");
        }

        public void DisplayMessage(string message)
        {
            Console.WriteLine(message);
        }

        public void DisplayMenu()
        {
            Console.WriteLine("\n--- Bank System Menu ---");
            Console.WriteLine("1. Create Account");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Transfer");
            Console.WriteLine("5. Show Account");
            Console.WriteLine("6. Exit");
            Console.Write("Choose an option: ");
        }
    }
}
