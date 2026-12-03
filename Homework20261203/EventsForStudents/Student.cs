namespace EventsForStudents;

public class Student
{
    private static readonly char[] ForbiddenChars = [';', '\r', '\n'];

    public uint Id { get; }
    public string Group { get; }
    public string Name { get; }
    public string Surname { get; }
    public int MissedEventsCount { get; private set; }

    internal Student(string group, uint id, string name, string surname, int missedEventsCount = 0)
    {
        if (id == 0)
            throw new ArgumentOutOfRangeException(nameof(id), "Id должен быть больше нуля.");
        if (missedEventsCount < 0)
            throw new ArgumentOutOfRangeException(nameof(missedEventsCount), "Кол-во пропусков не может быть отрицательным.");

        Group = Clean(group, nameof(group), "Группа");
        Name = Clean(name, nameof(name), "Имя");
        Surname = Clean(surname, nameof(surname), "Фамилия");
        Id = id;
        MissedEventsCount = missedEventsCount;
    }

    public void MarkParticipated() => MissedEventsCount = 0;

    public void MarkMissed() => MissedEventsCount++;

    public string ToCsvString() => $"{Group};{Name};{Surname};{MissedEventsCount}";

    public override string ToString() => $"{Name} {Surname} (гр. {Group}, id = {Id})";

    private static string Clean(string? value, string paramName, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"Поле «{fieldName}» не может быть пустым.", paramName);

        value = value.Trim();

        if (value.IndexOfAny(ForbiddenChars) >= 0)
            throw new ArgumentException($"Поле «{fieldName}» содержит недопустимые символы (';' или перевод строки).", paramName);

        return value;
    }
}