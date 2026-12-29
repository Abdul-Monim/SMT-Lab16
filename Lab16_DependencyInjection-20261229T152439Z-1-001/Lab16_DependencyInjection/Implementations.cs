namespace Lab16_DependencyInjection;

/// <summary>
/// Singleton repository maintaining shared in-memory book inventory across scopes.
/// </summary>
public sealed class InMemoryBookRepository : IBookRepository
{
    public Guid InstanceId { get; } = Guid.NewGuid();

    private readonly Dictionary<int, BookRecord> _books = new()
    {
        [501] = new BookRecord(501, "Clean Architecture", "Robert C. Martin", 5),
        [502] = new BookRecord(502, "Database System Concepts", "Silberschatz", 3),
        [503] = new BookRecord(503, "Design Patterns (GoF)", "Erich Gamma et al.", 2)
    };

    public BookRecord? GetById(int bookId) =>
        _books.TryGetValue(bookId, out var book) ? book : null;

    public bool TryDecrementCopy(int bookId, out int remainingCopies)
    {
        if (_books.TryGetValue(bookId, out var book) && book.AvailableCopies > 0)
        {
            var updated = book with { AvailableCopies = book.AvailableCopies - 1 };
            _books[bookId] = updated;
            remainingCopies = updated.AvailableCopies;
            return true;
        }

        remainingCopies = 0;
        return false;
    }
}

/// <summary>
/// Transient Email notification implementation.
/// </summary>
public sealed class EmailNotificationSender : INotificationSender
{
    public Guid InstanceId { get; } = Guid.NewGuid();
    public string ChannelName => "Email (SMTP)";

    public string Send(string recipient, string message) =>
        $"[EMAIL -> {recipient}] {message}";
}

/// <summary>
/// Alternative Transient SMS notification implementation swapped purely via DI registration.
/// </summary>
public sealed class SmsNotificationSender : INotificationSender
{
    public Guid InstanceId { get; } = Guid.NewGuid();
    public string ChannelName => "SMS (Gateway)";

    public string Send(string recipient, string message) =>
        $"[SMS -> {recipient}] {message}";
}
