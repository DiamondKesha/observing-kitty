using Microsoft.Extensions.Options;
using ObservingKitty.Common.Settings;

namespace ObservingKitty;

public class EventSubscriptionUpdaterBackgroundService(
    ILogger<EventSubscriptionUpdaterBackgroundService> logger,
    IEventSubscriptionsService subscriptionsService,
    ICoreService coreService,
    IOptions<TwitchSettings> twitchSettings) : BackgroundService
{
    private readonly ILogger<EventSubscriptionUpdaterBackgroundService> _logger = logger;
    private readonly IEventSubscriptionsService _subscriptionsService = subscriptionsService;
    private readonly ICoreService _coreService = coreService;

    private readonly TwitchSettings _twitchSettings = twitchSettings.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("removing and registering new subscriptions for webhooks.");
            await _subscriptionsService.RemoveAllSubSubscriptionsAsync(_twitchSettings);
            await _subscriptionsService.RegisterSubSubscriptionsAsync(_twitchSettings);

            var stream = await _coreService.GetStreamAsync();
            var messageId = await _coreService.GetMessageIdFromFileAsync();

            if (stream is not null && messageId is null)
                await _coreService.StreamOnlineAsync();

            if (stream is null && messageId is not null)
                await _coreService.StreamOfflineAsync();

            _logger.LogInformation("subscriptions for webhooks successfully registered.");
            await Task.Delay(TimeSpan.FromDays(3), stoppingToken);
        }
    }
}