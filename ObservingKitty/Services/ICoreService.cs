namespace ObservingKitty.Services;

public interface ICoreService
{
    public Task StreamOnlineAsync();

    public Task StreamOfflineAsync();

    public Task ChannelUpdateAsync();

    public Task<TwitchLib.Api.Helix.Models.Streams.GetStreams.Stream?> GetStreamAsync();

    public Task<int?> GetMessageIdFromFileAsync();
}