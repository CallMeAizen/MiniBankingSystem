
using MiniBankingSystem.Interfaces;
using MiniBankingSystem.Storage;

namespace MiniBankingSystem.Services;

public class BankingService
{
    private readonly List<IBankAccount> _accounts;
    private readonly JsonBankStorage _storage;

    public IReadOnlyList<IBankAccount> Accounts =>
        _accounts.AsReadOnly();

    public BankingService(JsonBankStorage storage)
    {
        _storage = storage;
        _accounts = _storage.Load();
    }

    public void CreateAccount(IBankAccount account)
    {
        if (_accounts.Any(a =>
            a.AccountNumber == account.AccountNumber))
        {
            throw new InvalidOperationException(
                "Account number already exists."
            );
        }

        _accounts.Add(account);

        SaveChanges();

        Console.WriteLine("Account created and saved!");
    }

    public IBankAccount? FindAccount(string accountNumber)
    {
        return _accounts.FirstOrDefault(
            a => a.AccountNumber == accountNumber
        );
    }

    public void Deposit(string accountNumber, decimal amount)
    {
        IBankAccount account = GetRequiredAccount(accountNumber);

        account.Deposit(amount);

        SaveChanges();
    }

    public void Withdraw(string accountNumber, decimal amount)
    {
        IBankAccount account = GetRequiredAccount(accountNumber);

        account.Withdraw(amount);

        SaveChanges();
    }

    public void SaveChanges()
    {
        _storage.Save(_accounts);
    }

    private IBankAccount GetRequiredAccount(string accountNumber)
    {
        return FindAccount(accountNumber)
            ?? throw new InvalidOperationException(
                "Account not found."
            );
    }
}
