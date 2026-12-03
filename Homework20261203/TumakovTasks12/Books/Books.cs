namespace TumakovTasks12;

public delegate int BookComparison(Book first, Book second);

public class Books
{
    private readonly List<Book> _books = [];

    public void AddBook(Book book)
    {
        if (book == null)
            throw new ArgumentNullException(nameof(book));

        _books.Add(book);
    }

    public void AddBooks(params Book[] books)
    {
        foreach (var book in books)
        {
            AddBook(book);
        }
    }

    public void SortBooks(BookComparison comparison)
    {
        if (comparison == null)
            throw new ArgumentNullException(nameof(comparison));

        if (_books.Count <= 1)
            return;

        Book[] buffer = new Book[_books.Count];
        MergeSort(0, _books.Count - 1, buffer, comparison);
    }

    private void MergeSort(int left, int right, Book[] buffer, BookComparison comparison)
    {
        if (left >= right)
            return;

        int mid = left + (right - left) / 2;

        MergeSort(left, mid, buffer, comparison);
        MergeSort(mid + 1, right, buffer, comparison);
        Merge(left, mid, right, buffer, comparison);
    }

    private void Merge(int left, int mid, int right, Book[] buffer, BookComparison comparison)
    {
        int i = left;
        int j = mid + 1;
        int k = left;

        while (i <= mid && j <= right)
        {
            if (comparison(_books[i], _books[j]) <= 0)
                buffer[k++] = _books[i++];
            else
                buffer[k++] = _books[j++];
        }

        while (i <= mid)
            buffer[k++] = _books[i++];

        while (j <= right)
            buffer[k++] = _books[j++];

        for (int index = left; index <= right; index++)
        {
            _books[index] = buffer[index];
        }
    }

    public void PrintBooks()
    {
        foreach (var book in _books)
        {
            Console.WriteLine(book);
        }
    }
}

