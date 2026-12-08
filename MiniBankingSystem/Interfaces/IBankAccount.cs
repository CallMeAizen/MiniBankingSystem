using MiniBankingSystem.Models;

namespace MiniBankingSystem.Interfaces;

public interface IBankAccount
{
    string AccountNumber { get; }
    string Owner { get; }
    decimal Balance { get; }

    void Deposit(decimal amount);

    void Withdraw(decimal amount);

    void DisplayBalance();

    IReadOnlyList<Transaction> GetTransactions();
}