namespace TumakovTasks1314.Tests;

[Collection("FileSystemTests")]
public class BankAccountFactoryTests : IDisposable
{
    private readonly string _transactionsFolder;

    public BankAccountFactoryTests()
    {
        string projectDirectory = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName
                                  ?? AppContext.BaseDirectory;
        _transactionsFolder = Path.Combine(projectDirectory, "Transactions");
    }

    public void Dispose()
    {
        if (Directory.Exists(_transactionsFolder))
        {
            Directory.Delete(_transactionsFolder, recursive: true);
        }
    }

    [Theory]
    [InlineData("Daniar", "Daniar")]
    [InlineData("  Daniar  ", "Daniar")]
    public void CreateAccount_OnlyOwnerName_CreatesAndRegistersAccountWithDefaults(string inputName, string expectedName)
    {
        var factory = new BankAccountFactory();

        uint accountNumber = factory.CreateAccount(inputName);
        BankAccount? account = factory.GetAccount(accountNumber);

        Assert.NotNull(account);
        Assert.Equal(accountNumber, account.AccountNumber);
        Assert.Equal(expectedName, account.OwnerName);
        Assert.Equal(0m, account.Balance);
        Assert.Equal(AccountType.Current, account.AccountType);
    }

    [Theory]
    [InlineData("Daniar", 0)]
    [InlineData("Daniar", 2500.75)]
    public void CreateAccount_OwnerAndBalance_CreatesAndRegistersAccountWithBalance(string ownerName, decimal initialBalance)
    {
        var factory = new BankAccountFactory();

        uint accountNumber = factory.CreateAccount(ownerName, initialBalance);
        BankAccount? account = factory.GetAccount(accountNumber);

        Assert.NotNull(account);
        Assert.Equal(ownerName, account.OwnerName);
        Assert.Equal(initialBalance, account.Balance);
        Assert.Equal(AccountType.Current, account.AccountType);
    }

    [Theory]
    [InlineData("Daniar", AccountType.Current)]
    [InlineData("Daniar", AccountType.Savings)]
    public void CreateAccount_OwnerAndAccountType_CreatesAndRegistersAccountWithType(string ownerName, AccountType accountType)
    {
        var factory = new BankAccountFactory();

        uint accountNumber = factory.CreateAccount(ownerName, accountType);
        BankAccount? account = factory.GetAccount(accountNumber);

        Assert.NotNull(account);
        Assert.Equal(ownerName, account.OwnerName);
        Assert.Equal(0m, account.Balance);
        Assert.Equal(accountType, account.AccountType);
    }

    [Theory]
    [InlineData("Daniar", 1000, AccountType.Savings)]
    [InlineData("Ivan", 0, AccountType.Current)]
    public void CreateAccount_AllParameters_CreatesAndRegistersAccountWithAllProperties(
        string ownerName, decimal initialBalance, AccountType accountType)
    {
        var factory = new BankAccountFactory();

        uint accountNumber = factory.CreateAccount(ownerName, initialBalance, accountType);
        BankAccount? account = factory.GetAccount(accountNumber);

        Assert.NotNull(account);
        Assert.Equal(ownerName, account.OwnerName);
        Assert.Equal(initialBalance, account.Balance);
        Assert.Equal(accountType, account.AccountType);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void CreateAccount_InvalidOwnerName_ThrowsArgumentException(string? invalidName)
    {
        var factory = new BankAccountFactory();

        Assert.Throws<ArgumentException>(() => factory.CreateAccount(invalidName!));
        Assert.Throws<ArgumentException>(() => factory.CreateAccount(invalidName!, 100m));
        Assert.Throws<ArgumentException>(() => factory.CreateAccount(invalidName!, AccountType.Savings));
        Assert.Throws<ArgumentException>(() => factory.CreateAccount(invalidName!, 100m, AccountType.Savings));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-500)]
    public void CreateAccount_NegativeBalance_ThrowsArgumentException(decimal negativeBalance)
    {
        var factory = new BankAccountFactory();

        Assert.Throws<ArgumentException>(() => factory.CreateAccount("Daniar", negativeBalance));
        Assert.Throws<ArgumentException>(() => factory.CreateAccount("Daniar", negativeBalance, AccountType.Savings));
    }

    [Fact]
    public void CreateAccount_MultipleAccounts_GeneratesUniqueNumbersAndStoresAll()
    {
        var factory = new BankAccountFactory();

        uint firstNumber = factory.CreateAccount("User1");
        uint secondNumber = factory.CreateAccount("User2");

        Assert.NotEqual(firstNumber, secondNumber);
        Assert.NotNull(factory.GetAccount(firstNumber));
        Assert.NotNull(factory.GetAccount(secondNumber));
    }

    [Theory]
    [InlineData(0u)]
    [InlineData(999999u)]
    public void GetAccount_NonExistentAccountNumber_ReturnsNull(uint nonExistentNumber)
    {
        var factory = new BankAccountFactory();

        BankAccount? account = factory.GetAccount(nonExistentNumber);

        Assert.Null(account);
    }

    [Fact]
    public void TryCloseAccount_ExistingAccount_RemovesAccountCreatesJsonFileAndReturnsTrue()
    {
        var factory = new BankAccountFactory();
        uint accountNumber = factory.CreateAccount("Daniar", 1000m);
        BankAccount? account = factory.GetAccount(accountNumber);
        account!.TryDeposit(200m);
        string expectedFilePath = Path.Combine(_transactionsFolder, $"Account_{accountNumber}_transactions.json");

        bool result = factory.TryCloseAccount(accountNumber);

        Assert.True(result);
        Assert.Null(factory.GetAccount(accountNumber));
        Assert.Equal(0, account.TransactionsCount);
        Assert.True(File.Exists(expectedFilePath));
    }

    [Fact]
    public void TryCloseAccount_CalledTwiceForSameAccount_SecondCallReturnsFalse()
    {
        var factory = new BankAccountFactory();
        uint accountNumber = factory.CreateAccount("Daniar", 500m);

        bool firstResult = factory.TryCloseAccount(accountNumber);
        bool secondResult = factory.TryCloseAccount(accountNumber);

        Assert.True(firstResult);
        Assert.False(secondResult);
    }

    [Theory]
    [InlineData(0u)]
    [InlineData(888888u)]
    public void TryCloseAccount_NonExistentAccount_ReturnsFalse(uint nonExistentNumber)
    {
        var factory = new BankAccountFactory();

        bool result = factory.TryCloseAccount(nonExistentNumber);

        Assert.False(result);
    }
}
