namespace TumakovTasks12;

public class Book
{
    public string Name { get; }
    public string Author { get; }
    public string PublishingHouse { get; }

    public Book(string name, string author, string publishingHouse)
    {
        Name = string.IsNullOrWhiteSpace(name) ? "Неизвестно" : name;
        Author = string.IsNullOrWhiteSpace(author) ? "Неизвестен" : author;
        PublishingHouse = string.IsNullOrWhiteSpace(publishingHouse) ? "Неизвестно" : publishingHouse;
    }

    public override string ToString()
        => $"«{Name}» - {Author} (Изд-во: {PublishingHouse})";
}
