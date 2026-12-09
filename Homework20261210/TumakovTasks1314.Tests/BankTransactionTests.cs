using System.Text.Json;

namespace TumakovTasks1314.Tests;

public class BankTransactionTests
{
    [Theory]
    [InlineData(500.50)]
    [InlineData(-200.25)]
    [InlineData(0)]
    public void Constructor_OnlyAmount_SetsAmountAndCurrentDateTime(decimal amount)
    {
        DateTime before = DateTime.Now;

        var transaction = new BankTransaction(amount);

        DateTime after = DateTime.Now;
        Assert.Equal(amount, transaction.Amount);
        Assert.InRange(transaction.TransactionDate, before, after);
    }

    [Theory]
    [InlineData("2026-12-08T14:30:00", 1000)]
    [InlineData("2025-01-15T09:05:10", -350.75)]
    [InlineData("2026-06-01T00:00:00", 0)]
    public void JsonConstructor_DateAndAmount_SetsExactProperties(string dateString, decimal amount)
    {
        DateTime expectedDate = DateTime.Parse(dateString);

        var transaction = new BankTransaction(expectedDate, amount);

        Assert.Equal(expectedDate, transaction.TransactionDate);
        Assert.Equal(amount, transaction.Amount);
    }

    [Theory]
    [InlineData("2026-12-08T14:30:05", 1500.5, "08.12.2026 14:30:05 | Пополнение : 1500,50")]
    [InlineData("2026-12-08T09:05:00", 0, "08.12.2026 09:05:00 | Пополнение : 0,00")]
    [InlineData("2026-12-08T23:59:59", -250.75, "08.12.2026 23:59:59 | Снятие : 250,75")]
    public void ToString_ReturnsFormattedStringWithCorrectOperationType(
        string dateString, decimal amount, string expectedFallback)
    {
        DateTime date = DateTime.Parse(dateString);
        var transaction = new BankTransaction(date, amount);
        string operationType = amount >= 0 ? "Пополнение" : "Снятие";
        string expected = $"{date:dd.MM.yyyy HH:mm:ss} | {operationType} : {Math.Abs(amount):F2}";

        string actual = transaction.ToString();

        Assert.Equal(expected, actual);
        Assert.NotEmpty(expectedFallback);
    }

    [Theory]
    [InlineData("2026-12-08T12:00:00", 750.25)]
    [InlineData("2026-12-08T18:45:30", -120.50)]
    public void JsonSerialization_RoundTrip_PreservesDateAndAmount(string dateString, decimal amount)
    {
        DateTime date = DateTime.Parse(dateString);
        var original = new BankTransaction(date, amount);

        string json = JsonSerializer.Serialize(original);
        var deserialized = JsonSerializer.Deserialize<BankTransaction>(json);

        Assert.NotNull(deserialized);
        Assert.Equal(original.TransactionDate, deserialized.TransactionDate);
        Assert.Equal(original.Amount, deserialized.Amount);
    }
}
