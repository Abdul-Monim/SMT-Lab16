namespace Lab16_DependencyInjection;

public sealed record BookRecord(int BookId, string Title, string Author, int AvailableCopies);

public sealed record IssuedLoanSummary(
    string LoanRef,
    string MemberName,
    string BookTitle,
    int RemainingCopies,
    string NotificationChannel,
    string ServiceInstanceIds);

public interface IBookRepository
{
    Guid InstanceId { get; }
    BookRecord? GetById(int bookId);
    bool TryDecrementCopy(int bookId, out int remainingCopies);
}

public interface INotificationSender
{
    Guid InstanceId { get; }
    string ChannelName { get; }
    string Send(string recipient, string message);
}

public interface ILoanService
{
    Guid InstanceId { get; }
    IssuedLoanSummary IssueBook(int bookId, string memberName, string contact);
}
