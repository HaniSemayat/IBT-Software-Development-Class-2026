using AddisEats.Api.Data;
using AddisEats.Api.Notifications;
using AddisEats.Api.Services.Uploads;

namespace AddisEats.Api.Background;

public sealed class NotificationWorker : BackgroundService
{
    private readonly IOrderEventQueue _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<NotificationWorker> _logger;

    public NotificationWorker(
        IOrderEventQueue queue,
        IServiceScopeFactory scopeFactory,
        ILogger<NotificationWorker> logger)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var orderEvent in _queue.ReadAllAsync(stoppingToken))
            {
                try
                {
                    await using var scope = _scopeFactory.CreateAsyncScope();

                    var processor = scope.ServiceProvider
                        .GetRequiredService<OrderNotificationProcessor>();

                    await processor.ProcessOrderAsync(orderEvent, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception exception)
                {
                    _logger.LogError(
                        exception,
                        "Notification job failed. OrderId: {OrderId}",
                        orderEvent.OrderId);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Normal application shutdown.
        }
    }
}

public sealed class OrphanedFileSweeper
{
    private readonly IFileStorage _storage;
    private readonly ILogger<OrphanedFileSweeper> _logger;

    public OrphanedFileSweeper(
        IFileStorage storage,
        ILogger<OrphanedFileSweeper> logger)
    {
        _storage = storage;
        _logger = logger;
    }

    public async Task<int> SweepAsync(CancellationToken cancellationToken)
    {
        var referenced = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var menuItem in MenuStore.Items)
        {
            if (!string.IsNullOrWhiteSpace(menuItem.PhotoStoredName))
                referenced.Add(menuItem.PhotoStoredName);
        }

        foreach (var order in OrderStore.Orders)
        {
            if (!string.IsNullOrWhiteSpace(order.ConfirmationPhotoStoredName))
                referenced.Add(order.ConfirmationPhotoStoredName);
        }

        var deleted = await _storage.DeleteOrphansAsync(
            referenced,
            DateTime.UtcNow.AddHours(-24),
            cancellationToken);

        _logger.LogInformation(
            "Orphaned image sweep completed. Deleted files: {DeletedCount}",
            deleted);

        return deleted;
    }
}

public sealed class OrphanCleanupWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OrphanCleanupWorker> _logger;

    public OrphanCleanupWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<OrphanCleanupWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);

                await using var scope = _scopeFactory.CreateAsyncScope();

                var sweeper = scope.ServiceProvider
                    .GetRequiredService<OrphanedFileSweeper>();

                await sweeper.SweepAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Orphaned image cleanup failed.");
            }
        }
    }
}

public sealed class RestaurantDailyDigestWorker : BackgroundService
{
    private readonly ILogger<RestaurantDailyDigestWorker> _logger;

    public RestaurantDailyDigestWorker(
        ILogger<RestaurantDailyDigestWorker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var timeZone = GetAddisTimeZone();

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);

            var nextRun = now.Date.AddHours(21);

            if (nextRun <= now)
                nextRun = nextRun.AddDays(1);

            var delay = nextRun - now;

            try
            {
                await Task.Delay(delay, stoppingToken);

                var orderCounts = OrderStore.Orders
                    .GroupBy(order => order.RestaurantId)
                    .Select(group => new
                    {
                        RestaurantId = group.Key,
                        OrderCount = group.Count()
                    })
                    .ToArray();

                _logger.LogInformation(
                    "Restaurant daily digest scheduled run completed for {RestaurantCount} restaurants.",
                    orderCounts.Length);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Restaurant daily digest failed.");
            }
        }
    }

    private static TimeZoneInfo GetAddisTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time");
        }
    }
}
