using System.Numerics;
using Raylib_cs;

namespace Compass.Presence;

public class SelectRegion : IPresenceState
{
    public string? File { get; set; }
    private Vector2 InitialCursorPosition;
    private Scene Scene;

    public SelectRegion(Vector2 initialCursorPosition, Scene scene) =>
        (InitialCursorPosition, Scene) = (initialCursorPosition, scene);
}
