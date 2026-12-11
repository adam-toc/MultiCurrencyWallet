namespace MultiCurrencyWallet.Models;
public class Transaction
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public decimal Amount { get; init; }
    public required string Currency { get; init; }
    public required TransactionType Type { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
}