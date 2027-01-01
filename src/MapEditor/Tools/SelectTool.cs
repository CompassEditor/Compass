using Raylib_cs;

namespace Compass.MapEditor.Tools;

public class SelectTool : Tool
{
    public override string Name => "Select";
    public SelectTool() =>
        Icon = Raylib.LoadTexture(Path.Combine(GetToolImageDirectory(), "select.png"));
        
    public override bool HandlesSelection => true;

    public override List<ToolChoice> GetChoices()
    {
        List<ToolChoice> choices = new()
        {
            // new("All", "all"),
            new("All Objects", "all-objs"),
            // new("Foreground Tiles", "fg-tiles"),
            // new("Background Tiles", "bg-tiles"),
            new("Entities", "entities"),
            new("Triggers", "triggers"),
            new("Foreground Decals", "fg-decals"),
            new("Background Decals", "bg-decals"),
        };

        return choices;
    }

    public override void SetChoice(string ID) { }
    public override bool IsActiveID(string ID) => false;
}
