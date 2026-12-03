namespace FileTasks;

public delegate int StudentWeightSelector(Student student);

public class Institute
{
    private readonly Dictionary<string, List<Student>> _studentsByGroup;
    private readonly Dictionary<(string Group, uint Id), Student> _studentsByKey;
    private Random _random = new Random();

    private event Action<RaffleEvent>? RaffleCompleted;

    public IEnumerable<Student> AllStudents => _studentsByKey.Values;

    public void AddStudent(Student student)
    {
        ArgumentNullException.ThrowIfNull(student);

        if (!_studentsByKey.TryAdd((student.Group, student.Id), student))
        {
            throw new InvalidOperationException($"Студент с ID {student.Id} в группе {student.Group} уже существует.");
        }

        if (!_studentsByGroup.TryGetValue(student.Group, out var groupList))
        {
            groupList = new List<Student>();
            _studentsByGroup[student.Group] = groupList;
        }

        groupList.Add(student);
    }

    public List<string> GetGroupNames() => [.. _studentsByGroup.Keys];

    public RaffleEvent ConductRaffle(
        string title,
        DateOnly date,
        int quotaPerGroup,
        IEnumerable<string> targetGroups,
        HashSet<(string Group, uint Id)> volunteers,
        StudentWeightSelector weightSelector)
    {
        ArgumentNullException.ThrowIfNull(targetGroups);
        ArgumentNullException.ThrowIfNull(weightSelector);
        volunteers ??= new HashSet<(string Group, uint Id)>();

        var groups = targetGroups.Distinct().ToList();
        if (groups.Count < 2)
        {
            throw new InvalidOperationException("В розыгрыше должно участвовать минимум две группы.");
        }

        var selectedParticipants = new List<Student>();

        foreach (string groupName in groups)
        {
            if (!_studentsByGroup.TryGetValue(groupName, out var groupStudents) || groupStudents.Count == 0)
                continue;

            var groupWinners = new List<Student>();

            foreach (var student in groupStudents)
            {
                if (groupWinners.Count >= quotaPerGroup)
                    break;

                if (volunteers.Contains((student.Group, student.Id)))
                {
                    groupWinners.Add(student);
                }
            }

            int remainingSlots = quotaPerGroup - groupWinners.Count;
            if (remainingSlots > 0)
            {
                var candidates = groupStudents.Except(groupWinners).ToList();
                var randomWinners = PickWeightedRandom(candidates, remainingSlots, weightSelector);
                groupWinners.AddRange(randomWinners);
            }

            foreach (var student in groupStudents)
            {
                if (groupWinners.Contains(student))
                    student.MarkParticipated();
                else
                    student.MarkMissed();
            }

            selectedParticipants.AddRange(groupWinners);
        }

        var raffleEvent = new RaffleEvent(title, date, quotaPerGroup, selectedParticipants);

        RaffleCompleted?.Invoke(raffleEvent);

        return raffleEvent;
    }

    private List<Student> PickWeightedRandom(
        List<Student> candidates,
        int count,
        StudentWeightSelector weightSelector)
    {
        if (candidates.Count <= count)
        {
            return [.. candidates];
        }

        var chosen = new List<Student>();
        var pool = new List<Student>(candidates);

        for (int i = 0; i < count; i++)
        {
            int totalWeight = pool.Sum(s => Math.Max(1, weightSelector(s)));
            int roll = _random.Next(0, totalWeight);

            int cumulativeWeight = 0;
            for (int j = 0; j < pool.Count; j++)
            {
                cumulativeWeight += Math.Max(1, weightSelector(pool[j]));
                if (roll < cumulativeWeight)
                {
                    chosen.Add(pool[j]);
                    pool.RemoveAt(j);
                    break;
                }
            }
        }

        return chosen;
    }

}
