using System.Text;

namespace EventsForStudents;

public class RaffleEvent
{
    private static readonly char[] ForbiddenChars = [';', '\r', '\n'];

    public string Title { get; }
    public DateOnly Date { get; }
    public int QuotaPerGroup { get; }
    public IReadOnlyList<Student> Participants { get; }

    public RaffleEvent(string title, DateOnly date, int quotaPerGroup, IEnumerable<Student> participants)
    {
        ArgumentNullException.ThrowIfNull(participants);

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Название мероприятия не может быть пустым.", nameof(title));
        if (title.IndexOfAny(ForbiddenChars) >= 0)
            throw new ArgumentException("Название мероприятия не должно содержать ';' и переводов строк.", nameof(title));
        if (quotaPerGroup <= 0)
            throw new ArgumentOutOfRangeException(nameof(quotaPerGroup), "Квота должна быть больше нуля.");

        var list = participants.ToList();
        if (list.Any(p => p is null))
            throw new ArgumentException("Список участников содержит null.", nameof(participants));

        Title = title.Trim();
        Date = date;
        QuotaPerGroup = quotaPerGroup;
        Participants = list.AsReadOnly();
    }

    public string ToHistoryCsvLine()
        => $"{Date:dd.MM.yyyy};{Title};{string.Join(", ", Participants.Select(p => $"{p.Name} {p.Surname} ({p.Group})"))}";

    public string GetFormattedReport()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Название мероприятия: {Title}");
        sb.AppendLine($"Дата проведения: {Date:dd.MM.yyyy}");
        sb.AppendLine($"Квота от группы: {QuotaPerGroup}");
        sb.AppendLine("Выбранные студенты:");

        if (Participants.Count == 0)
            sb.AppendLine("  Никто не выбран");

        foreach (var group in Participants.GroupBy(p => p.Group))
        {
            sb.AppendLine($"  Группа {group.Key} ({group.Count()} из {QuotaPerGroup}):");
            foreach (var student in group)
                sb.AppendLine($"    - {student.Name} {student.Surname} (id = {student.Id})");
        }

        return sb.ToString().TrimEnd();
    }
}