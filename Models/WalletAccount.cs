namespace MultiCurrencyWallet.Models;

public class WalletAccount
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string OwnerName { get; init; } 
    public string Currency { get; init; } 
    public decimal Balance { get; private set; }

    private readonly List<Transaction> _transactions = new();
    public IReadOnlyList<Transaction> Transactions => _transactions;

    public WalletAccount(string ownerName, string currency)
    {
        if (string.IsNullOrWhiteSpace(ownerName))
        {
            throw new ArgumentException("Owner name cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException("Currency cannot be empty.");
        }

        OwnerName = ownerName;
        Currency = currency.ToUpper();
        Balance = 0m;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Deposit amount must be positive.");
        }

        Balance += amount;

        _transactions.Add(new Transaction
        {
            Amount = amount,
            Currency = Currency,
            Type = TransactionType.Deposit
        });
    }
    
    public void Withdraw(decimal amount)
    {
        if (amount <=0)
        {
            throw new ArgumentException("Withdrawal amount must be positive");
        }
        
        if (amount > Balance)
        {
            throw new InvalidOperationException("Insufficient funds.");
        }

        Balance -= amount;

        _transactions.Add(new Transaction
        {
            Amount = amount,
            Currency = Currency,
            Type = TransactionType.Withdrawal
        });
    }
}