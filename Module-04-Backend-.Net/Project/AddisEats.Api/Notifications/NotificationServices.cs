using System.Collections.Concurrent;
using System.Threading.Channels;
using System.Globalization;
using System.Net;
using System.Text;
using AddisEats.Api.Data;
using AddisEats.Api.Models;

namespace AddisEats.Api.Notifications;

public sealed record EmailMessage(
    string To,
    string Subject,
    string HtmlBody,
    string TextBody);

public sealed record Notification(
    string IdempotencyKey,
    string Kind,
    string Recipient,
    string Subject,
    string HtmlBody,
    string TextBody);

public sealed record OrderPlaced(int OrderId, DateTime OccurredAtUtc);

public interface IEmailSender
{
    Task<AddisEats.Api.Common.Result<string>> SendAsync(
        EmailMessage message,
        CancellationToken cancellationToken = default);
}

public interface INotificationChannel
{
    string Name { get; }
    bool CanHandle(string recipient);
    Task<AddisEats.Api.Common.Result<string>> SendAsync(
        Notification notification,
        CancellationToken cancellationToken = default);
}

public interface IOrderEventQueue
{
    void Publish(OrderPlaced orderPlaced);
    bool TryDequeue(out OrderPlaced? orderPlaced);
    IAsyncEnumerable<OrderPlaced> ReadAllAsync(CancellationToken cancellationToken);
}

public sealed class OrderEventQueue : IOrderEventQueue
{
    private readonly Channel<OrderPlaced> _channel;
    private readonly ILogger<OrderEventQueue> _logger;

    public OrderEventQueue(ILogger<OrderEventQueue> logger)
    {
        _logger = logger;

        _channel = Channel.CreateBounded<OrderPlaced>(
            new BoundedChannelOptions(1000)
            {
                FullMode = BoundedChannelFullMode.Wait,
                SingleReader = true,
                SingleWriter = false
            });
    }

    public void Publish(OrderPlaced orderPlaced)
    {
        if (!_channel.Writer.TryWrite(orderPlaced))
        {
            _logger.LogError(
                "Notification queue is full. OrderId: {OrderId}",
                orderPlaced.OrderId);
        }
    }

    public bool TryDequeue(out OrderPlaced? orderPlaced)
        => _channel.Reader.TryRead(out orderPlaced);

    public IAsyncEnumerable<OrderPlaced> ReadAllAsync(
        CancellationToken cancellationToken)
        => _channel.Reader.ReadAllAsync(cancellationToken);
}
public sealed class FileEmailSender : IEmailSender
{
    private readonly string _outbox;
    private readonly ILogger<FileEmailSender> _logger;

    public FileEmailSender(
        IWebHostEnvironment environment,
        ILogger<FileEmailSender> logger)
    {
        _outbox = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AddisEats", "email-outbox");

        _logger = logger;
        Directory.CreateDirectory(_outbox);
    }

    public async Task<AddisEats.Api.Common.Result<string>> SendAsync(
        EmailMessage message,
        CancellationToken cancellationToken = default)
    {
        if (!message.To.EndsWith("@example.com", StringComparison.OrdinalIgnoreCase))
        {
            return AddisEats.Api.Common.Result<string>.Fail(
                "UNSAFE_RECIPIENT",
                "Development email recipients must use example.com.",
                400);
        }

        var id = Guid.NewGuid().ToString("N");
        var safeSubject = CleanHeader(message.Subject);
        var content = new StringBuilder()
            .AppendLine("To: " + message.To)
            .AppendLine("Subject: " + safeSubject)
            .AppendLine("Content-Type: multipart/alternative")
            .AppendLine()
            .AppendLine("---- TEXT ----")
            .AppendLine(message.TextBody)
            .AppendLine()
            .AppendLine("---- HTML ----")
            .AppendLine(message.HtmlBody)
            .ToString();

        var path = Path.Combine(_outbox, id + ".eml");
        await File.WriteAllTextAsync(path, content, Encoding.UTF8, cancellationToken);

        _logger.LogInformation(
            "Development email written to outbox. MessageId: {MessageId}",
            id);

        return AddisEats.Api.Common.Result<string>.Ok(id);
    }

    private static string CleanHeader(string value)
    {
        var cleaned = new string(value
            .Where(c => !char.IsControl(c))
            .ToArray());

        return cleaned.Replace("\r", "").Replace("\n", "").Trim();
    }
}

public sealed class FileSmsChannel : INotificationChannel
{
    private readonly string _outbox;

    public FileSmsChannel()
    {
        _outbox = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AddisEats", "sms-outbox");

        Directory.CreateDirectory(_outbox);
    }

    public string Name => "File SMS";

