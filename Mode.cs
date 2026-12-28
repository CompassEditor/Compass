using Compass.UI;
using Raylib_cs;

namespace Compass;

public abstract class Mode
{
    public abstract void Update();
    public abstract void Render();
    public abstract void EndMode();
    public void Tick()
    {
        Input.Reset();

        Update();

        Raylib.BeginDrawing();
        Render();

        Toast.UpdateToasts();
        Toast.RenderToasts();

        Raylib.EndDrawing();

        Input.ApplyMouseCursor();
    }
}
