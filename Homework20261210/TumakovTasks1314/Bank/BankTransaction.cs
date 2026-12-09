using System.Text.Json.Serialization;

namespace TumakovTasks1314;

public class BankTransaction
{
    public DateTime TransactionDate { get; }
    public decimal Amount { get; }

    public BankTransaction(decimal amount)
    {
        TransactionDate = DateTime.Now;
        Amount = amount;
    }

    [JsonConstructor]
    public BankTransaction(DateTime transactionDate, decimal amount)
    {
        TransactionDate = transactionDate;
        Amount = amount;
    }

    public override string ToString()
    {
        string operationType = Amount >= 0 ? "Пополнение" : "Снятие";
        return $"{TransactionDate:dd.MM.yyyy HH:mm:ss} | {operationType} : {Math.Abs(Amount):F2}";
    }
}
