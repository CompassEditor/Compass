using System.Numerics;
using Compass.Math;
using Raylib_cs;

namespace Compass.MapEditor;

public class CameraWrapper
{
    public DVector2 Target = new();
    public Camera2D Camera = new()
    {
        Zoom = 1f,
        Target = Vector2.Zero
    };

    private bool Panning = false;
    private bool TryPanning = false;
    private const int MinimumZoom = -16;
    private const int MaximumZoom = 14;
    private const float ScrollStep = 1.5f;
    private Vector2 MousePosOnPan;
    private float Scroll = 1;
    private float TargetScroll = 1;

    public void Update(MapScene parent)
    {
        Vector2 screenCenter = Raylib.GetScreenCenter();
        Camera.Offset = screenCenter;

        float scroll = Input.GetMouseWheelMove();

        float previousZoom = Camera.Zoom;

        TargetScroll = float.Clamp(TargetScroll + scroll, MinimumZoom, MaximumZoom);
        Scroll = float.Lerp(Scroll, TargetScroll, float.Clamp(Raylib.GetFrameTime() * 30, 0, 1));
        Camera.Zoom = float.Pow(ScrollStep, Scroll);

        if (!Panning)
        {
            Vector2 mouseFromCenter = Raylib.GetMousePosition() - screenCenter;
            DVector2 zoomOffset = mouseFromCenter * (1f / previousZoom - 1f / Camera.Zoom);
            Target += zoomOffset;
            Camera.Target = (Vector2)Target;
        }
        Camera.Offset = screenCenter;

        if (Input.IsMouseButtonPressed(MouseButton.Right))
        {
            MousePosOnPan = Raylib.GetMousePosition();

            TryPanning = true;
        }

        if (Raylib.IsMouseButtonReleased(MouseButton.Right))
        {
            Raylib.EnableCursor();
            Raylib.SetMousePosition((int)MousePosOnPan.X, (int)MousePosOnPan.Y);

            TryPanning = false;
            Panning = false;
        }

        if (TryPanning &&
            Vector2.Distance(MousePosOnPan, Raylib.GetMousePosition()) > 12)
        {
            Raylib.DisableCursor();
            TryPanning = false;
            Panning = true;
        }

        if (Panning)
        {
            // Should be using double vectors, since large maps (such as 9D) can start to have a jittery camera otherwise
            DVector2 offset = -Raylib.GetMouseDelta() / Camera.Zoom * 2f;
            Target += offset;
            Camera.Target = (Vector2)Target;
            Raylib.SetMousePosition((int)MousePosOnPan.X, (int)MousePosOnPan.Y);
        }
    }
}
