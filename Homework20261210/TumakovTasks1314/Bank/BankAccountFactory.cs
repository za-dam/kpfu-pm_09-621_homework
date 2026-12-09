namespace TumakovTasks1314;

public class BankAccountFactory
{
    private readonly Dictionary<uint, BankAccount> _accounts = new();

    private uint RegisterAccount(BankAccount account)
    {
        _accounts.Add(account.AccountNumber, account);
        return account.AccountNumber;
    }

    public uint CreateAccount(string ownerName)
        => RegisterAccount(new BankAccount(ownerName));

    public uint CreateAccount(string ownerName, decimal initialBalance)
        => RegisterAccount(new BankAccount(ownerName, initialBalance));

    public uint CreateAccount(string ownerName, AccountType accountType)
        => RegisterAccount(new BankAccount(ownerName, accountType));

    public uint CreateAccount(string ownerName, decimal initialBalance, AccountType accountType)
        => RegisterAccount(new BankAccount(ownerName, initialBalance, accountType));

    public bool TryCloseAccount(uint accountNumber)
    {
        if (_accounts.Remove(accountNumber, out var account))
        {
            account.Dispose();
            return true;
        }

        return false;
    }

    public BankAccount? GetAccount(uint accountNumber)
    {
        _accounts.TryGetValue(accountNumber, out var account);
        return account;
    }
}