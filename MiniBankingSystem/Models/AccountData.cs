
namespace MiniBankingSystem.Models;

public class AccountData
{
    public string AccountType { get; set; } = "";

    public string AccountNumber { get; set; } = "";

    public string Owner { get; set; } = "";

    public decimal Balance { get; set; }

    public decimal InterestRate { get; set; }

    public decimal OverdraftLimit { get; set; }

    public List<Transaction> Transactions { get; set; } = new();
}