    public bool CanHandle(string recipient)
        => recipient.StartsWith("09", StringComparison.Ordinal)
        || recipient.StartsWith("07", StringComparison.Ordinal)
        || recipient.StartsWith("+2519", StringComparison.Ordinal)
        || recipient.StartsWith("+2517", StringComparison.Ordinal);

    public async Task<AddisEats.Api.Common.Result<string>> SendAsync(
        Notification notification,
        CancellationToken cancellationToken = default)
    {
        var id = Guid.NewGuid().ToString("N");
        var text = StripMarkup(notification.TextBody);

        var path = Path.Combine(_outbox, id + ".txt");
        await File.WriteAllTextAsync(
            path,
            $"To: {notification.Recipient}{Environment.NewLine}{text}",
            cancellationToken);

        return AddisEats.Api.Common.Result<string>.Ok(id);
    }

    private static string StripMarkup(string value)
    {
        var output = new StringBuilder();
        var insideTag = false;

        foreach (var character in value)
        {
            if (character == '<') { insideTag = true; continue; }
            if (character == '>') { insideTag = false; continue; }

            if (!insideTag && !char.IsControl(character))
                output.Append(character);
        }

        return output.ToString();
    }
}

public sealed class FileEmailChannel : INotificationChannel
{
    private readonly IEmailSender _sender;

    public FileEmailChannel(IEmailSender sender) => _sender = sender;

    public string Name => "File email";

    public bool CanHandle(string recipient)
        => recipient.EndsWith("@example.com", StringComparison.OrdinalIgnoreCase);

    public Task<AddisEats.Api.Common.Result<string>> SendAsync(
        Notification notification,
        CancellationToken cancellationToken = default)
        => _sender.SendAsync(
            new EmailMessage(
                notification.Recipient,
                notification.Subject,
                notification.HtmlBody,
                notification.TextBody),
            cancellationToken);
}

public sealed class NotificationPreference
{
    public int UserId { get; set; }
    public string Kind { get; set; } = "";
    public bool EmailEnabled { get; set; }
    public bool SmsEnabled { get; set; }
    public bool MarketingOptIn { get; set; }
}

public static class NotificationPreferenceStore
{
    public static readonly List<NotificationPreference> Preferences = new();
}

public sealed record DeadLetter(
    string IdempotencyKey,
    string Channel,
    string ErrorCode,
    DateTime FailedAtUtc);

public static class DeadLetterStore
{
    public static readonly List<DeadLetter> Messages = new();
}

public sealed class NotificationTemplateRenderer
{
    private readonly IWebHostEnvironment _environment;

    public NotificationTemplateRenderer(IWebHostEnvironment environment)
        => _environment = environment;

    public async Task<(string Html, string Text)> RenderOrderConfirmedAsync(
        Order order,
        CancellationToken cancellationToken = default)
    {
        var directory = Path.Combine(
            _environment.ContentRootPath,
            "Notifications", "Templates");

        var htmlTemplate = await File.ReadAllTextAsync(
            Path.Combine(directory, "order-confirmed.en.html"),
            cancellationToken);

        var textTemplate = await File.ReadAllTextAsync(
            Path.Combine(directory, "order-confirmed.en.txt"),
            cancellationToken);

        var reference = $"AE-{order.Id:D4}";
        var total = order.TotalEtb.ToString("N2", CultureInfo.InvariantCulture) + " ETB";
        var localTime = FormatAddisTime(DateTime.UtcNow);

        var html = htmlTemplate
            .Replace("{{reference}}", WebUtility.HtmlEncode(reference))
            .Replace("{{total}}", WebUtility.HtmlEncode(total))
            .Replace("{{time}}", WebUtility.HtmlEncode(localTime));

        var text = textTemplate
            .Replace("{{reference}}", reference)
            .Replace("{{total}}", total)
            .Replace("{{time}}", localTime);

        return (html, text);
    }

    public static string FormatAddisTime(DateTime utc)
    {
        TimeZoneInfo zone;

        try
        {
            zone = TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time");
        }
        catch (TimeZoneNotFoundException)
        {
            zone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa");
        }

        var local = TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.SpecifyKind(utc, DateTimeKind.Utc), zone);

        return local.ToString("HH:mm, d MMMM yyyy", CultureInfo.InvariantCulture);
    }
}

public sealed class NotificationDispatcher
{
    private readonly IEnumerable<INotificationChannel> _channels;
    private readonly ILogger<NotificationDispatcher> _logger;

    public NotificationDispatcher(
        IEnumerable<INotificationChannel> channels,
        ILogger<NotificationDispatcher> logger)
    {
        _channels = channels;
        _logger = logger;
    }

