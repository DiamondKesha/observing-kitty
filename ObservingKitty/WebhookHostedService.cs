using TwitchLib.EventSub.Core.EventArgs.Channel;
using TwitchLib.EventSub.Core.EventArgs.Stream;
using TwitchLib.EventSub.Webhooks.Core;
using TwitchLib.EventSub.Webhooks.Core.EventArgs;

namespace ObservingKitty;

public class WebhookHostedService(
    ILogger<WebhookHostedService> logger,
    IEventSubWebhooks eventSubWebhooks,
    ICoreService coreService) : IHostedService
{
    private readonly ILogger<WebhookHostedService> _logger = logger;
    private readonly IEventSubWebhooks _eventSubWebhooks = eventSubWebhooks;
    private readonly ICoreService _coreService = coreService;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _eventSubWebhooks.StreamOnline += OnStreamOnlineAsync;
        _eventSubWebhooks.StreamOffline += OnStreamOfflineAsync;
        _eventSubWebhooks.ChannelUpdate += OnChannelUpdateAsync;

        _eventSubWebhooks.Error += OnErrorAsync;
        _eventSubWebhooks.UnknownEventSubNotification += OnUnknownEventSubNotificationAsync;
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _eventSubWebhooks.StreamOnline -= OnStreamOnlineAsync;
        _eventSubWebhooks.StreamOffline -= OnStreamOfflineAsync;
        _eventSubWebhooks.ChannelUpdate -= OnChannelUpdateAsync;

        _eventSubWebhooks.Error -= OnErrorAsync;
        _eventSubWebhooks.UnknownEventSubNotification -= OnUnknownEventSubNotificationAsync;
    }

    private async Task OnStreamOnlineAsync(object? sender, StreamOnlineArgs e) =>
        await _coreService.StreamOnlineAsync();

    private async Task OnStreamOfflineAsync(object? sender, StreamOfflineArgs e) =>
        await _coreService.StreamOfflineAsync();

    private async Task OnChannelUpdateAsync(object? sender, ChannelUpdateArgs e) =>
        await _coreService.ChannelUpdateAsync();


    private async Task OnErrorAsync(object? sender, OnErrorArgs e) =>
        _logger.LogError("Error: {Message}\nReason: {Reason}", e.Message, e.Reason);

    private async Task OnUnknownEventSubNotificationAsync(object? sender, UnknownEventSubNotificationArgs e)
        => _logger.LogWarning("Unknown event: {Type}", e.Payload.Subscription.Type);
}