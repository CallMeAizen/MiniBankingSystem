namespace MiniBankingSystem.Models;

public record Transaction(
    string Type,
    decimal Amount,
    decimal BalanceAfter,
    DateTime Date
);