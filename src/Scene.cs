using System.Numerics;
using Compass.UI;
using Raylib_cs;

namespace Compass;

public abstract class Scene
{
    public Tab Tab;
    public string FilePath;
    public abstract void Update();
    public abstract void Render();
    public abstract void SetTabLabel();
    public abstract void Destroy();

    public EditHistory History = new();
    public bool HasUnsavedChanges =>
        History.IsDirty;

    public static Shader BackgroundShader;
    public static int ZoomLoc;
    public static int CameraPositionLoc;
    public static int ResolutionLoc;
    public static int TimeLoc;
    public static int LightModeLoc;

    public Scene(Tab tab, string path)
    {
        (Tab, FilePath) = (tab, path);
        tab.Scene = this;
    }

    public void UpdateDefaultKeybinds()
    {
        if (Raylib.IsKeyDown(KeyboardKey.LeftControl))
            CtrlCommands();
    }

    private void CtrlCommands()
    {
        if (Raylib.IsKeyPressed(KeyboardKey.Z))
        {
            if (!History.CanUndo)
                Toast.CreateToast(Toast.ToastType.Bad, "End of history");
            else
                History.Undo();
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Y))
        {
            if (!History.CanRedo)
                Toast.CreateToast(Toast.ToastType.Bad, "Beginning of history");
            else
                History.Redo();
        }
    }

    public static void LoadBGShader() =>
        BackgroundShader = Raylib.LoadShader(null, Path.Combine(AppContext.BaseDirectory, Config.EditorConfig.Instance?.BackgroundShader ?? ""));

    public static void GetShaderUniforms()
    {
        // Ideally these should be set beforehand. They're not going to ever change, right? (clueless)
        ZoomLoc = Raylib.GetShaderLocation(BackgroundShader, "zoom");
        CameraPositionLoc = Raylib.GetShaderLocation(BackgroundShader, "cameraPosition");
        ResolutionLoc = Raylib.GetShaderLocation(BackgroundShader, "resolution");
        TimeLoc = Raylib.GetShaderLocation(BackgroundShader, "time");
        LightModeLoc = Raylib.GetShaderLocation(BackgroundShader, "isLightMode");
    }

    private const float DefaultShaderZoom = 3f;
    private static readonly Vector2 DefaultShaderCamPos = Vector2.Zero;
    public static void SetUniformsToDefault()
    {
        Raylib.SetShaderValue(BackgroundShader, ZoomLoc, DefaultShaderZoom, ShaderUniformDataType.Float);
        Raylib.SetShaderValue(BackgroundShader, CameraPositionLoc, DefaultShaderCamPos, ShaderUniformDataType.Vec2);
        Raylib.SetShaderValue(BackgroundShader, ResolutionLoc, new Vector2(Raylib.GetScreenWidth(), Raylib.GetScreenHeight()), ShaderUniformDataType.Vec2);
        Raylib.SetShaderValue(BackgroundShader, TimeLoc, (float)Raylib.GetTime(), ShaderUniformDataType.Float);
        Raylib.SetShaderValue(BackgroundShader, LightModeLoc, Theme.Instance.IsLightMode ? 1 : 0, ShaderUniformDataType.Int);
    }

    public static void DrawDefaultBG()
    {
        Raylib.BeginShaderMode(BackgroundShader);
        Raylib.DrawRectangle(0, 0, Raylib.GetScreenWidth(), Raylib.GetScreenHeight(), Theme.Instance.Canvas);
        Raylib.EndShaderMode();
    }

    public void DrawErrorText()
    {
        Vector2 middle = Raylib.GetScreenCenter();
        middle.X += (SideBar.BarWidth + ActionBar.BarWidth) / 2f;

        Vector2 offset = Raylib.MeasureTextEx(Program.LargeFont, "Failed to load", Program.LargeFontSize, Program.FontSpacing) / 2f;
        middle -= offset;

        Raylib.DrawTextEx(Program.LargeFont, "Failed to load", middle, Program.LargeFontSize, Program.FontSpacing, new Color(150, 150, 150));
    }
}
