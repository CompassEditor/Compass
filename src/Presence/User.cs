using Raylib_cs;

namespace Compass.Presence;

public sealed class User
{
    public string DisplayName { get; private set; } = "User";
    public bool IsPrimaryUser { get; set; } = false;
    public string IPAddress { get; private set; } = "127.0.0.1"; // Local network IPs only!!! >:(
    public ulong ID { get; private set; }
    public Color PresenceColour { get; set; } = Theme.Instance.Accent;
}
