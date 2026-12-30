using System.Numerics;
using Compass.UI;
using Raylib_cs;

namespace Compass;

public class BlankScene : Scene
{
    public BlankScene(Tab tab, string path) : base(tab, path) { }

    private const string Label = "Compass";
    private const string Tip = "Press Ctrl+O to open a file";
    private readonly float TipFontSize = Program.LargeFontSize / 3f;
    public override void Render()
    {
        SetUniformsToDefault();
        DrawDefaultBG();

        Vector2 middle = Raylib.GetScreenCenter();
        middle.X += (SideBar.BarWidth + ActionBar.BarWidth) / 2f;

        Vector2 labelOffset = Raylib.MeasureTextEx(Program.LargeFont, Label, Program.LargeFontSize, Program.FontSpacing) / 2f;
        Vector2 tipOffset = Raylib.MeasureTextEx(Program.LargeFont, Tip, TipFontSize, Program.FontSpacing) / 2f;

        Vector2 labelPosition = middle - labelOffset - new Vector2(0, labelOffset.Y);
        Vector2 tipPosition = middle - tipOffset + new Vector2(0, labelOffset.Y);

        Raylib.DrawTextEx(Program.LargeFont, Label, labelPosition, Program.LargeFontSize, Program.FontSpacing, new Color(100, 100, 108, 120));
        Raylib.DrawTextEx(Program.LargeFont, Tip, tipPosition, TipFontSize, Program.FontSpacing, new Color(100, 100, 108, 120));
    }
    public override void Update() { }
    public override void SetTabLabel() { }
    public override void Destroy() { }
}
