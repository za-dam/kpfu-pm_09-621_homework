using BankLibrary;
using Buildings;
using System.Globalization;
using System.Numerics;

namespace TumakovTasks11;

class Program
{
    static void Main(string[] args)
    {
        //Задания из методички Тумакова - Лабораторная 11 главы
        Console.WriteLine("Задания из методички Тумакова - Лабораторная 7 главы");
        Console.WriteLine("Task 1 - Упражнения 11.1 - 11.2 (Банковский счёт и работа с ним)");
        Console.WriteLine("Task 2 - Домашнее задание 11.1 - 11.2 (Здание с расчетными методами)");

        bool isRunning = true;

        while (isRunning)
        {
            Console.Write("\nВыберите номер задания (1-2, 0 для выхода) : ");
            
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > 2)
            {
                Console.WriteLine("Ошибка : ожидалось целое число от 0 до 2.");
                continue;
            }

            switch (choice)
            {
                case 0:
                    Console.WriteLine("Завершение работы...");
                    isRunning = false;
                    break;
                case 1: Exercise111_112(); break;
                case 2: Homework111_112(); break;
            }
        }
    }

    internal static void Exercise111_112()
    {
        Console.WriteLine("Task 1 - Упражнение 11.1 - 11.2 (Банковский счёт и работа с ним)");
        Console.WriteLine("От пользователя требуется ввести баланс счёта и его тип, а после получить информацию и попытаться положить и снять с счёта, а после перевести на чужой счёт");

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

        userAccount.PrintInfo();

        Console.WriteLine("Попробуйте пополнить счёт");
        decimal deposit = ReadPositiveNumber<decimal>("Введите сумму пополнения : ");
        if (!userAccount.TryDeposit(deposit))
        {
            Console.WriteLine("Сумма пополнения не может быть отрицательной");
        }
        Console.WriteLine($"Текущий баланс : {userAccount.Balance:F2}");

        Console.WriteLine("Попробуйте снять со счёта");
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

        Console.WriteLine($"Демонстрационный счёт, который будет переводить сумму - {demoTransferAmount}, на счёт пользователя");
        demoAccount.PrintInfo();

        userAccount.TryMoneyTransfer(demoAccount, demoTransferAmount);

        demoAccount.PrintInfo();
        userAccount.PrintInfo();

        factory.TryCloseAccount(userAccountNumber);
        factory.TryCloseAccount(demoAccountNumber);

        Console.WriteLine("\nИстория операций по обоим счетам сохранена в JSON-файлы при закрытии.");
    }

    internal static void Homework111_112()
    {
        Console.WriteLine("Task 2 - Домашнее задание 11.1 (Фабрика зданий Creator)");
        Console.WriteLine("От пользователя требуется задать высоту здания, этажность, количество квартир и подъездов");

        double height = ReadPositiveNumber<double>("Введите высоту здания : ");
        ushort floors = ReadPositiveNumber<ushort>("Введите кол-во этажей : ");
        ushort apartments = ReadPositiveNumber<ushort>("Введите кол-во квартир : ");
        ushort entrances = ReadPositiveNumber<ushort>("Введите кол-во подъездов : ");

        uint firstBuildNumber = Creator.CreateBuild(height, floors, apartments, entrances);
        Building? firstBuild = Creator.GetBuild(firstBuildNumber);

        if (firstBuild != null)
        {
            Console.WriteLine(firstBuild.GetInfo());
            firstBuild.PrintEvenDistributionOfFloors();
        }

        uint secondBuildNumber = Creator.CreateBuild(30.0, 10);
        Console.WriteLine($"\nСоздано второе здание №{secondBuildNumber} (через перегруженный метод)");

        if (Creator.TryRemoveBuild(secondBuildNumber))
        {
            Console.WriteLine($"Здание №{secondBuildNumber} успешно удалено из хеш-таблицы");
        }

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
