namespace ObservingKitty.Services;

public interface ITelegramService
{
    public Task<int> SendMessageAsync(TwitchLib.Api.Helix.Models.Streams.GetStreams.Stream stream);

    public Task UpdateMessageAsync(int messageId, TwitchLib.Api.Helix.Models.Streams.GetStreams.Stream stream);

    public Task RemoveMessageAsync(int messageId);
}