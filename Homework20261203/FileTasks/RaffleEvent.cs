namespace FileTasks;

public class RaffleEvent
{
    public string Title { get; }
    public DateOnly Date { get; }
    public int QuotaPerGroup { get; }
    public IReadOnlyList<Student> Participants { get; }

    public RaffleEvent(string title, DateOnly date, int quotaPerGroup, List<Student> participants)
    {
        Title = string.IsNullOrWhiteSpace(title) 
            ? throw new ArgumentException("Название мероприятия не может быть пустым.", nameof(title)) 
            : title;
        Date = date;
        QuotaPerGroup = quotaPerGroup > 0 
            ? quotaPerGroup 
            : throw new ArgumentException("Квота должна быть больше нуля.", nameof(quotaPerGroup));
        Participants = participants ?? throw new ArgumentNullException(nameof(participants));
    }

    public string ToHistoryCsvLine()
        => $"{Date:dd.MM.yyyy};{Title};{string.Join(", ", Participants)}"; // не знаю, как правильно

    public string GetFormattedReport()
    {
        string participantsList = Participants.Count > 0
            ? string.Join("\n  - ", Participants)
            : "Никто не выбран";

        return $""""
        Название мероприятия : {Title}
        Дата проведения : {Date:dd.MM.yyyy}
        Требуемая квота от группы : {QuotaPerGroup}
        Выбранные студенты :
          - {participantsList}
        """";
    }
}
