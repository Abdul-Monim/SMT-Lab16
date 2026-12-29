namespace Lab16_DependencyInjection;

/// <summary>
/// Scoped application service receiving its dependencies purely through
/// Constructor Injection (Inversion of Control) — zero 'new' calls inside.
/// </summary>
public sealed class LoanService : ILoanService
{
    private readonly IBookRepository _bookRepository;
    private readonly INotificationSender _notificationSender;
    private static int _counter = 9000;

    public Guid InstanceId { get; } = Guid.NewGuid();

    public LoanService(IBookRepository bookRepository, INotificationSender notificationSender)
    {
        _bookRepository = bookRepository;
        _notificationSender = notificationSender;
    }

    public IssuedLoanSummary IssueBook(int bookId, string memberName, string contact)
    {
        var book = _bookRepository.GetById(bookId)
            ?? throw new KeyNotFoundException($"Book ID {bookId} not found in catalog.");

        if (!_bookRepository.TryDecrementCopy(bookId, out int remaining))
            throw new InvalidOperationException($"Book '{book.Title}' has no available copies.");

        string loanRef = $"DI-{Interlocked.Increment(ref _counter)}";
        string dispatch = _notificationSender.Send(
            contact, $"Loan {loanRef} issued for '{book.Title}'. Remaining copies: {remaining}.");

        Console.WriteLine($"  {dispatch}");

        string ids = $"Repo(Singleton)={_bookRepository.InstanceId.ToString()[..8]} | " +
                     $"LoanSvc(Scoped)={InstanceId.ToString()[..8]} | " +
                     $"Notify(Transient)={_notificationSender.InstanceId.ToString()[..8]}";

        return new IssuedLoanSummary(loanRef, memberName, book.Title, remaining, _notificationSender.ChannelName, ids);
    }
}
