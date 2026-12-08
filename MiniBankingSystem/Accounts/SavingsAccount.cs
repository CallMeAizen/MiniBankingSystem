namespace MiniBankingSystem.Accounts;

public class SavingsAccount : BankAccount
{
    public decimal InterestRate { get; private set; }

    public SavingsAccount(
        string accountNumber,
        string owner,
        decimal initialBalance,
        decimal interestRate)
        : base(accountNumber, owner, initialBalance)
    {
        if (interestRate < 0)
            throw new ArgumentException(
                "Interest rate cannot be negative.");

        InterestRate = interestRate;
    }

    public override void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException(
                "Withdrawal amount must be positive.");

        if (amount > Balance)
            throw new InvalidOperationException(
                "Insufficient balance.");

        DeductBalance(amount);

        Console.WriteLine(
            $"Successfully withdrawn {amount:C} from savings account.");
    }

    public void ApplyInterest()
    {
        decimal interest = Balance * InterestRate / 100;

        if (interest <= 0)
            return;

        Deposit(interest);

        Console.WriteLine($"Interest applied: {interest:C}");
    }
}