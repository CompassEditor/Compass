using Compass.Config;
using Compass.UI;

namespace Compass;

public class Setup : Mode
{
    public Setup()
    {
        UIBuild.BuildSetup();
        Scene.GetShaderUniforms();
        Program.SetToastPositionToCorner();
    }
    public override void Update()
    {
        Interactive.Root?.Update();
        if (EditorConfig.Instance?.CelesteRoot != null)
            EndMode();
    }

    public override void Render()
    {
        Scene.SetUniformsToDefault();
        Scene.DrawDefaultBG();

        Interactive.Root?.Render();
    }

    public override void EndMode()
    {
        EditorConfig.Instance?.Write();
        Program.GoToMode<Greeter>();
    }
}
