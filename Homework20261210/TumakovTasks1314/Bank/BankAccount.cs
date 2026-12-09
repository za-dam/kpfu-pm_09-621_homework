using System.Diagnostics;
using System.Text.Json;

namespace TumakovTasks1314;

public class BankAccount : IDisposable
{
    private static uint _lastAccountNumber = 0;
    private readonly uint _accountNumber;
    private decimal _balance;
    private readonly AccountType _accountType;
    private List<BankTransaction> _transactions = new();
    private bool _disposed = false;
    private string _ownerName = string.Empty;

    public int TransactionsCount => _transactions.Count;

    public BankTransaction this[int index]
    {
        get
        {
            if (index < 0 || index >= _transactions.Count)
                throw new IndexOutOfRangeException("Ошибка: Транзакции с таким номером не существует.");
            return _transactions[index];
        }
    }

    public string OwnerName
    {
        get { return _ownerName; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ошибка: Имя держателя счёта не может быть пустым.");
            _ownerName = value.Trim();
        }
    }

    public void ChangeOwner(string newOwnerName) => OwnerName = newOwnerName;
    
    public uint AccountNumber
    {
        get { return _accountNumber; }
    }

    private static uint GenerateNextNumber()
    {
        _lastAccountNumber++;
        return _lastAccountNumber;
    }

    public decimal Balance
    {
        get { return _balance; }
        private set 
        {
            if (value < 0)
                throw new ArgumentException("Ошибка : Баланс не может быть отрицательным.");
            _balance = value;
        }
    }

    public AccountType AccountType
    {
        get { return _accountType; }
    }

    internal BankAccount(string ownerName) : this(ownerName, 0m, AccountType.Current)
    {
    }

    internal BankAccount(string ownerName, decimal initialBalance) : this(ownerName, initialBalance, AccountType.Current)
    {
    }

    internal BankAccount(string ownerName, AccountType accountType) : this(ownerName, 0m, accountType)
    {
    }

    internal BankAccount(string ownerName, decimal initialBalance, AccountType accountType)
    {
        OwnerName = ownerName;
        Balance = initialBalance;
        _accountType = accountType;
        _accountNumber = GenerateNextNumber();
    }

    public bool TryDeposit(decimal amount)
    {
        if (amount <= 0)
        {
            return false;
        }

        _balance += amount;
        _transactions.Add(new BankTransaction(amount));
        return true;
    }

    public bool TryWithdraw(decimal amount)
    {
        if (amount > _balance || amount <= 0)
        {
            return false;
        }

        _balance -= amount;
        _transactions.Add(new BankTransaction(-amount));
        return true;
    }

    public bool TryMoneyTransfer(BankAccount sourceBankAccount, decimal transferAmount)
    {
        if (sourceBankAccount == null)
        {
            throw new ArgumentNullException(nameof(sourceBankAccount), "Ошибка: Счёт, с которого снимаются деньги, не найден.");
        }

        if (ReferenceEquals(sourceBankAccount, this))
        {
            throw new Exception("Ошибка: Нельзя перевести деньги на свой же счёт.");
        }

        if (!sourceBankAccount.TryWithdraw(transferAmount))
        {
            return false;
        }
 
        TryDeposit(transferAmount);
        return true;
    }

    public void PrintInfo()
    {
        Console.WriteLine($""""
        Номер счёта : {_accountNumber} ;
        Владелец : {_ownerName} ;
        Баланс : {_balance:F2} ;
        Тип счёта : {_accountType} .
        """");
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            string projectDirectory = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName 
                                      ?? AppContext.BaseDirectory;

            string folderPath = Path.Combine(projectDirectory, "Transactions");
            Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, $"Account_{_accountNumber}_transactions.json");

            var options = new JsonSerializerOptions 
            { 
                WriteIndented = true,
                IncludeFields = true 
            };

            AccountStatement statement;

            if (File.Exists(filePath))
            {
                string existingJson = File.ReadAllText(filePath);
                statement = JsonSerializer.Deserialize<AccountStatement>(existingJson, options) 
                            ?? new AccountStatement();
            }
            else
            {
                statement = new AccountStatement();
            }

            statement.AccountNumber = _accountNumber;
            statement.OwnerName = _ownerName;
            statement.AccountType = _accountType.ToString();
            statement.GeneratedAt = DateTime.Now;
            statement.FinalBalance = _balance;

            statement.Transactions.AddRange(_transactions);
            _transactions.Clear();

            string jsonString = JsonSerializer.Serialize(statement, options);
            File.WriteAllText(filePath, jsonString);

            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }

    public static bool operator ==(BankAccount? firstAccount, BankAccount? secondAccount)
    {
        if (ReferenceEquals(firstAccount, secondAccount))
            return true;

        if (firstAccount is null || secondAccount is null)
            return false;

        return firstAccount.Equals(secondAccount);
    }

    public static bool operator !=(BankAccount? firstAccount, BankAccount? secondAccount)
    {
        return !(firstAccount == secondAccount);
    }

    public override bool Equals(object? obj)
        => obj is BankAccount other && _accountNumber == other._accountNumber;

    public override int GetHashCode() => _accountNumber.GetHashCode();

    public override string ToString()
    {
        return $"Номер счёта: {_accountNumber} | Владелец: {_ownerName} | Тип: {_accountType} | Баланс: {_balance:F2}";
    }

    [Conditional("DEBUG_ACCOUNT")]
    public void DumpToScreen()
    {
        Console.WriteLine($"[DEBUG] {this} | Транзакций в памяти: {_transactions.Count} | Закрыт: {_disposed}");
    }
}
