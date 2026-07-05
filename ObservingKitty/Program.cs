using ObservingKitty.Common.Settings;
using ObservingKitty.Services.Implementations;
using Telegram.Bot;
using TwitchLib.Api;
using TwitchLib.Api.Core;
using TwitchLib.Api.Interfaces;
using TwitchLib.EventSub.Webhooks.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddLogging(builder => builder.AddConsole());

builder.Services.Configure<TwitchSettings>(builder.Configuration.GetSection("TwitchSettings"));
builder.Services.Configure<TelegramSettings>(builder.Configuration.GetSection("TelegramSettings"));

TwitchSettings twitchSettings = builder.Configuration.GetSection("TwitchSettings").Get<TwitchSettings>() ?? throw new Exception($"TwitchSettings configuration not found.");
TelegramSettings telegramSettings = builder.Configuration.GetSection("TelegramSettings").Get<TelegramSettings>() ?? throw new Exception($"TelegramSettings configuration not found.");

builder.Services.AddSingleton<ITelegramService, TelegramService>();
builder.Services.AddSingleton<IEventSubscriptionsService, EventSubscriptionsService>();
builder.Services.AddSingleton<ICoreService, CoreService>();

builder.Services.AddSingleton<ITwitchAPI>(x => new TwitchAPI(settings: new ApiSettings()
{
    ClientId = twitchSettings.ClientId,
    Secret = twitchSettings.Secret
}));

builder.Services.AddTwitchLibEventSubWebhooks(config =>
{
    config.CallbackPath = new Uri(twitchSettings.WebhookCallback).PathAndQuery;
    config.Secret = twitchSettings.WebhookSecret;
    config.EnableLogging = true;
});

builder.Services.AddHttpClient("telegram_bot_client").RemoveAllLoggers()
    .AddTypedClient<ITelegramBotClient>((httpClient, sp) =>
    {
        TelegramBotClientOptions options = new(telegramSettings.Token);

        return new TelegramBotClient(options, httpClient);
    });


builder.Services.AddHostedService<WebhookHostedService>();
builder.Services.AddHostedService<EventSubscriptionUpdaterBackgroundService>();

var app = builder.Build();

app.UseTwitchLibEventSubWebhooks();

app.Run();