    public async Task DispatchAsync(
        Notification notification,
        CancellationToken cancellationToken = default)
    {
        foreach (var channel in _channels.Where(
            channel => channel.CanHandle(notification.Recipient)))
        {
            var succeeded = false;

            for (var attempt = 1; attempt <= 5; attempt++)
            {
                try
                {
                    var result = await channel.SendAsync(
                        notification, cancellationToken);

                    if (result.IsSuccess)
                    {
                        succeeded = true;
                        break;
                    }

                    var error = result.Error!;
                    var transient = error.Status == 429 || error.Status == 503;

                    if (!transient)
                    {
                        DeadLetterStore.Messages.Add(new DeadLetter(
                            notification.IdempotencyKey,
                            channel.Name,
                            error.Code,
                            DateTime.UtcNow));
                        break;
                    }
                }
                catch (Exception exception) when (
                    exception is TimeoutException ||
                    exception is TaskCanceledException)
                {
                    if (attempt == 5)
                    {
                        DeadLetterStore.Messages.Add(new DeadLetter(
                            notification.IdempotencyKey,
                            channel.Name,
                            "TRANSIENT_RETRIES_EXHAUSTED",
                            DateTime.UtcNow));
                        break;
                    }
                }

                if (attempt < 5)
                {
                    var delay = TimeSpan.FromSeconds(Math.Pow(2, attempt - 1));
                    await Task.Delay(delay, cancellationToken);
                }
            }

            if (!succeeded)
            {
                _logger.LogWarning(
                    "Notification delivery did not complete. Key: {IdempotencyKey}; Channel: {Channel}",
                    notification.IdempotencyKey,
                    channel.Name);
            }
        }
    }
}

public sealed class OrderNotificationProcessor
{
    private readonly IOrderEventQueue _queue;
    private readonly NotificationDispatcher _dispatcher;
    private readonly NotificationTemplateRenderer _renderer;
    private readonly ILogger<OrderNotificationProcessor> _logger;

    public OrderNotificationProcessor(
        IOrderEventQueue queue,
        NotificationDispatcher dispatcher,
        NotificationTemplateRenderer renderer,
        ILogger<OrderNotificationProcessor> logger)
    {
        _queue = queue;
        _dispatcher = dispatcher;
        _renderer = renderer;
        _logger = logger;
    }

    public async Task ProcessOrderAsync(
        OrderPlaced orderEvent,
        CancellationToken cancellationToken = default)
    {
        var order = OrderStore.Orders.FirstOrDefault(
            item => item.Id == orderEvent.OrderId);

        if (order is null)
        {
            _logger.LogWarning(
                "Notification job references a missing order. OrderId: {OrderId}",
                orderEvent.OrderId);
            return;
        }

        var rendered = await _renderer.RenderOrderConfirmedAsync(
            order, cancellationToken);

        var customerEmail = new Notification(
            $"order-placed-{order.Id}-customer-email",
            "OrderPlaced",
            $"customer-{order.CustomerId}@example.com",
            "Your Addis Eats order is confirmed",
            rendered.Html,
            rendered.Text);

        await _dispatcher.DispatchAsync(customerEmail, cancellationToken);

        var restaurantEmail = new Notification(
            $"order-placed-{order.Id}-restaurant-email",
            "OrderPlaced",
            $"restaurant-{order.RestaurantId}@example.com",
            "A new Addis Eats order has been placed",
            rendered.Html,
            rendered.Text);

        await _dispatcher.DispatchAsync(restaurantEmail, cancellationToken);

        _logger.LogInformation(
            "Order notification event processed. OrderId: {OrderId}",
            order.Id);
    }
    public async Task<int> ProcessPendingAsync(
        CancellationToken cancellationToken = default)
    {
        var processed = 0;

        while (_queue.TryDequeue(out var orderEvent))
        {
            if (orderEvent is null) continue;

            var order = OrderStore.Orders.FirstOrDefault(
                item => item.Id == orderEvent.OrderId);

            if (order is null) continue;

            var rendered = await _renderer.RenderOrderConfirmedAsync(
                order, cancellationToken);

            var customerEmail = new Notification(
                $"order-placed-{order.Id}-customer-email",
                "OrderPlaced",
                $"customer-{order.CustomerId}@example.com",
                "Your Addis Eats order is confirmed",
                rendered.Html,
                rendered.Text);

            await _dispatcher.DispatchAsync(customerEmail, cancellationToken);

            var restaurantEmail = new Notification(
                $"order-placed-{order.Id}-restaurant-email",
                "OrderPlaced",
                $"restaurant-{order.RestaurantId}@example.com",
                "A new Addis Eats order has been placed",
                rendered.Html,
                rendered.Text);

            await _dispatcher.DispatchAsync(restaurantEmail, cancellationToken);

            _logger.LogInformation(
                "Order notification event processed. OrderId: {OrderId}",
                order.Id);

            processed++;
        }

        return processed;
    }
}


