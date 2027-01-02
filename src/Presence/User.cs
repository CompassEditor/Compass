using Raylib_cs;

namespace Compass.Presence;

public sealed class User
{
    public string DisplayName { get; private set; } = "User";
    public ulong ID { get; private set; }
    public Color PresenceColour { get; set; } = Theme.Instance.Accent;
}
