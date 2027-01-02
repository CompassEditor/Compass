using System.Numerics;
using Compass.Math;
using Raylib_cs;

namespace Compass.MapEditor.Tools;

public class SelectTool : Tool
{
    private static readonly string ShaderPath = Path.Combine(AppContext.BaseDirectory, "resources", "shaders", "selection.fs");
    private static readonly Shader Shader = Raylib.LoadShader(null, ShaderPath);
    private static readonly int TimeLoc = Raylib.GetShaderLocation(Shader, "time");
    private record SelectToolChoice(ToolChoice Choice, Func<Object, bool> CheckLegality);

    private List<SelectToolChoice> SelectToolChoices = new()
    {
        new(new("All Objects", "all-objs"), obj => true),
        new(new("Entities", "entities"), obj => obj is Entity),
        new(new("Triggers", "triggers"), obj => obj is Trigger),
        new(new("Foreground Decals", "fg-decals"), obj => obj is Decal { IsForeground: true }),
        new(new("Background Decals", "bg-decals"), obj => obj is Decal { IsForeground: false }),
    };

    public override string Name => "Select";
    private string SelectTypeID = "all-objs";
    public SelectTool() =>
        Icon = Raylib.LoadTexture(Path.Combine(GetToolImageDirectory(), "select.png"));

    public override void SetChoice(string ID) =>
        SelectTypeID = ID;

    public override bool IsActiveID(string ID) =>
        ID == SelectTypeID;

    public override List<ToolChoice> GetChoices()
    {
        List<ToolChoice> choices = new();

        foreach (SelectToolChoice choice in SelectToolChoices)
            choices.Add(choice.Choice);

        return choices;
    }

    private bool SelectingRegion = false;
    private bool TrySelectingRegion = false;
    private Vector2 SelectRegionStart;
    private Vector2 SelectRegionEnd;
    private Vector2 SelectScreenRegionStart;

    private List<Object> SelectedObjects = new();

    private Room[] OldActiveRooms = [];

    public override void Update()
    {
        if (Input.IsMouseButtonReleased(MouseButton.Left) || !OldActiveRooms.SequenceEqual(Scene.ActiveRooms))
        {
            OldActiveRooms = Scene.ActiveRooms.ToArray();
            ClearSelectedObjects();
        }


        Vector2 mouseWorldPosition = Raylib.GetScreenToWorld2D(Raylib.GetMousePosition(), Scene.CameraWrapper.Camera);

        if (Input.IsMouseButtonPressed(MouseButton.Left) && !Input.IsMouseButtonDown(MouseButton.Right))
        {
            TrySelectingRegion = true;
            SelectRegionStart = mouseWorldPosition;
            SelectRegionEnd = mouseWorldPosition;
            SelectScreenRegionStart = Raylib.GetMousePosition();
        }

        if (Input.IsMouseButtonDown(MouseButton.Left) &&
            TrySelectingRegion && Vector2.Distance(SelectScreenRegionStart, Raylib.GetMousePosition()) > 12)
        {
            TrySelectingRegion = false;
            SelectingRegion = true;
        }

        if (SelectingRegion)
        {
            SelectRegionEnd = Vector2.Lerp(SelectRegionEnd, mouseWorldPosition, float.Clamp(Raylib.GetFrameTime() * 60, 0, 1));

            Rectangle rect = new()
            {
                X = MathF.Min(SelectRegionStart.X, SelectRegionEnd.X),
                Y = MathF.Min(SelectRegionStart.Y, SelectRegionEnd.Y),
                Width = MathF.Abs(SelectRegionEnd.X - SelectRegionStart.X),
                Height = MathF.Abs(SelectRegionEnd.Y - SelectRegionStart.Y)
            };

            foreach (Room room in Scene.ActiveRooms)
            {
                Rectangle rect2 = rect;
                rect2.X -= room.Position.X;
                rect2.Y -= room.Position.Y;

                SelectedObjects.Clear();

                foreach (Object obj in room.Objects)
                {
                    if (obj is TileGrid || !SelectToolChoices.First(choice => choice.Choice.ID == SelectTypeID).CheckLegality(obj))
                        continue;

                    obj.Selected = Raylib.CheckCollisionRecs(rect2, obj.SelectionBounds);
                    SelectedObjects.Add(obj);
                }
            }
        }

        // Should happen regardless if input is consumed or not
        if (Raylib.IsMouseButtonReleased(MouseButton.Left))
            SelectingRegion = false;
    }

    public override void RenderPreview()
    {
        if (!SelectingRegion)
            return;

        float zoom = Scene.CameraWrapper.Camera.Zoom;
        float cornerRadius = 5f;
        float lineThickness = 1f;

        Rectangle rect = new()
        {
            X = MathF.Min(SelectRegionStart.X, SelectRegionEnd.X) * zoom,
            Y = MathF.Min(SelectRegionStart.Y, SelectRegionEnd.Y) * zoom,
            Width = MathF.Abs(SelectRegionEnd.X - SelectRegionStart.X) * zoom,
            Height = MathF.Abs(SelectRegionEnd.Y - SelectRegionStart.Y) * zoom
        };

        Rectangle outlineRect = new()
        {
            X = rect.X + lineThickness,
            Y = rect.Y + lineThickness,
            Width = MathF.Max(rect.Width - lineThickness * 2f, 0f),
            Height = MathF.Max(rect.Height - lineThickness * 2f, 0f)
        };

        float fillRoundness = ExtRectangle.GetRoundnessForRadius(rect, cornerRadius);
        float outlineRoundness = ExtRectangle.GetRoundnessForRadius(outlineRect, cornerRadius - lineThickness);

        Rlgl.PushMatrix();
        Rlgl.Scalef(1f / zoom, 1f / zoom, 1f); // Manually scale since world-space coordinates are funky

        Color filler = Theme.Instance.Accent;
        filler.A = 50;

        Raylib.DrawRectangleRounded(rect, fillRoundness, 12, filler);

        if (!Theme.Instance.SolidSelectionOutline)
        {
            Raylib.SetShaderValue(Shader, TimeLoc, (float)Raylib.GetTime(), ShaderUniformDataType.Float);
            Raylib.BeginShaderMode(Shader);
        }
        Raylib.DrawRectangleRoundedLinesEx(outlineRect, outlineRoundness, 12, lineThickness, Theme.Instance.Accent);
        if (!Theme.Instance.SolidSelectionOutline)
            Raylib.EndShaderMode();

        Rlgl.PopMatrix();
    }

    public override void OnDeactivated() =>
        ClearSelectedObjects();

    private void ClearSelectedObjects()
    {
        foreach (Object obj in SelectedObjects)
            obj.Selected = false;

        SelectedObjects.Clear();
    }
}
