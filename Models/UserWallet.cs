namespace MultiCurrencyWallet.Models;

public class UserWallet
{
    public string OwnerName { get; }
    private readonly Dictionary<string, WalletAccount> _accounts = new(StringComparer.OrdinalIgnoreCase);
    public IReadOnlyDictionary<string, WalletAccount> Accounts => _accounts;
    public UserWallet(string ownerName)
    {
        if (string.IsNullOrWhiteSpace(ownerName))
        {
            throw new ArgumentException("Owner name cannot be empty.");
        }
        
        OwnerName = ownerName;
    }    
}