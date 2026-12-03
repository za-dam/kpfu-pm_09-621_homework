namespace FileTasks;

public class Student
{
    public uint Id { get; }
    public string Group { get; }
    public string Name { get; }
    public string Surname { get; }
    public int MissedEventsCount { get; private set; }

    public Student(string group, uint id, string name, string surname, int missedEventsCount = 0)
    {
        if (string.IsNullOrWhiteSpace(group))
            throw new ArgumentException("Группа не может быть пустой.", nameof(group));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя не может быть пустым.", nameof(name));
        if (string.IsNullOrWhiteSpace(surname))
            throw new ArgumentException("Фамилия не может быть пустой.", nameof(surname));

        Id = id > 0 ? id : throw new ArgumentException("Id должен быть больше нуля.", nameof(id));
        Group = group.Trim();
        Name = name.Trim();
        Surname = surname.Trim();
        MissedEventsCount = missedEventsCount >= 0 
            ? missedEventsCount 
            : throw new ArgumentException("Кол-во пропусков не может быть отрицательным.", nameof(missedEventsCount));
    }

    public void MarkParticipated() => MissedEventsCount = 0;

    public void MarkMissed() => MissedEventsCount++;

    public string ToCsvString() => $"{Group};{Id};{Name};{Surname};{MissedEventsCount}";

    public override string ToString() => $"{Name} {Surname} (гр. {Group}, id = {Id})";
}
