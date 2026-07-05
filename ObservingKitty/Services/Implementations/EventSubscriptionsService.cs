using ObservingKitty.Common.Settings;
using TwitchLib.Api.Helix.Models.EventSub;
using TwitchLib.Api.Interfaces;

namespace ObservingKitty.Services.Implementations;

public class EventSubscriptionsService(ITwitchAPI twitchAPI) : IEventSubscriptionsService
{
    private readonly ITwitchAPI _twitchAPI = twitchAPI;

    public async Task RegisterSubSubscriptionsAsync(TwitchSettings twitchSettings)
    {
        foreach (var item in twitchSettings.SubSubscriptions)
        {
            Dictionary<string, string> conditions = new();

            foreach (var condition in item.Conditions)
            {
                if (!condition.Value.TryGetValue("Key", out string? key) ||
                    !condition.Value.TryGetValue("Value", out string? value)) continue;

                conditions.Add(key!, value!);
            }

            await _twitchAPI.Helix.EventSub.CreateEventSubSubscriptionAsync(
                type: item.Type,
                version: item.Version,
                condition: conditions,
                method: TwitchLib.Api.Core.Enums.EventSubTransportMethod.Webhook,
                webhookCallback: twitchSettings.WebhookCallback,
                webhookSecret: twitchSettings.WebhookSecret
          );
        }
    }

    public async Task RemoveAllSubSubscriptionsAsync(TwitchSettings twitchSettings)
    {
        var response = await _twitchAPI.Helix.EventSub.GetEventSubSubscriptionsAsync(
            new GetEventSubSubscriptionsRequest() { UserId = twitchSettings.UserId });

        if (response is null || response.Subscriptions.Length == 0) return;

        foreach (var subscription in response.Subscriptions)
            await _twitchAPI.Helix.EventSub.DeleteEventSubSubscriptionAsync(subscription.Id);
    }
}