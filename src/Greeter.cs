using Compass.Config;
using Compass.UI;
using Raylib_cs;

namespace Compass;

public class Greeter : Mode
{
    public static Task? LoadingTask;
    public Greeter()
    {
        UIBuild.BuildGreeter();
        Scene.GetShaderUniforms();
        Program.SetToastPositionToCorner();
        LoadingTask = Task.Run(() => AssetLoader.LoadEverything());
    }
    public override void Update()
    {
        Interactive.Root?.Update();

        if (LoadingTask is { IsCompleted: true })
            EndMode();
    }

    public override void Render()
    {
        Scene.SetUniformsToDefault();
        Scene.DrawDefaultBG();

        Interactive.Root?.Render();
        Program.DrawBusy(0);
    }

    public override void EndMode()
    {
        Program.GoToMode<Workspace>();
    }
}
