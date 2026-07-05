namespace ObservingKitty.Common.Settings;

public class TwitchSettings
{
    public string ClientId { get; set; } = string.Empty;

    public string Secret { get; set; } = string.Empty;

    public string WebhookCallback { get; set; } = string.Empty;

    public string WebhookSecret { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;

    public TwitchSettingsSubSubscriptions[] SubSubscriptions { get; set; } = default!;
}

public class TwitchSettingsSubSubscriptions
{
    public string Type { get; set; } = string.Empty;

    public string Version { get; set; } = string.Empty;

    public Dictionary<string, Dictionary<string, string>> Conditions { get; set; } = default!;
}