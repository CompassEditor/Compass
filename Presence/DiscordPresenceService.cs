using DiscordRPC;

namespace Compass.Presence;

public sealed class DiscordPresenceService : IDisposable
{
    private readonly DiscordRpcClient Client = new("1587057622585188424");
    private Timestamps StartTime => new(DateTime.UtcNow);

    public DiscordPresenceService()
    {
        Client.Initialize();
        Update("In editor", string.Empty);
    }

    public void Update(string details, string state)
    {
        Client.SetPresence(new RichPresence
        {
            Details = details,
            State = state,
            Timestamps = StartTime,
            Assets = new Assets
            {
                LargeImageKey = "app_logo",
                LargeImageText = "My App"
            }
        });
    }

    public void Dispose()
    {
        Client.Dispose();
    }
}
