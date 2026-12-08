
using System.Text.Json;
using MiniBankingSystem.Accounts;
using MiniBankingSystem.Interfaces;
using MiniBankingSystem.Models;

namespace MiniBankingSystem.Storage;

public class JsonBankStorage
{
    private readonly string _filePath;

    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public JsonBankStorage(string filePath)
    {
        _filePath = filePath;

        string? directory = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (!File.Exists(_filePath))
        {
            File.WriteAllText(_filePath, "[]");
        }
    }

    public void Save(List<IBankAccount> accounts)
    {
        List<AccountData> data = new();

        foreach (IBankAccount account in accounts)
        {
            AccountData accountData = new()
            {
                AccountNumber = account.AccountNumber,
                Owner = account.Owner,
                Balance = account.Balance,
                Transactions = account.GetTransactions().ToList()
            };

            if (account is SavingsAccount savings)
            {
                accountData.AccountType = "Savings";
                accountData.InterestRate = savings.InterestRate;
            }
            else if (account is CurrentAccount current)
            {
                accountData.AccountType = "Current";
                accountData.OverdraftLimit = current.OverdraftLimit;
            }
            else
            {
                throw new NotSupportedException(
                    "Unsupported account type."
                );
            }

            data.Add(accountData);
        }

        string json = JsonSerializer.Serialize(data, _options);

        File.WriteAllText(_filePath, json);
    }

    public List<IBankAccount> Load()
    {
        if (!File.Exists(_filePath))
            return new List<IBankAccount>();

        string json = File.ReadAllText(_filePath);

        List<AccountData> data =
            JsonSerializer.Deserialize<List<AccountData>>(
                json, _options
            ) ?? new List<AccountData>();

        List<IBankAccount> accounts = new();

        foreach (AccountData item in data)
        {
            BankAccount account;

            switch (item.AccountType)
            {
                case "Savings":
                    account = new SavingsAccount(
                        item.AccountNumber,
                        item.Owner,
                        item.Balance,
                        item.InterestRate
                    );
                    break;

                case "Current":
                    account = new CurrentAccount(
                        item.AccountNumber,
                        item.Owner,
                        item.Balance,
                        item.OverdraftLimit
                    );
                    break;

                default:
                    throw new InvalidOperationException(
                        $"Unknown account type: {item.AccountType}"
                    );
            }

            account.RestoreTransactions(
                item.Transactions ?? new List<Transaction>()
            );

            accounts.Add(account);
        }

        return accounts;
    }
}
