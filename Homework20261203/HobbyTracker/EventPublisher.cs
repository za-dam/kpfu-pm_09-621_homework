namespace HobbyTracker;

public class EventPublisher
{
    public event Action<string>? OnEventHappened;

        public void Publish(string eventName)
        {
            Console.WriteLine($"\n[Система]: Произошло событие - «{eventName}»");
            OnEventHappened?.Invoke(eventName);
        }
}
