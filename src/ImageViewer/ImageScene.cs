using System.Numerics;
using Compass.UI;
using Raylib_cs;

namespace Compass.ImageViewer;

public class ImageScene : Scene
{
    public Texture2D Image;
    public CameraWrapper CameraWrapper = new()
    {
        MinimumZoom = -8
    };
    public ImageScene(Tab tab, string path) : base(tab, path)
    {
        SetTabLabel();
        Image = Raylib.LoadTexture(path);
    }

    public override void SetTabLabel() =>
        Tab?.TabLabel = Path.GetFileName(FilePath);
    public override void Update()
    {
        CameraWrapper.Update(this);
    }
    public override void Render()
    {
        UpdateUniforms();
        Raylib.ClearBackground(Color.Black);
        DrawDefaultBG();

        Raylib.BeginMode2D(CameraWrapper.Camera);

        Vector2 half = Image.Dimensions / 2f;
        Rectangle rect = new()
        {
            X = -half.X,
            Y = -half.Y,
            Width = Image.Dimensions.X,
            Height = Image.Dimensions.Y,
        };

        Color baseColour = Theme.Instance.Surface;
        baseColour.A = 60;

        Raylib.DrawRectangleRec(rect, baseColour);
        Raylib.DrawTextureEx(Image, -half, 0, 1, Color.White);
        Raylib.DrawRectangleLinesEx(rect, 1f / CameraWrapper.Camera.Zoom, Theme.Instance.Outline);

        Raylib.EndMode2D();

        string zoomText = $"{float.Round(CameraWrapper.Camera.Zoom * 100)}%";
        Vector2 textSize = Raylib.MeasureTextEx(Program.LargeFont, zoomText, Program.LargeFontSize / 3f, Program.FontSpacing);
        Vector2 textPosition = new(
            Raylib.GetScreenWidth() - textSize.X - 8,
            TabBar.BarHeight + TabBar.BarPadding + 8
        );

        Raylib.DrawTextEx(Program.LargeFont, zoomText, textPosition, Program.LargeFontSize / 3f, Program.FontSpacing, Theme.Instance.DarkText);
    }
    private void UpdateUniforms()
    {
        Vector2 bottomLeftWorldPosition = Raylib.GetScreenToWorld2D(new Vector2(0, Raylib.GetScreenHeight()), CameraWrapper.Camera);

        Raylib.SetShaderValue(BackgroundShader, ZoomLoc, CameraWrapper.Camera.Zoom, ShaderUniformDataType.Float);
        Raylib.SetShaderValue(BackgroundShader, CameraPositionLoc, bottomLeftWorldPosition, ShaderUniformDataType.Vec2);
        Raylib.SetShaderValue(BackgroundShader, TimeLoc, (float)Raylib.GetTime(), ShaderUniformDataType.Float);
    }
    public override void Destroy() =>
        Raylib.UnloadTexture(Image);
}
