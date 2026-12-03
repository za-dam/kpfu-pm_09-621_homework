namespace BankLibrary;

public class BankAccountFactory
{
    private readonly Dictionary<uint, BankAccount> _accounts = new();

    private uint RegisterAccount(BankAccount account)
    {
        _accounts.Add(account.AccountNumber, account);
        return account.AccountNumber;
    }

    public uint CreateAccount() => RegisterAccount(new BankAccount());

    public uint CreateAccount(decimal initialBalance) => RegisterAccount(new BankAccount(initialBalance));

    public uint CreateAccount(AccountType accountType) => RegisterAccount(new BankAccount(accountType));

    public uint CreateAccount(decimal initialBalance, AccountType accountType) 
        => RegisterAccount(new BankAccount(initialBalance, accountType));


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
