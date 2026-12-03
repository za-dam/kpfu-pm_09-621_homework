using EventsForStudents;
using HobbyTracker;
using System.Globalization;
using System.Text;

namespace FileTasks;

public static class Program
{
    // Если студент не участвовал в последних MissedThreshold мероприятиях, его вес в розыгрыше выше
    private const int MissedThreshold = 3;
    private const int PriorityWeight = 5;

    public static void Main(string[] args)
    {
        //Задания 1, 2 из конца файла - дз 10
        Console.WriteLine("Задания из методички Тумакова - Лабораторная 7 главы");
        Console.WriteLine("""
        Task 1 - Программа для отбора студентов из файла на мероприятия с учётом пожеланий, 
        приоритета неактивных участников и сохранением итогов в файл.
        """);
        Console.WriteLine("""
        Task 2 - Программа на событиях для отслеживания увлечений людей (от трёх человек) 
        с выводом реакции при совпадении введённого события с хобби.
        """);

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
                case 1: Task1(); break;
                case 2: Task2(); break;
            }
        }
    }

    internal static void Task1()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("""
        Task 1 - Программа для отбора студентов из файла на мероприятия с учётом пожеланий, 
        приоритета неактивных участников и сохранением итогов в файл.
        """);

        string projectDir = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName
                    ?? AppContext.BaseDirectory;

        string configFilePath = Path.Combine(projectDir, "last_folder.txt");
        string defaultFolderName = "Data";

        if (File.Exists(configFilePath))
        {
            string savedName = File.ReadAllText(configFilePath).Trim();
            if (!string.IsNullOrWhiteSpace(savedName))
            {
                defaultFolderName = savedName;
            }
        }

        Console.WriteLine($"Введите название папки для сохранения данных (Enter — использовать '{defaultFolderName}'):");
        string input = Console.ReadLine()!;

        string folderName = !string.IsNullOrWhiteSpace(input) ? input.Trim() : defaultFolderName;

        File.WriteAllText(configFilePath, folderName);
        string baseDirectory = Path.Combine(projectDir, folderName);
        Directory.CreateDirectory(baseDirectory);

        Console.WriteLine($"Рабочая папка: {baseDirectory}");

        try
        {
            var storage = new CsvStorageService(baseDirectory);
            var institute = new Institute();

            if (!storage.StudentsFileExists)
            {
                CreateSampleStudentsFile(storage);
                Console.WriteLine($"Файл студентов не найден, создан пример: {storage.StudentsFilePath}");
            }

            foreach (string error in storage.LoadStudentsInto(institute))
                Console.WriteLine($"Предупреждение. {error}");

            if (!institute.AllStudents.Any())
            {
                Console.WriteLine("В файле нет ни одного корректного студента. Заполните файл и запустите программу снова.");
                return;
            }

            Console.WriteLine($"Загружено студентов: {institute.AllStudents.Count()}, групп: {institute.GetGroupNames().Count}.");

            RunMenu(institute, storage);
        }
        catch (EndOfStreamException)
        {
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ошибка работы с файлами: {ex.Message}");
        }
    }

    internal static void Task2()
    {
        Console.WriteLine("""
        Task 2 - Программа на событиях для отслеживания увлечений людей (от трёх человек) 
        с выводом реакции при совпадении введённого события с хобби.
        """);

        var publisher = new EventPublisher();

        // Создаём людей с разными увлечениями
        var people = new List<Person>
            {
                new("Алексей", "Выход нового сезона сериала", "Ура! Покупаю попкорн и отменяю все планы на вечер!"),
                new("Мария", "Концерт рок-группы", "Наконец-то! Я ждала этот тур целый год, бегу за билетами!"),
                new("Дмитрий", "Релиз видеоигры", "Отлично, пора обновлять видеокарту и брать отпуск!"),
                new("Елена", "Выставка современного искусства", "Какая чудесная новость, обязательно схожу в выходные.")
            };

        // Подписываем каждого человека на рассылку событий
        foreach (var person in people)
        {
            publisher.OnEventHappened += person.ReactToEvent;
        }

        string[] predefinedEvents =
        [
            "Выход нового сезона сериала",
                "Концерт рок-группы",
                "Релиз видеоигры",
                "Выставка современного искусства"
        ];

        bool isRunning = true;
        while (isRunning)
        {
            Console.WriteLine("\nВыберите событие из списка (или введите своё, '0' для выхода):");
            for (int i = 0; i < predefinedEvents.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {predefinedEvents[i]}");
            }

            Console.Write("Ваш выбор: ");
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (input == "0")
            {
                isRunning = false;
            }
            else if (int.TryParse(input, out int index) && index >= 1 && index <= predefinedEvents.Length)
            {
                publisher.Publish(predefinedEvents[index - 1]);
            }
            else if (input.Length > 0)
            {
                publisher.Publish(input);
            }
            else
            {
                Console.WriteLine("Ввод не может быть пустым.");
            }
        }
    }

    private static void RunMenu(Institute institute, CsvStorageService storage)
    {
        bool isRunning = true;
        while (isRunning)
        {
            Console.WriteLine();
            Console.WriteLine("1 — Показать студентов");
            Console.WriteLine("2 — Провести розыгрыш");
            Console.WriteLine("3 — Показать историю мероприятий");
            Console.WriteLine("0 — Выход");

            switch (Message("> ").Trim())
            {
                case "1": ShowStudents(institute); break;
                case "2": RunRaffle(institute, storage); break;
                case "3": ShowHistory(storage); break;
                case "0": isRunning = false; break;
                default: Console.WriteLine("Неизвестная команда."); break;
            }
        }
    }

    private static void ShowStudents(Institute institute)
    {
        foreach (string group in institute.GetGroupNames())
        {
            Console.WriteLine($"Группа {group}:");
            foreach (var student in institute.GetStudents(group))
                Console.WriteLine($"  {student.Id,3}. {student.Name} {student.Surname} (подряд пропущено: {student.MissedEventsCount})");
        }
    }

    private static void ShowHistory(CsvStorageService storage)
    {
        if (!storage.HistoryFileExists)
        {
            Console.WriteLine("История пока пуста.");
            return;
        }

        foreach (string line in File.ReadAllLines(storage.HistoryFilePath, Encoding.UTF8))
            Console.WriteLine(line);
    }

    private static void RunRaffle(Institute institute, CsvStorageService storage)
    {
        string title = ReadNonEmpty("Название мероприятия: ");
        DateOnly date = ReadDate("Дата проведения (дд.мм.гггг): ");
        int quota = ReadPositiveInt("Сколько человек нужно от каждой группы: ");

        Console.WriteLine($"Доступные группы: {string.Join(", ", institute.GetGroupNames())}");
        var groups = ReadNonEmpty("Группы-участницы через запятую (минимум две): ")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var volunteers = ReadVolunteers(institute);

        try
        {
            var raffle = institute.ConductRaffle(title, date, quota, groups, volunteers, GetWeight);

            storage.SaveStudents(institute);        // обновлённые счётчики пропусков
            storage.AppendToHistoryFile(raffle);    // общий файл всех мероприятий
            storage.SaveEventDetailsFile(raffle);   // файл конкретного мероприятия

            Console.WriteLine();
            Console.WriteLine(raffle.GetFormattedReport());
            Console.WriteLine();
            Console.WriteLine($"Результаты записаны в {storage.HistoryFilePath} и в папку {storage.EventsFolderPath}.");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            // Ошибка проверки данных
            Console.WriteLine($"Розыгрыш не проведён: {ex.Message}");
        }
    }

    private static int GetWeight(Student student)
        => student.MissedEventsCount >= MissedThreshold ? PriorityWeight : 1;

    // ввод данных

    private static string Message(string text)
    {
        Console.Write(text);
        return Console.ReadLine() ?? throw new EndOfStreamException();
    }

    private static string ReadNonEmpty(string text)
    {
        string result = string.Empty;
        bool isRunning = true;

        while (isRunning)
        {
            string input = Message(text).Trim();
            if (input.Length > 0)
            {
                result = input;
                isRunning = false;
            }
            else
            {
                Console.WriteLine("Значение не может быть пустым.");
            }
        }

        return result;
    }

    private static int ReadPositiveInt(string text)
    {
        int result = 0;
        bool isRunning = true;

        while (isRunning)
        {
            if (int.TryParse(Message(text), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) && value > 0)
            {
                result = value;
                isRunning = false;
            }
            else
            {
                Console.WriteLine("Введите целое число больше нуля.");
            }
        }

        return result;
    }

    private static DateOnly ReadDate(string text)
    {
        string[] formats = ["dd.MM.yyyy", "d.M.yyyy"];
        DateOnly result = default;
        bool isRunning = true;

        while (isRunning)
        {
            if (DateOnly.TryParseExact(Message(text).Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                result = date;
                isRunning = false;
            }
            else
            {
                Console.WriteLine("Неверная дата. Пример: 30.11.2022");
            }
        }

        return result;
    }

    private static List<Student> ReadVolunteers(Institute institute)
    {
        List<Student> result = [];
        bool isRunning = true;

        while (isRunning)
        {
            string input = Message("Желающие участвовать в формате Группа:Id через запятую (Enter — пропустить): ").Trim();
            if (input.Length == 0)
            {
                isRunning = false;
            }
            else if (TryParseVolunteers(institute, input, out var volunteers, out string error))
            {
                result = volunteers;
                isRunning = false;
            }
            else
            {
                Console.WriteLine(error);
            }
        }

        return result;
    }

    private static bool TryParseVolunteers(Institute institute, string input, out List<Student> volunteers, out string error)
    {
        volunteers = [];
        error = string.Empty;

        foreach (string item in input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            int colon = item.LastIndexOf(':');

            if (colon <= 0 ||
                !uint.TryParse(item[(colon + 1)..], NumberStyles.None, CultureInfo.InvariantCulture, out uint id) ||
                !institute.TryGetStudent(item[..colon], id, out var student))
            {
                volunteers = [];
                error = $"Студент «{item}» не найден. Формат: Группа:Id, например ИВТ-1:2.";
                return false;
            }

            volunteers.Add(student);
        }

        return true;
    }

    // демо-данные

    private static void CreateSampleStudentsFile(CsvStorageService storage)
    {
        (string Group, string Name, string Surname)[] sample =
        [
            ("ИВТ-1", "Иван", "Иванов"), ("ИВТ-1", "Пётр", "Петров"), ("ИВТ-1", "Анна", "Сидорова"),
            ("ИВТ-1", "Олег", "Кузнецов"), ("ИВТ-1", "Мария", "Орлова"),
            ("ИВТ-2", "Дмитрий", "Волков"), ("ИВТ-2", "Елена", "Зайцева"), ("ИВТ-2", "Сергей", "Лебедев"),
            ("ИВТ-2", "Ольга", "Новикова"), ("ИВТ-2", "Павел", "Морозов"),
            ("ПИ-1", "Алексей", "Соколов"), ("ПИ-1", "Наталья", "Попова"), ("ПИ-1", "Игорь", "Васильев"),
            ("ПИ-1", "Юлия", "Фёдорова"),
        ];

        var institute = new Institute();
        foreach (var (group, name, surname) in sample)
            institute.AddStudent(group, name, surname);

        storage.SaveStudents(institute);
    }
}