using Microsoft.Extensions.Options;
using ObservingKitty.Common.Settings;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace ObservingKitty.Services.Implementations;

public class TelegramService(
    ILogger<TelegramService> logger,
    ITelegramBotClient telegramClient,
    IOptions<TelegramSettings> settings) : ITelegramService
{
    private readonly ILogger<TelegramService> _logger = logger;
    private readonly ITelegramBotClient _telegramClient = telegramClient;
    private readonly TelegramSettings _settings = settings.Value;

    public async Task<int> SendMessageAsync(TwitchLib.Api.Helix.Models.Streams.GetStreams.Stream stream)
    {
        using FileStream fileStream = File.OpenRead(AppDomain.CurrentDomain.BaseDirectory + "kitty.jpg");
        InputFileStream photoFile = InputFile.FromStream(fileStream);
        
        try
        {
            var result = await _telegramClient.SendPhoto(
                chatId: _settings.ChannelId,
                photo: photoFile,
                caption: $"<b>запустился стрим</b>\n\n" +
                         $"🎮 текущая категория: <b>{stream.GameName}</b>\n",
                parseMode: Telegram.Bot.Types.Enums.ParseMode.Html,
                replyMarkup: new InlineKeyboardButton(
                    "открыть стрим", $"https://www.twitch.tv/{stream.UserName}")
                { Style = KeyboardButtonStyle.Primary });

            return result.MessageId;
        }
        catch (Exception ex)
        {
            _logger.LogError("Error: {Message}", ex.Message);
        }

        return -1;
    }

    public async Task UpdateMessageAsync(int messageId, TwitchLib.Api.Helix.Models.Streams.GetStreams.Stream stream)
    {
        try
        {
            await _telegramClient.EditMessageCaption(
                chatId: _settings.ChannelId,
                messageId: messageId,
                caption: $"<b>запустился стрим</b>\n\n" +
                         $"🎮 текущая категория: <b>{stream.GameName}</b>\n",
                parseMode: Telegram.Bot.Types.Enums.ParseMode.Html,
                replyMarkup: new InlineKeyboardButton(
                    "открыть стрим", $"https://www.twitch.tv/{stream.UserName}")
                { Style = KeyboardButtonStyle.Primary });
        }
        catch (Exception ex)
        {
            _logger.LogError("Error: {Message}", ex.Message);
        }
    }

    public async Task RemoveMessageAsync(int messageId)
    {
        try
        {
            await _telegramClient.DeleteMessage(_settings.ChannelId, messageId);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error: {Message}", ex.Message);
        }
    }
}