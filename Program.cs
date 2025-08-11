using System;
using BankSystem.Controller;
using Views;

namespace BankSystem.App
{
    class Program
    {
        static void Main(string[] args)
        {
            var view = new BankView();
            var controller = new BankController(view);

            while (true)
            {
                view.DisplayMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter owner name: ");
                        string owner = Console.ReadLine();
                        controller.CreateAccount(owner);
                        break;
                    case "2":
                        Console.Write("Enter account number: ");
                        if (int.TryParse(Console.ReadLine(), out int depAcc))
                        {
                            Console.Write("Enter deposit amount: ");
                            if (double.TryParse(Console.ReadLine(), out double depAmount))
                                controller.Deposit(depAcc, depAmount);
                            else
                                Console.WriteLine("Invalid amount.");
                        }
                        else
                            Console.WriteLine("Invalid account number.");
                        break;
                    case "3":
                        Console.Write("Enter account number: ");
                        if (int.TryParse(Console.ReadLine(), out int withAcc))
                        {
                            Console.Write("Enter withdrawal amount: ");
                            if (double.TryParse(Console.ReadLine(), out double withAmount))
                                controller.Withdraw(withAcc, withAmount);
                            else
                                Console.WriteLine("Invalid amount.");
                        }
                        else
                            Console.WriteLine("Invalid account number.");
                        break;
                    case "4":
                        Console.Write("Enter source account number: ");
                        bool validFrom = int.TryParse(Console.ReadLine(), out int fromAcc);
                        Console.Write("Enter destination account number: ");
                        bool validTo = int.TryParse(Console.ReadLine(), out int toAcc);
                        Console.Write("Enter amount to transfer: ");
                        bool validAmount = double.TryParse(Console.ReadLine(), out double amount);

                        if (validFrom && validTo && validAmount)
                            controller.Transfer(fromAcc, toAcc, amount);
                        else
                            Console.WriteLine("Invalid input.");
                        break;
                    case "5":
                        Console.Write("Enter account number: ");
                        if (int.TryParse(Console.ReadLine(), out int showAcc))
                            controller.ShowAccount(showAcc);
                        else
                            Console.WriteLine("Invalid account number.");
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}
