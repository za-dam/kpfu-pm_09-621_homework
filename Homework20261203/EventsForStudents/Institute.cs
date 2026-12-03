using System.Diagnostics.CodeAnalysis;

namespace EventsForStudents;

public delegate int StudentWeightSelector(Student student);

public class Institute
{
    private readonly Dictionary<string, List<Student>> _studentsByGroup = new(StringComparer.OrdinalIgnoreCase);
    private readonly Random _random = new();

    public IEnumerable<Student> AllStudents => _studentsByGroup.Values.SelectMany(g => g);

    public List<string> GetGroupNames() => [.. _studentsByGroup.Keys];

    public IReadOnlyList<Student> GetStudents(string group)
    {
        if (!string.IsNullOrWhiteSpace(group) && _studentsByGroup.TryGetValue(group.Trim(), out var list))
            return list;

        return [];
    }

    /// <summary>
    /// Создаёт студента и сам выдаёт ему Id: в каждой группе нумерация идёт с 1 в порядке добавления.
    /// </summary>
    public Student AddStudent(string group, string name, string surname, int missedEventsCount = 0)
    {
        string groupKey = group?.Trim() ?? string.Empty;
        _studentsByGroup.TryGetValue(groupKey, out var list);

        string groupName = (list != null && list.Count > 0) ? list[0].Group : groupKey;
        uint id = (uint)(list?.Count ?? 0) + 1;

        var student = new Student(groupName, id, name, surname, missedEventsCount);

        if (list is null)
        {
            list = [];
            _studentsByGroup[student.Group] = list;
        }

        list.Add(student);
        return student;
    }

    public bool TryGetStudent(string group, uint id, [NotNullWhen(true)] out Student? student)
    {
        student = null;

        if (string.IsNullOrWhiteSpace(group) || id == 0 ||
            !_studentsByGroup.TryGetValue(group.Trim(), out var list) || id > list.Count)
        {
            return false;
        }

        student = list[(int)id - 1];
        return true;
    }

    public RaffleEvent ConductRaffle(
        string title,
        DateOnly date,
        int quotaPerGroup,
        IEnumerable<string> targetGroups,
        IEnumerable<Student>? volunteers,
        StudentWeightSelector weightSelector)
    {
        ArgumentNullException.ThrowIfNull(targetGroups);
        ArgumentNullException.ThrowIfNull(weightSelector);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quotaPerGroup);

        var selectedGroups = new Dictionary<string, List<Student>>(StringComparer.OrdinalIgnoreCase);
        foreach (string rawName in targetGroups.Where(n => !string.IsNullOrWhiteSpace(n)))
        {
            string name = rawName.Trim();
            if (!_studentsByGroup.TryGetValue(name, out var list))
                throw new InvalidOperationException($"Группа «{name}» не найдена.");

            selectedGroups[name] = list;
        }

        if (selectedGroups.Count < 2)
            throw new InvalidOperationException("В розыгрыше должно участвовать минимум две группы.");

        var volunteerSet = new HashSet<Student>(volunteers ?? Enumerable.Empty<Student>());
        foreach (var volunteer in volunteerSet)
        {
            if (!selectedGroups.ContainsKey(volunteer.Group))
                throw new InvalidOperationException($"Доброволец {volunteer} не входит ни в одну из выбранных групп.");
        }

        var winners = new List<Student>();
        foreach (var groupStudents in selectedGroups.Values)
        {
            var groupVolunteers = groupStudents.Where(volunteerSet.Contains).ToList();
            var groupWinners = PickWeightedRandom(groupVolunteers, quotaPerGroup, weightSelector);

            int remainingSlots = quotaPerGroup - groupWinners.Count;
            if (remainingSlots > 0)
            {
                var alreadyChosen = new HashSet<Student>(groupWinners);
                var candidates = groupStudents.Where(s => !alreadyChosen.Contains(s)).ToList();
                groupWinners.AddRange(PickWeightedRandom(candidates, remainingSlots, weightSelector));
            }

            winners.AddRange(groupWinners);
        }

        var raffleEvent = new RaffleEvent(title, date, quotaPerGroup, winners);

        var winnerSet = new HashSet<Student>(winners);
        foreach (var student in selectedGroups.Values.SelectMany(g => g))
        {
            if (winnerSet.Contains(student))
                student.MarkParticipated();
            else
                student.MarkMissed();
        }

        return raffleEvent;
    }

    private List<Student> PickWeightedRandom(
        List<Student> candidates,
        int count,
        StudentWeightSelector weightSelector)
    {
        if (candidates.Count <= count)
            return [.. candidates];

        var pool = new List<Student>(candidates);
        var weights = pool.Select(s => Math.Max(1, weightSelector(s))).ToList();
        var chosen = new List<Student>(count);

        for (int i = 0; i < count; i++)
        {
            int roll = _random.Next(weights.Sum());

            int cumulativeWeight = 0;
            for (int j = 0; j < pool.Count; j++)
            {
                cumulativeWeight += weights[j];
                if (roll < cumulativeWeight)
                {
                    chosen.Add(pool[j]);
                    pool.RemoveAt(j);
                    weights.RemoveAt(j);
                    break;
                }
            }
        }

        return chosen;
    }
}