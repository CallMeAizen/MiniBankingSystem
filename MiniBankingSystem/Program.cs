
using MiniBankingSystem.Accounts;
using MiniBankingSystem.Interfaces;
using MiniBankingSystem.Services;
using MiniBankingSystem.Storage;

using System;
using System.IO;

class Program
{
    static void Main()
    {
       string filePath = Path.Combine(
    Directory.GetCurrentDirectory(),
    "Data",
    "accounts.json"
);

        JsonBankStorage storage = new JsonBankStorage(filePath);
        Console.WriteLine(
    $"JSON File Location: {filePath}"
);
        BankingService bank = new BankingService(storage);

        bool running = true;

        while (running)
        {
            DisplayMenu();

            Console.Write("Select an option: ");
            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        CreateAccount(bank);
                        break;

                    case "2":
                        DepositMoney(bank);
                        break;

                    case "3":
                        WithdrawMoney(bank);
                        break;

                    case "4":
                        CheckBalance(bank);
                        break;

                    case "5":
                        DisplayTransactions(bank);
                        break;

                    case "6":
                        DisplayAllAccounts(bank);
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine(
                            "Thank you for using Mini Banking System!"
                        );
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            if (running)
            {
                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("\n==============================");
        Console.WriteLine("     MINI BANKING SYSTEM");
        Console.WriteLine("==============================");
        Console.WriteLine("1. Create Account");
        Console.WriteLine("2. Deposit Money");
        Console.WriteLine("3. Withdraw Money");
        Console.WriteLine("4. Check Balance");
        Console.WriteLine("5. Transaction History");
        Console.WriteLine("6. List All Accounts");
        Console.WriteLine("0. Exit");
        Console.WriteLine("==============================");
    }

    static void CreateAccount(BankingService bank)
    {
        Console.WriteLine("\n1. Savings Account");
        Console.WriteLine("2. Current Account");

        Console.Write("Choose account type: ");
        string? type = Console.ReadLine();

        if (type != "1" && type != "2")
        {
            Console.WriteLine("Invalid account type.");
            return;
        }

        string accountNumber =
            ReadRequiredText("Account number: ");

        string owner =
            ReadRequiredText("Owner name: ");

        decimal initialBalance =
            ReadDecimal("Initial balance: ", allowZero: true);

        IBankAccount account;

        if (type == "1")
        {
            decimal interestRate =
                ReadDecimal("Interest rate (%): ", allowZero: true);

            account = new SavingsAccount(
                accountNumber,
                owner,
                initialBalance,
                interestRate
            );
        }
        else
        {
            decimal overdraftLimit =
                ReadDecimal("Overdraft limit: ", allowZero: true);

            account = new CurrentAccount(
                accountNumber,
                owner,
                initialBalance,
                overdraftLimit
            );
        }

        bank.CreateAccount(account);

        Console.WriteLine("Account created successfully!");
    }

    static void DepositMoney(BankingService bank)
    {
        string accountNumber =
            ReadRequiredText("Enter account number: ");

        decimal amount =
            ReadDecimal("Deposit amount: ");

        bank.Deposit(accountNumber, amount);
    }

    static void WithdrawMoney(BankingService bank)
    {
        string accountNumber =
            ReadRequiredText("Enter account number: ");

        decimal amount =
            ReadDecimal("Withdrawal amount: ");

        bank.Withdraw(accountNumber, amount);
    }

    static void CheckBalance(BankingService bank)
    {
        string accountNumber =
            ReadRequiredText("Enter account number: ");

        IBankAccount? account =
            bank.FindAccount(accountNumber);

        if (account == null)
        {
            Console.WriteLine("Account not found.");
            return;
        }

        account.DisplayBalance();
    }

    static void DisplayTransactions(BankingService bank)
    {
        string accountNumber =
            ReadRequiredText("Enter account number: ");

        IBankAccount? account =
            bank.FindAccount(accountNumber);

        if (account == null)
        {
            Console.WriteLine("Account not found.");
            return;
        }

        var transactions = account.GetTransactions();

        if (transactions.Count == 0)
        {
            Console.WriteLine("No transactions found.");
            return;
        }

        Console.WriteLine("\nTRANSACTION HISTORY");
        Console.WriteLine("------------------------------");

        foreach (var transaction in transactions)
        {
            Console.WriteLine($"Type: {transaction.Type}");
            Console.WriteLine($"Amount: {transaction.Amount:C}");
            Console.WriteLine($"Balance: {transaction.BalanceAfter:C}");
            Console.WriteLine($"Date: {transaction.Date:g}");
            Console.WriteLine("------------------------------");
        }
    }

    static void DisplayAllAccounts(BankingService bank)
    {
        if (bank.Accounts.Count == 0)
        {
            Console.WriteLine("No accounts found.");
            return;
        }

        Console.WriteLine("\nALL BANK ACCOUNTS");
        Console.WriteLine("------------------------------");

        foreach (IBankAccount account in bank.Accounts)
        {
            account.DisplayBalance();
            Console.WriteLine("------------------------------");
        }
    }

    static string ReadRequiredText(string message)
    {
        while (true)
        {
            Console.Write(message);

            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine("This field is required.");
        }
    }

    static decimal ReadDecimal(
        string message,
        bool allowZero = false)
    {
        while (true)
        {
            Console.Write(message);

            string? input = Console.ReadLine();

            if (decimal.TryParse(input, out decimal value))
            {
                if (allowZero ? value >= 0 : value > 0)
                    return value;
            }

            Console.WriteLine(
                allowZero
                    ? "Enter a valid non-negative number."
                    : "Enter a valid positive number."
            );
        }
    }
}
