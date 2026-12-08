using MiniBankingSystem.Interfaces;
using MiniBankingSystem.Models;

namespace MiniBankingSystem.Accounts;

public abstract class BankAccount : IBankAccount
{
    private decimal _balance;

    private readonly List<Transaction> _transactions = new();

    public string AccountNumber { get; private set; }

    public string Owner { get; private set; }

    public decimal Balance => _balance;

    protected BankAccount(
        string accountNumber,
        string owner,
        decimal initialBalance)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
            throw new ArgumentException("Account number is required.");

        if (string.IsNullOrWhiteSpace(owner))
            throw new ArgumentException("Owner name is required.");

        if (initialBalance < 0)
            throw new ArgumentException("Initial balance cannot be negative.");

        AccountNumber = accountNumber;
        Owner = owner;
        _balance = initialBalance;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Deposit amount must be positive.");

        _balance += amount;

        AddTransaction("Deposit", amount);

        Console.WriteLine($"Successfully deposited {amount:C}.");
    }

    public abstract void Withdraw(decimal amount);

    protected void DeductBalance(decimal amount)
    {
        _balance -= amount;

        AddTransaction("Withdrawal", amount);
    }

    protected void AddTransaction(string type, decimal amount)
    {
        _transactions.Add(
            new Transaction(
                type,
                amount,
                _balance,
                DateTime.Now
            )
        );
    }

    public void DisplayBalance()
    {
        Console.WriteLine($"Account: {AccountNumber}");
        Console.WriteLine($"Owner: {Owner}");
        Console.WriteLine($"Balance: {_balance:C}");
    }

    public IReadOnlyList<Transaction> GetTransactions()
    {
        return _transactions.AsReadOnly();
    }

    internal void RestoreTransactions(
    IEnumerable<Transaction> transactions)
{
    _transactions.Clear();
    _transactions.AddRange(transactions);
}
}