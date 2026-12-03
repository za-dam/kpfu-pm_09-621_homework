namespace HobbyTracker;

public class Person
{
    public string Name { get; }
    public string Hobby { get; }
    public string Reaction { get; }

    public Person(string name, string hobby, string reaction)
    {
        Name = name;
        Hobby = hobby;
        Reaction = reaction;
    }

    // Метод-обработчик события
    public void ReactToEvent(string eventName)
    {
        if (eventName.Equals(Hobby, StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine($"{Name}: {Reaction}");
        }
    }
}
