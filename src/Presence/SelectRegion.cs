using System.Numerics;
using Raylib_cs;

namespace Compass.Presence;

public class SelectRegion : IPresenceState
{
    public string? File { get; set; }
    public Vector2 Start { get; private set; }
    public Vector2 End { get; private set; }
}
