namespace MiniBankingSystem.Accounts;

public class CurrentAccount : BankAccount
{
    public decimal OverdraftLimit { get; private set; }

    public CurrentAccount(
        string accountNumber,
        string owner,
        decimal initialBalance,
        decimal overdraftLimit)
        : base(accountNumber, owner, initialBalance)
    {
        if (overdraftLimit < 0)
            throw new ArgumentException(
                "Overdraft limit cannot be negative.");

        OverdraftLimit = overdraftLimit;
    }

    public override void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException(
                "Withdrawal amount must be positive.");

        if (amount > Balance + OverdraftLimit)
            throw new InvalidOperationException(
                "Overdraft limit exceeded.");

        DeductBalance(amount);

        Console.WriteLine(
            $"Successfully withdrawn {amount:C} from current account.");
    }
}