using System.Globalization;
using System.Text;

namespace EventsForStudents;

public class CsvStorageService
{
    public string StudentsFilePath { get; }
    public string HistoryFilePath { get; }
    public string EventsFolderPath { get; }

    public bool StudentsFileExists => File.Exists(StudentsFilePath);
    public bool HistoryFileExists => File.Exists(HistoryFilePath);

    public CsvStorageService(string baseDirectory)
    {
        if (string.IsNullOrWhiteSpace(baseDirectory))
            throw new ArgumentException("Базовая директория не может быть пустой.", nameof(baseDirectory));

        Directory.CreateDirectory(baseDirectory);

        StudentsFilePath = Path.Combine(baseDirectory, "students.csv");
        HistoryFilePath = Path.Combine(baseDirectory, "all_events.csv");
        EventsFolderPath = Path.Combine(baseDirectory, "Events");

        Directory.CreateDirectory(EventsFolderPath);
    }

    /// <summary>
    /// Читает students.csv (формат: Group;Name;Surname;MissedEventsCount) и добавляет студентов в институт.
    /// Некорректные строки пропускаются, а их описания возвращаются списком.
    /// </summary>
    public List<string> LoadStudentsInto(Institute institute)
    {
        ArgumentNullException.ThrowIfNull(institute);

        var errors = new List<string>();
        var lines = File.ReadAllLines(StudentsFilePath, Encoding.UTF8);

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.Length == 0)
                continue;

            if (i == 0 && line.StartsWith("Group;", StringComparison.OrdinalIgnoreCase))
                continue; // заголовок

            string[] parts = line.Split(';');
            if (parts.Length is < 3 or > 4)
            {
                errors.Add($"Строка {i + 1}: ожидается формат Group;Name;Surname;MissedEventsCount.");
                continue;
            }

            int missedCount = 0;
            if (parts.Length == 4 &&
                (!int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out missedCount) || missedCount < 0))
            {
                errors.Add($"Строка {i + 1}: «{parts[3]}» - некорректное количество пропусков.");
                continue;
            }

            try
            {
                institute.AddStudent(parts[0], parts[1], parts[2], missedCount);
            }
            catch (ArgumentException ex)
            {
                errors.Add($"Строка {i + 1}: {ex.Message}");
            }
        }

        return errors;
    }

    public void SaveStudents(Institute institute)
    {
        ArgumentNullException.ThrowIfNull(institute);

        var lines = new List<string> { "Group;Name;Surname;MissedEventsCount" };
        lines.AddRange(institute.AllStudents.Select(s => s.ToCsvString()));

        string tempPath = StudentsFilePath + ".tmp";
        File.WriteAllLines(tempPath, lines, Encoding.UTF8);
        File.Move(tempPath, StudentsFilePath, overwrite: true);
    }

    public void AppendToHistoryFile(RaffleEvent raffleEvent)
    {
        ArgumentNullException.ThrowIfNull(raffleEvent);

        bool needHeader = !File.Exists(HistoryFilePath) || new FileInfo(HistoryFilePath).Length == 0;

        using var writer = new StreamWriter(HistoryFilePath, append: true, Encoding.UTF8);

        if (needHeader)
            writer.WriteLine("Date;Title;Participants");

        writer.WriteLine(raffleEvent.ToHistoryCsvLine());
    }

    public void SaveEventDetailsFile(RaffleEvent raffleEvent)
    {
        ArgumentNullException.ThrowIfNull(raffleEvent);

        string safeTitle = string.Concat(raffleEvent.Title.Split(Path.GetInvalidFileNameChars())).Replace(' ', '_');

        string fileName = $"{raffleEvent.Date:yyyy-MM-dd}_{safeTitle}.txt";
        string fullPath = Path.Combine(EventsFolderPath, fileName);

        using var writer = new StreamWriter(fullPath, append: true, Encoding.UTF8);
        writer.WriteLine(raffleEvent.GetFormattedReport());
        writer.WriteLine(new string('_', 40));
    }
}