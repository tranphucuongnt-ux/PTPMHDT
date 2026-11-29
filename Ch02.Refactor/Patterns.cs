using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Patterns;

// 1. FACTORY PATTERN
public class GmailNotificationService : INotificationService
{
    public void Send(string recipient, string message) =>
        Console.WriteLine($"Sending Gmail notification to {recipient}: {message}");
}

public class YahooNotificationService : INotificationService
{
    public void Send(string recipient, string message) =>
        Console.WriteLine($"Sending Yahoo notification to {recipient}: {message}");
}

public class SmsNotificationService : INotificationService
{
    public void Send(string recipient, string message) =>
        Console.WriteLine($"Sending SMS notification to {recipient}: {message}");
}

public class GenericNotificationService : INotificationService
{
    public void Send(string recipient, string message) =>
        Console.WriteLine($"Sending generic email to {recipient}: {message}");
}

public class NotificationServiceFactory : INotificationServiceFactory
{
    public INotificationService Create(NotificationChannel channel) => channel switch
    {
        NotificationChannel.Gmail => new GmailNotificationService(),
        NotificationChannel.Yahoo => new YahooNotificationService(),
        NotificationChannel.Sms => new SmsNotificationService(),
        _ => new GenericNotificationService()
    };

    public INotificationService CreateFromEmail(string email)
    {
        if (email.Contains("@gmail.com", StringComparison.OrdinalIgnoreCase))
            return Create(NotificationChannel.Gmail);
        if (email.Contains("@yahoo.com", StringComparison.OrdinalIgnoreCase))
            return Create(NotificationChannel.Yahoo);
        return Create(NotificationChannel.Generic);
    }
}

// 2. STRATEGY PATTERN
public class ConsoleReportStrategy : IReportStrategy
{
    public void Generate(IEnumerable<Club> clubs, IMemberRepository memberRepository)
    {
        foreach (var club in clubs)
        {
            var memberCount = memberRepository.CountByClubId(club.Id);
            Console.WriteLine($"Club: {club.Name} | Members: {memberCount}");
        }
    }
}

public class CsvReportStrategy : IReportStrategy
{
    public void Generate(IEnumerable<Club> clubs, IMemberRepository memberRepository)
    {
        Console.WriteLine("ClubId,ClubName,MemberCount");
        foreach (var club in clubs)
        {
            var memberCount = memberRepository.CountByClubId(club.Id);
            Console.WriteLine($"{club.Id},\"{club.Name}\",{memberCount}");
        }
    }
}

// 3. OBSERVER PATTERN
public class EmailNotifier : IEventObserver
{
    private readonly IMemberRepository _memberRepository;
    private readonly INotificationService _notificationService;

    public EmailNotifier(IMemberRepository memberRepository, INotificationService notificationService)
    {
        _memberRepository = memberRepository;
        _notificationService = notificationService;
    }

    public void OnEventCreated(Event ev, Club club)
    {
        foreach (var m in _memberRepository.GetByClubId(club.Id))
        {
            _notificationService.Send(m.Email, $"New event '{ev.Title}' at {club.Name}");
        }
    }
}

public class LogNotifier : IEventObserver
{
    private readonly IAppLogger _logger;

    public LogNotifier(IAppLogger logger)
    {
        _logger = logger;
    }

    public void OnEventCreated(Event ev, Club club)
    {
        _logger.Log($"Event created: {ev.Title} (Club: {club.Name})");
    }
}