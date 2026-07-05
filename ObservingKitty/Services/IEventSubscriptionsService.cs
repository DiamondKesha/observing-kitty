using ObservingKitty.Common.Settings;

namespace ObservingKitty.Services;

public interface IEventSubscriptionsService
{
    public Task RegisterSubSubscriptionsAsync(TwitchSettings twitchSettings);

    public Task RemoveAllSubSubscriptionsAsync(TwitchSettings twitchSettings);
}