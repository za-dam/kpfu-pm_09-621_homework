using BankLibrary;
using System.Globalization;
using System.Numerics;

namespace TumakovTasks12;

class Program
{
    static void Main(string[] args)
    {
        //Задания из методички Тумакова - Лабораторная 12 главы
        Console.WriteLine("Задания из методички Тумакова - Лабораторная 7 главы");
        Console.WriteLine("Task 1 - Упражнения 12.1 (Банковский счёт и работа с ним)");
        Console.WriteLine("Task 2 - Домашнее задание 12.1 (Класс комплексных чисел)");
        Console.WriteLine("Task 3 - Класс книги, книг и метод сортировки с критерием определяемым экземпляром делегата");

        bool isRunning = true;

        while (isRunning)
        {
            Console.Write("\nВыберите номер задания (1-3, 0 для выхода) : ");
            
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > 3)
            {
                Console.WriteLine("Ошибка : ожидалось целое число от 0 до 3.");
                continue;
            }

            switch (choice)
            {
                case 0:
                    Console.WriteLine("Завершение работы...");
                    isRunning = false;
                    break;
                case 1: Exercise121(); break;
                case 2: Homework121(); break;
                case 3: Homework122(); break;
            }
        }
    }

    internal static void Exercise121()
    {
        Console.WriteLine("Task 1 - Упражнение 12.1 (Переопределение операторов ==, !=, Equals, GetHashCode, ToString)");
        Console.WriteLine("От пользователя требуется ввести баланс счёта и его тип, а после получить информацию, выполнить операции и сравнить счета");

        Console.Write("Введите тип счёта (Current/Savings) : ");
        AccountType accountType = Console.ReadLine()?.Trim().ToLower() switch
        {
            "current" => AccountType.Current,
            "savings" => AccountType.Savings,
            _ => throw new ArgumentException("Ошибка : Неверный тип счёта. Допустимы только Current или Savings.")
        };

        decimal balance = ReadPositiveNumber<decimal>("Введите баланс счёта (ожидается положительное число) : ");

        var factory = new BankAccountFactory();

        uint userAccountNumber = factory.CreateAccount(balance, accountType);
        BankAccount userAccount = factory.GetAccount(userAccountNumber)!;

        Console.WriteLine("\nВывод через переопределённый ToString():");
        Console.WriteLine(userAccount);

        Console.WriteLine("\nПопробуйте пополнить счёт");
        decimal deposit = ReadPositiveNumber<decimal>("Введите сумму пополнения : ");
        if (!userAccount.TryDeposit(deposit))
        {
            Console.WriteLine("Сумма пополнения не может быть отрицательной");
        }
        Console.WriteLine($"Текущий баланс : {userAccount.Balance:F2}");

        Console.WriteLine("\nПопробуйте снять со счёта");
        decimal withdraw = ReadPositiveNumber<decimal>("Введите сумму снятия : ");
        if (!userAccount.TryWithdraw(withdraw))
        {
            Console.WriteLine("На счёте недостаточно средств");
        }
        Console.WriteLine($"Текущий баланс : {userAccount.Balance:F2}");

        decimal demoAccountBalance = 1000m;
        AccountType demoAccountType = AccountType.Current;
        decimal demoTransferAmount = 500m;

        uint demoAccountNumber = factory.CreateAccount(demoAccountBalance, demoAccountType);
        BankAccount demoAccount = factory.GetAccount(demoAccountNumber)!;

        Console.WriteLine($"\nДемонстрационный счёт, который будет переводить сумму - {demoTransferAmount}, на счёт пользователя : ");
        Console.WriteLine(demoAccount);

        userAccount.TryMoneyTransfer(demoAccount, demoTransferAmount);

        Console.WriteLine("\nСостояние счетов после перевода :");
        Console.WriteLine(demoAccount);
        Console.WriteLine(userAccount);

        Console.WriteLine("\nТестирование операторов сравнения и методов Object");

        Console.WriteLine($"userAccount == demoAccount : {userAccount == demoAccount}");
        Console.WriteLine($"userAccount != demoAccount : {userAccount != demoAccount}");
        Console.WriteLine($"userAccount.Equals(demoAccount) : {userAccount.Equals(demoAccount)}");

        BankAccount sameUserAccount = factory.GetAccount(userAccountNumber)!;
        Console.WriteLine($"\nuserAccount == sameUserAccount : {userAccount == sameUserAccount}");
        Console.WriteLine($"userAccount.Equals(sameUserAccount) : {userAccount.Equals(sameUserAccount)}");

        Console.WriteLine($"\nХеш-код userAccount     : {userAccount.GetHashCode()}");
        Console.WriteLine($"Хеш-код sameUserAccount : {sameUserAccount.GetHashCode()}");
        Console.WriteLine($"Хеш-код demoAccount     : {demoAccount.GetHashCode()}");

        factory.TryCloseAccount(userAccountNumber);
        factory.TryCloseAccount(demoAccountNumber);

        Console.WriteLine("\nИстория операций по обоим счетам сохранена в JSON-файлы при закрытии.");
    }

    internal static void Homework121()
    {
        Console.WriteLine("Task 2 - Домашнее задание 12.1 (Комплексные числа)");

        var z1 = new ComplexNumber(3, 4);
        var z2 = new ComplexNumber(1, -2);
        var z3 = new ComplexNumber(3, 4);

        Console.WriteLine($"z1 = {z1}");
        Console.WriteLine($"z2 = {z2}");
        Console.WriteLine($"z3 = {z3}");

        ComplexNumber sum = z1 + z2;
        ComplexNumber diff = z1 - z2;
        ComplexNumber prod = z1 * z2;

        Console.WriteLine($"\nСложение (z1 + z2)  : {sum}");
        Console.WriteLine($"Вычитание (z1 - z2) : {diff}");
        Console.WriteLine($"Умножение (z1 * z2) : {prod}");

        Console.WriteLine($"\nz1 == z2 : {z1 == z2}");
        Console.WriteLine($"z1 != z2 : {z1 != z2}");
        Console.WriteLine($"z1 == z3 : {z1 == z3}");
        Console.WriteLine($"z1.Equals(z3) : {z1.Equals(z3)}");
    }

    internal static void Homework122()
    {
        Console.WriteLine("Task 3 - Класс книги, книг и метод сортировки с критерием определяемым экземпляром делегата");

        var library = new Books();
        library.AddBook(new Book("Преступление и наказание", "Фёдор Достоевский", "Эксмо"));
        library.AddBook(new Book("Мастер и Маргарита", "Михаил Булгаков", "АСТ"));
        library.AddBook(new Book("Война и мир", "Лев Толстой", "Азбука"));

        BookComparison byName = (b1, b2) => string.Compare(b1.Name, b2.Name, StringComparison.OrdinalIgnoreCase);

        library.SortBooks(byName);
        library.PrintBooks();

    }

    public static T ReadPositiveNumber<T>(string message) where T : INumber<T>
    {
        bool isRunning = true;
        T result = T.Zero;

        while (isRunning)
        {
            Console.Write(message);

            string userValue = Console.ReadLine()?.Replace(',', '.') ?? string.Empty;

            if (T.TryParse(userValue, CultureInfo.InvariantCulture, out T value) && value > T.Zero)
            {
                isRunning = false;
                result = value;
            }
            else
            {
                Console.WriteLine("Ошибка : Ожидается положительное число.");
            }
        }

        return result;
    }
}
