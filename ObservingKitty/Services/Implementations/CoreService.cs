using Microsoft.Extensions.Options;
using ObservingKitty.Common.Settings;
using TwitchLib.Api.Interfaces;

namespace ObservingKitty.Services.Implementations;

public class CoreService(
    ITwitchAPI twitchAPI,
    ITelegramService telegramService,
    IOptions<TwitchSettings> twitchSettings) : ICoreService
{
    private readonly ITwitchAPI _twitchAPI = twitchAPI;
    private readonly ITelegramService _telegramService = telegramService;

    private readonly TwitchSettings _twitchSettings = twitchSettings.Value;

    private readonly string _cacheFileMessageId = AppDomain.CurrentDomain.BaseDirectory + "lastMessage.txt";

    public async Task StreamOnlineAsync()
    {
        var stream = await GetStreamAsync();
        if (stream is null) return;

        int messageId = await _telegramService.SendMessageAsync(stream);
        if (messageId == -1) return;

        await File.WriteAllTextAsync(_cacheFileMessageId, messageId.ToString());
    }

    public async Task StreamOfflineAsync()
    {
        int? messageId = await GetMessageIdFromFileAsync();
        if (messageId is null) return;

        await _telegramService.RemoveMessageAsync((int)messageId);
        await File.WriteAllTextAsync(_cacheFileMessageId, "");
    }

    public async Task ChannelUpdateAsync()
    {
        var stream = await GetStreamAsync();
        if (stream is null) return;

        int? messageId = await GetMessageIdFromFileAsync();
        if (messageId is null) return;

        await _telegramService.UpdateMessageAsync((int)messageId, stream);
    }

    public async Task<TwitchLib.Api.Helix.Models.Streams.GetStreams.Stream?> GetStreamAsync()
    {
        var response = await _twitchAPI.Helix.Streams.GetStreamsAsync(userIds: [_twitchSettings.UserId]);

        if (response is null || response.Streams.Length == 0) return null;

        var stream = response.Streams.FirstOrDefault();

        return stream;
    }

    public async Task<int?> GetMessageIdFromFileAsync()
    {
        if (!File.Exists(_cacheFileMessageId)) return null;
        string messageId = await File.ReadAllTextAsync(_cacheFileMessageId);

        if (string.IsNullOrWhiteSpace(messageId) ||
            !int.TryParse(messageId, out int messageIdAsInteger)) return null;

        return messageIdAsInteger;
    }
}