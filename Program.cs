using MultiCurrencyWallet.Models;

Console.WriteLine("=== Multi-Currency Wallet ===");
Console.Write("Enter owner name: ");
string ownerName = Console.ReadLine() ?? "";

Console.Write("Enter currency (e.g. PLN, EUR, USD): ");
string currency = Console.ReadLine() ?? "";

var account = new WalletAccount(ownerName, currency);
Console.WriteLine($"\nAccount created for {account.OwnerName} ({account.Currency})!\n");

while (true)
{
    Console.WriteLine($"---Balance: {account.Balance} {account.Currency} ---");
    Console.WriteLine("1. Deposit");
    Console.WriteLine("2. Withdraw");
    Console.WriteLine("3. Transaction History");
    Console.WriteLine("0. Exit");
    Console.Write("Choose option: ");

    string choice = Console.ReadLine() ?? "";

    if (choice == "0")
    {
        Console.WriteLine("Goodbye!");
        break;
    }

    try
    {
        switch (choice)
        {
            case "1":
                if (TryReadAmount("Enter deposit amount: ", out decimal depositAmount))
                {
                    account.Deposit(depositAmount);
                    Console.WriteLine("Deposit successful!\n");
                }
                break;

            case "2":
                if (TryReadAmount("Enter withdrawal amount: ", out decimal withdrawAmount))
                {
                    account.Withdraw(withdrawAmount);
                    Console.WriteLine("Withdrawal Successful\n");
                }
                break;

            case "3":
                Console.WriteLine("\n--- Transaction History ");
                if (account.Transactions.Count == 0)
                {
                    Console.WriteLine("No transactions yet.");
                }
                else
                {
                    foreach (var tx in account.Transactions)
                    {
                        Console.WriteLine($"[{tx.Timestamp:HH:mm:ss}] {tx.Type}: {tx.Amount} {tx.Currency}");
                    }
                }
                Console.WriteLine("\nPress any key to return to menu...");
                Console.ReadKey();
                Console.WriteLine();
                break;

            default:
                Console.WriteLine("Invalid option. Try again.\n");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}\n");
    }
}

static bool TryReadAmount(string prompt, out decimal amount)
{
    Console.Write(prompt);
    if (!decimal.TryParse(Console.ReadLine(), out amount))
    {
        Console.WriteLine("Invalid amount format.\n");
        return false;
    }

    return true;
}