#define DEBUG_ACCOUNT

using System.Globalization;
using System.Numerics;
using BuildingsCollection = TumakovTasks1314.Buildings.Buildings;

namespace TumakovTasks1314;

class Program
{
    static void Main(string[] args)
    {
        //Задания из методички Тумакова - Лабораторная 13 и 14 главы
        Console.WriteLine("Задания из методички Тумакова - Лабораторная 13 и 14 главы");
        Console.WriteLine("Task 1 - Упражнения 13.1 и 13.2 (Свойства класса BankAccount и индексатор по транзакциям)");
        Console.WriteLine("Task 2 - Домашние задания 13.1 и 13.2 (Свойства класса Building и индексатор в классе Buildings)");
        Console.WriteLine("Task 3 - Упражнения 14.1, 14.2 и Домашнее задание 14.1 (Условная компиляция и пользовательские атрибуты)");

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
                case 1: Exercise131132141(); break;
                case 2: Homework131132(); break;
                case 3: Exercise141142AndHomework141(); break;
            }
        }
    }

    internal static void Exercise131132141()
    {
        Console.WriteLine("Task 1 - Упражнения 13.1 и 13.2 (Свойства класса BankAccount и индексатор по транзакциям)");
        Console.WriteLine("От пользователя требуется ввести имя держателя, баланс и тип счёта, выполнить операции, изменить имя и просмотреть транзакции через индексатор.");

        Console.Write("Введите имя держателя счёта : ");
        string ownerName = Console.ReadLine()?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(ownerName))
            throw new ArgumentException("Ошибка : Имя держателя счёта не может быть пустым.");

        Console.Write("Введите тип счёта (Current/Savings) : ");
        AccountType accountType = Console.ReadLine()?.Trim().ToLower() switch
        {
            "current" => AccountType.Current,
            "savings" => AccountType.Savings,
            _ => throw new ArgumentException("Ошибка : Неверный тип счёта. Допустимы только Current или Savings.")
        };

        decimal balance = ReadPositiveNumber<decimal>("Введите баланс счёта (ожидается положительное число) : ");

        var factory = new BankAccountFactory();

        uint userAccountNumber = factory.CreateAccount(ownerName, balance, accountType);
        BankAccount userAccount = factory.GetAccount(userAccountNumber)!;

        Console.WriteLine("\nЧтение свойств счёта (Упражнение 13.1):");
        Console.WriteLine($"Номер счёта (AccountNumber) : {userAccount.AccountNumber}");
        Console.WriteLine($"Держатель   (OwnerName)     : {userAccount.OwnerName}");
        Console.WriteLine($"Тип счёта   (AccountType)   : {userAccount.AccountType}");
        Console.WriteLine($"Баланс      (Balance)       : {userAccount.Balance:F2}");

        Console.Write("\nВведите новое имя держателя счёта для демонстрации ChangeOwner : ");
        string newOwnerName = Console.ReadLine()?.Trim() ?? string.Empty;
        userAccount.ChangeOwner(newOwnerName);
        Console.WriteLine($"Обновлённое имя держателя (OwnerName) : {userAccount.OwnerName}");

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

        uint demoAccountNumber = factory.CreateAccount("Демо Клиент", demoAccountBalance, demoAccountType);
        BankAccount demoAccount = factory.GetAccount(demoAccountNumber)!;

        Console.WriteLine($"\nДемонстрационный счёт, который переведёт сумму {demoTransferAmount} на счёт пользователя :");
        Console.WriteLine(demoAccount);

        userAccount.TryMoneyTransfer(demoAccount, demoTransferAmount);

        Console.WriteLine("\nПросмотр истории операций счёта пользователя через индексатор userAccount[i] (Упражнение 13.2):");
        Console.WriteLine($"Всего транзакций : {userAccount.TransactionsCount}");
        for (int i = 0; i < userAccount.TransactionsCount; i++)
        {
            Console.WriteLine($"  Транзакция [{i}] : {userAccount[i]}");
        }

        factory.TryCloseAccount(userAccountNumber);
        factory.TryCloseAccount(demoAccountNumber);

        Console.WriteLine("\nИстория операций по обоим счетам сохранена в JSON-файлы при закрытии.");

    }

    internal static void Homework131132()
    {
        Console.WriteLine("Task 2 - Домашние задания 13.1 и 13.2 (Свойства класса Building и индексатор в классе Buildings)");
        Console.WriteLine("От пользователя требуется задать параметры первого здания, изменить их через свойства, а затем поместить 10 зданий в контейнер Buildings и обратиться к ним через индексатор.");

        double height = ReadPositiveNumber<double>("Введите высоту здания : ");
        ushort floors = ReadPositiveNumber<ushort>("Введите кол-во этажей : ");
        ushort apartments = ReadPositiveNumber<ushort>("Введите кол-во квартир : ");
        ushort entrances = ReadPositiveNumber<ushort>("Введите кол-во подъездов : ");

        uint firstBuildNumber = Creator.CreateBuild(height, floors, apartments, entrances);
        Building firstBuild = Creator.GetBuild(firstBuildNumber)!;

        Console.WriteLine("\nЧтение свойств первого здания (Домашнее задание 13.1):");
        Console.WriteLine($"Номер здания (Number)      : {firstBuild.Number}");
        Console.WriteLine($"Высота       (Height)      : {firstBuild.Height}");
        Console.WriteLine($"Этажность    (Floors)      : {firstBuild.Floors}");
        Console.WriteLine($"Квартир      (Apartaments) : {firstBuild.Apartaments}");
        Console.WriteLine($"Подъездов    (Entrances)   : {firstBuild.Entrances}");

        Console.WriteLine("\nИзменение параметров первого здания через сеттеры свойств:");
        firstBuild.Height += 3.0;
        firstBuild.Floors += 1;
        firstBuild.Apartaments += 4;
        Console.WriteLine($"Обновлённая высота: {firstBuild.Height}, этажей: {firstBuild.Floors}, квартир: {firstBuild.Apartaments}");
        Console.WriteLine(firstBuild.GetInfo());

        var district = new BuildingsCollection();
        district[0] = firstBuild;

        for (int i = 1; i < district.Capacity; i++)
        {
            uint buildNum = Creator.CreateBuild(15.0 + i * 3, (ushort)(5 + i), (ushort)((5 + i) * 8), 2);
            district[i] = Creator.GetBuild(buildNum);
        }

        Console.WriteLine($"\nВ коллекцию Buildings добавлено {district.Capacity} зданий. Чтение через индексатор district[i] (Домашнее задание 13.2):");
        for (int i = 0; i < district.Capacity; i++)
        {
            Building? current = district[i];
            if (current != null)
            {
                Console.WriteLine($"  Индекс [{i}] -> Здание №{current.Number} | Высота: {current.Height} м | Этажей: {current.Floors} | Квартир: {current.Apartaments}");
            }
        }

        Console.WriteLine($"\nПоиск первого здания через перегруженный индексатор по его уникальному номеру district[{firstBuild.Number}u]:");
        Building? foundByNumber = district[firstBuild.Number];
        Console.WriteLine(foundByNumber?.GetInfo());

        for (int i = 0; i < district.Capacity; i++)
        {
            if (district[i] is Building b)
            {
                Creator.TryRemoveBuild(b.Number);
            }
        }
    }

    internal static void Exercise141142AndHomework141()
    {
        Console.WriteLine("Task 3 - Упражнения 14.1, 14.2 и Домашнее задание 14.1 (Условная компиляция и пользовательские атрибуты)");
        Console.WriteLine("Демонстрация условного метода DumpToScreen() и чтения метаданных классов через рефлексию.");

        var factory = new BankAccountFactory();
        uint debugAccNumber = factory.CreateAccount("Daniar", 2500m, AccountType.Current);
        BankAccount debugAccount = factory.GetAccount(debugAccNumber)!;
        debugAccount.TryDeposit(500m);

        Console.WriteLine("\nУпражнение 14.1 — вызов условного метода DumpToScreen() (работает только при #define DEBUG_ACCOUNT):");
        debugAccount.DumpToScreen();

        factory.TryCloseAccount(debugAccNumber);

        Console.WriteLine("\nУпражнение 14.2 — чтение метаданных класса RationalNumber через рефлексию:");
        var rationalType = typeof(RationalNumber);
        object[] rationalAttributes = Attribute.GetCustomAttributes(rationalType, typeof(DeveloperInfoAttribute));

        if (rationalAttributes.Length == 0)
        {
            Console.WriteLine($"  У класса {rationalType.Name} атрибуты DeveloperInfoAttribute не найдены.");
        }
        else
        {
            foreach (DeveloperInfoAttribute attr in rationalAttributes)
            {
                string dateInfo = attr.DevelopmentDate ?? "дата не указана";
                Console.WriteLine($"  Класс: {rationalType.Name} | Разработчик: {attr.DeveloperName} | Дата разработки: {dateInfo}");
            }
        }

        Console.WriteLine("\nДомашнее задание 14.1 — чтение метаданных класса Building через рефлексию:");
        var buildingType = typeof(Building);
        object[] buildingAttributes = Attribute.GetCustomAttributes(buildingType, typeof(BuildingDeveloperInfoAttribute));

        if (buildingAttributes.Length == 0)
        {
            Console.WriteLine($"  У класса {buildingType.Name} атрибуты BuildingDeveloperInfoAttribute не найдены.");
        }
        else
        {
            foreach (BuildingDeveloperInfoAttribute attr in buildingAttributes)
            {
                Console.WriteLine($"  Класс: {buildingType.Name} | Разработчик: {attr.DeveloperName} | Организация: {attr.OrganizationName}");
            }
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
