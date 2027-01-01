using Raylib_cs;

namespace Compass.MapEditor.Tools;

public class PlacementTool : Tool
{
    public override string Name => "Placement";

    public override List<ToolChoice> GetChoices() =>
        new();

    public PlacementTool() =>
        Icon = Raylib.LoadTexture(Path.Combine(GetToolImageDirectory(), "placement.png"));

    public override void SetChoice(string ID) { }

    public override bool IsActiveID(string ID) => false;
}
