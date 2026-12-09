using System.Text.Json;
using System.Diagnostics;
using System.Reflection;

namespace TumakovTasks1314.Tests;

[Collection("FileSystemTests")]
public class BankAccountTests : IDisposable
{
    private readonly string _transactionsFolder;

    public BankAccountTests()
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
    public void Constructor_OnlyOwnerName_SetsDefaultValuesAndTrimsName(string inputName, string expectedName)
    {
        var account = new BankAccount(inputName);

        Assert.Equal(expectedName, account.OwnerName);
        Assert.Equal(0m, account.Balance);
        Assert.Equal(AccountType.Current, account.AccountType);
        Assert.Equal(0, account.TransactionsCount);
        Assert.True(account.AccountNumber > 0);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1500.50)]
    [InlineData(999999.99)]
    public void Constructor_OwnerAndBalance_SetsCorrectBalance(decimal initialBalance)
    {
        var account = new BankAccount("Daniar", initialBalance);

        Assert.Equal("Daniar", account.OwnerName);
        Assert.Equal(initialBalance, account.Balance);
        Assert.Equal(AccountType.Current, account.AccountType);
    }

    [Theory]
    [InlineData(AccountType.Current)]
    [InlineData(AccountType.Savings)]
    public void Constructor_OwnerAndAccountType_SetsCorrectType(AccountType accountType)
    {
        var account = new BankAccount("Daniar", accountType);

        Assert.Equal("Daniar", account.OwnerName);
        Assert.Equal(0m, account.Balance);
        Assert.Equal(accountType, account.AccountType);
    }

    [Theory]
    [InlineData("Daniar", 5000, AccountType.Savings)]
    [InlineData("  Ivan  ", 0, AccountType.Current)]
    public void Constructor_AllParameters_SetsAllProperties(string ownerName, decimal balance, AccountType accountType)
    {
        var account = new BankAccount(ownerName, balance, accountType);

        Assert.Equal(ownerName.Trim(), account.OwnerName);
        Assert.Equal(balance, account.Balance);
        Assert.Equal(accountType, account.AccountType);
    }

    [Fact]
    public void Constructor_TwoAccountsCreated_GeneratesUniqueSequentialNumbers()
    {
        var first = new BankAccount("User1");
        var second = new BankAccount("User2");

        Assert.Equal(first.AccountNumber + 1, second.AccountNumber);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_InvalidOwnerName_ThrowsArgumentException(string? invalidName)
    {
        Assert.Throws<ArgumentException>(() => new BankAccount(invalidName!));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-100)]
    [InlineData(-50000)]
    public void Constructor_NegativeBalance_ThrowsArgumentException(decimal negativeBalance)
    {
        Assert.Throws<ArgumentException>(() => new BankAccount("Daniar", negativeBalance));
    }

    [Theory]
    [InlineData("New Name", "New Name")]
    [InlineData("  New Name  ", "New Name")]
    public void ChangeOwner_ValidName_UpdatesAndTrimsOwnerName(string newName, string expectedName)
    {
        var account = new BankAccount("Old Name");

        account.ChangeOwner(newName);

        Assert.Equal(expectedName, account.OwnerName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void ChangeOwner_InvalidName_ThrowsArgumentException(string? invalidName)
    {
        var account = new BankAccount("Valid Name");

        Assert.Throws<ArgumentException>(() => account.ChangeOwner(invalidName!));
    }

    [Theory]
    [InlineData(0, 250)]
    [InlineData(1, -100)]
    public void Indexer_ValidIndex_ReturnsExpectedTransaction(int index, decimal expectedAmount)
    {
        var account = new BankAccount("Daniar", 1000m);
        account.TryDeposit(250m);
        account.TryWithdraw(100m);

        BankTransaction tx = account[index];

        Assert.Equal(expectedAmount, tx.Amount);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(5)]
    public void Indexer_OutOfRangeIndex_ThrowsIndexOutOfRangeException(int invalidIndex)
    {
        var account = new BankAccount("Daniar", 1000m);

        Assert.Throws<IndexOutOfRangeException>(() => _ = account[invalidIndex]);
    }

    [Theory]
    [InlineData(100, 50.25, 150.25)]
    [InlineData(0, 1000, 1000)]
    [InlineData(500, 0.01, 500.01)]
    public void TryDeposit_PositiveAmount_IncreasesBalanceAddsTransactionAndReturnsTrue(
        decimal initialBalance, decimal depositAmount, decimal expectedBalance)
    {
        var account = new BankAccount("Daniar", initialBalance);

        bool result = account.TryDeposit(depositAmount);

        Assert.True(result);
        Assert.Equal(expectedBalance, account.Balance);
        Assert.Equal(1, account.TransactionsCount);
        Assert.Equal(depositAmount, account[0].Amount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(-0.01)]
    public void TryDeposit_ZeroOrNegativeAmount_ReturnsFalseAndDoesNotChangeState(decimal amount)
    {
        var account = new BankAccount("Daniar", 100m);

        bool result = account.TryDeposit(amount);

        Assert.False(result);
        Assert.Equal(100m, account.Balance);
        Assert.Equal(0, account.TransactionsCount);
    }

    [Theory]
    [InlineData(500, 200, 300)]
    [InlineData(500, 500, 0)]
    [InlineData(100.50, 0.50, 100)]
    public void TryWithdraw_ValidAmount_DecreasesBalanceAndReturnsTrue(
        decimal initialBalance, decimal withdrawAmount, decimal expectedBalance)
    {
        var account = new BankAccount("Daniar", initialBalance);

        bool result = account.TryWithdraw(withdrawAmount);

        Assert.True(result);
        Assert.Equal(expectedBalance, account.Balance);
        Assert.Equal(1, account.TransactionsCount);
        Assert.Equal(-withdrawAmount, account[0].Amount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    [InlineData(500.01)]
    [InlineData(1000)]
    public void TryWithdraw_InvalidOrInsufficientAmount_ReturnsFalseAndKeepsBalance(decimal amount)
    {
        var account = new BankAccount("Daniar", 500m);

        bool result = account.TryWithdraw(amount);

        Assert.False(result);
        Assert.Equal(500m, account.Balance);
        Assert.Equal(0, account.TransactionsCount);
    }

    [Theory]
    [InlineData(1000, 200, 300, 700, 500)]
    [InlineData(500, 0, 500, 0, 500)]
    public void TryMoneyTransfer_ValidTransfer_MovesMoneyAndRecordsTransactionsOnBothAccounts(
        decimal sourceInitial, decimal targetInitial, decimal transferAmount,
        decimal expectedSourceBalance, decimal expectedTargetBalance)
    {
        var source = new BankAccount("Sender", sourceInitial);
        var target = new BankAccount("Receiver", targetInitial);

        bool result = target.TryMoneyTransfer(source, transferAmount);

        Assert.True(result);
        Assert.Equal(expectedSourceBalance, source.Balance);
        Assert.Equal(expectedTargetBalance, target.Balance);
        Assert.Equal(-transferAmount, source[0].Amount);
        Assert.Equal(transferAmount, target[0].Amount);
    }

    [Fact]
    public void TryMoneyTransfer_NullSourceAccount_ThrowsArgumentNullException()
    {
        var target = new BankAccount("Receiver", 200m);

        Assert.Throws<ArgumentNullException>(() => target.TryMoneyTransfer(null!, 100m));
    }

    [Fact]
    public void TryMoneyTransfer_SameAccount_ThrowsException()
    {
        var account = new BankAccount("Daniar", 1000m);

        Assert.Throws<Exception>(() => account.TryMoneyTransfer(account, 100m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    [InlineData(1000.01)]
    [InlineData(1500)]
    public void TryMoneyTransfer_InvalidAmountOrInsufficientFunds_ReturnsFalseAndKeepsBalances(decimal amount)
    {
        var source = new BankAccount("Sender", 1000m);
        var target = new BankAccount("Receiver", 200m);

        bool result = target.TryMoneyTransfer(source, amount);

        Assert.False(result);
        Assert.Equal(1000m, source.Balance);
        Assert.Equal(200m, target.Balance);
        Assert.Equal(0, source.TransactionsCount);
        Assert.Equal(0, target.TransactionsCount);
    }

    [Fact]
    public void EqualityOperatorsAndEquals_SameReference_ReturnsTrue()
    {
        var acc1 = new BankAccount("Daniar", 100m);
        var acc2 = acc1;

        Assert.True(acc1 == acc2);
        Assert.False(acc1 != acc2);
        Assert.True(acc1.Equals(acc2));
        Assert.Equal(acc1.GetHashCode(), acc2.GetHashCode());
    }

    [Fact]
    public void EqualityOperatorsAndEquals_DifferentAccounts_ReturnsFalse()
    {
        var acc1 = new BankAccount("Daniar", 100m);
        var acc2 = new BankAccount("Daniar", 100m);

        Assert.False(acc1 == acc2);
        Assert.True(acc1 != acc2);
        Assert.False(acc1.Equals(acc2));
        Assert.False(acc1.Equals(null));
    }

    [Fact]
    public void EqualityOperators_NullComparisons_HandledCorrectly()
    {
        BankAccount? acc = new BankAccount("Daniar");
        BankAccount? nullAcc1 = null;
        BankAccount? nullAcc2 = null;

        Assert.True(nullAcc1 == nullAcc2);
        Assert.False(nullAcc1 != nullAcc2);
        Assert.False(acc == nullAcc1);
        Assert.False(nullAcc1 == acc);
        Assert.True(acc != nullAcc1);
    }

    [Theory]
    [InlineData("Daniar", 1234.5, AccountType.Savings)]
    [InlineData("Ivan", 0, AccountType.Current)]
    public void ToString_ReturnsExpectedFormattedString(string owner, decimal balance, AccountType type)
    {
        var account = new BankAccount(owner, balance, type);
        string expected = $"Номер счёта: {account.AccountNumber} | Владелец: {owner} | Тип: {type} | Баланс: {balance:F2}";

        string actual = account.ToString();

        Assert.Equal(expected, actual);
    }
    [Fact]
    public void Dispose_CreatesJsonFileWithTransactionsAndClearsMemoryList()
    {
        var account = new BankAccount("Daniar", 1000m, AccountType.Current);
        account.TryDeposit(500m);
        account.TryWithdraw(200m);

        string expectedFilePath = Path.Combine(_transactionsFolder, $"Account_{account.AccountNumber}_transactions.json");
        account.Dispose();

        Assert.Equal(0, account.TransactionsCount);
        Assert.True(File.Exists(expectedFilePath));

        string json = File.ReadAllText(expectedFilePath);
        var options = new JsonSerializerOptions { IncludeFields = true };
        var statement = JsonSerializer.Deserialize<AccountStatement>(json, options);

        Assert.NotNull(statement);
        Assert.Equal(account.AccountNumber, statement.AccountNumber);
        Assert.Equal("Daniar", statement.OwnerName);
        Assert.Equal(1300m, statement.FinalBalance);
        Assert.Equal(2, statement.Transactions.Count);
    }
    [Fact]
    public void Dispose_CalledTwice_IsIdempotentAndDoesNotDuplicateTransactions()
    {
        var account = new BankAccount("Daniar", 1000m);
        account.TryDeposit(100m);

        string expectedFilePath = Path.Combine(_transactionsFolder, $"Account_{account.AccountNumber}_transactions.json");
        account.Dispose();
        account.Dispose();

        string json = File.ReadAllText(expectedFilePath);
        var options = new JsonSerializerOptions { IncludeFields = true };
        var statement = JsonSerializer.Deserialize<AccountStatement>(json, options);

        Assert.NotNull(statement);
        Assert.Single(statement.Transactions);
    }

    [Fact]
    public void DumpToScreen_HasConditionalAttributeWithDebugAccountSymbol()
    {
        var methodInfo = typeof(BankAccount).GetMethod(nameof(BankAccount.DumpToScreen));
        var attribute = methodInfo?.GetCustomAttribute<ConditionalAttribute>();

        Assert.NotNull(attribute);
        Assert.Equal("DEBUG_ACCOUNT", attribute.ConditionString);
    }

    [Fact]
    public void DumpToScreen_WritesExpectedOutputWhenSymbolDefined()
    {
        var account = new BankAccount("Daniar", 500m, AccountType.Current);
        account.TryDeposit(100m);
        using var stringWriter = new StringWriter();
        TextWriter originalOut = Console.Out;
        Console.SetOut(stringWriter);

        try
        {
            account.DumpToScreen();
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        string output = stringWriter.ToString().Trim();
        string expected = $"[DEBUG] {account} | Транзакций в памяти: 1 | Закрыт: False";
        Assert.Equal(expected, output);
    }

}