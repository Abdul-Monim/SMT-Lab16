using Lab16_DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

Console.WriteLine("======================================================================");
Console.WriteLine(" LAB 16: DEPENDENCY INJECTION (DI) DESIGN PATTERN IN C#");
Console.WriteLine(" Case Study: Library Management System — IoC Container & Lifetimes");
Console.WriteLine("======================================================================\n");

// 1. Configure DI Container with EmailNotificationSender
var emailServices = new ServiceCollection();
emailServices.AddSingleton<IBookRepository, InMemoryBookRepository>();
emailServices.AddScoped<ILoanService, LoanService>();
emailServices.AddTransient<INotificationSender, EmailNotificationSender>();

using var emailProvider = emailServices.BuildServiceProvider();

Console.WriteLine("--- [1] Service Lifetime Verification (Singleton vs Scoped vs Transient) ---");
using (var scope1 = emailProvider.CreateScope())
{
    var r1 = scope1.ServiceProvider.GetRequiredService<IBookRepository>();
    var s1a = scope1.ServiceProvider.GetRequiredService<ILoanService>();
    var s1b = scope1.ServiceProvider.GetRequiredService<ILoanService>();
    var n1a = scope1.ServiceProvider.GetRequiredService<INotificationSender>();
    var n1b = scope1.ServiceProvider.GetRequiredService<INotificationSender>();

    Console.WriteLine($"  Scope 1 -> Singleton Repo    : {r1.InstanceId.ToString()[..8]}");
    Console.WriteLine($"  Scope 1 -> Scoped LoanSvc A/B: {s1a.InstanceId.ToString()[..8]} == {s1b.InstanceId.ToString()[..8]} (Same? {ReferenceEquals(s1a, s1b)})");
    Console.WriteLine($"  Scope 1 -> Transient Notify  : {n1a.InstanceId.ToString()[..8]} != {n1b.InstanceId.ToString()[..8]} (Same? {ReferenceEquals(n1a, n1b)})");
}

using (var scope2 = emailProvider.CreateScope())
{
    var r2 = scope2.ServiceProvider.GetRequiredService<IBookRepository>();
    var s2 = scope2.ServiceProvider.GetRequiredService<ILoanService>();
    Console.WriteLine($"  Scope 2 -> Singleton Repo    : {r2.InstanceId.ToString()[..8]} (Persisted across scopes)");
    Console.WriteLine($"  Scope 2 -> Scoped LoanSvc    : {s2.InstanceId.ToString()[..8]} (New instance in Scope 2)\n");
}

// 2. Execute LoanService with Email Notification
Console.WriteLine("--- [2] Checkout via DI Container (EmailNotificationSender) ---");
using (var scope = emailProvider.CreateScope())
{
    var loanService = scope.ServiceProvider.GetRequiredService<ILoanService>();
    var result = loanService.IssueBook(501, "Abdul Monim (24-ST-055)", "abdul.monim@ptut.edu.pk");
    Console.WriteLine($"  Result -> {result.LoanRef} | {result.BookTitle} | Remaining: {result.RemainingCopies} | Channel: {result.NotificationChannel}");
    Console.WriteLine($"  IDs    -> {result.ServiceInstanceIds}\n");
}

// 3. Swap Notification Implementation to SMS without modifying LoanService
Console.WriteLine("--- [3] Zero-Code-Change Dependency Swap (Email -> SMS) ---");
var smsServices = new ServiceCollection();
smsServices.AddSingleton<IBookRepository, InMemoryBookRepository>();
smsServices.AddScoped<ILoanService, LoanService>();
smsServices.AddTransient<INotificationSender, SmsNotificationSender>();

using var smsProvider = smsServices.BuildServiceProvider();
using (var smsScope = smsProvider.CreateScope())
{
    var loanService = smsScope.ServiceProvider.GetRequiredService<ILoanService>();
    var result = loanService.IssueBook(502, "Abdul Monim (24-ST-055)", "+92-300-5550199");
    Console.WriteLine($"  Result -> {result.LoanRef} | {result.BookTitle} | Remaining: {result.RemainingCopies} | Channel: {result.NotificationChannel}");
    Console.WriteLine($"  IDs    -> {result.ServiceInstanceIds}");
}
