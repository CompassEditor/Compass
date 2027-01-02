using Raylib_cs;
using System.Numerics;
using Compass.Config;
using Compass.MapEditor.UI;
using Compass.UI;
using Compass.Math;
using Compass.MapEditor.Tools;

namespace Compass.MapEditor;

public class MapScene : Scene
{
    public MapDocument? MapDocument;
    public ToolSelector ToolSelector;
    public TileSettings TileSettings;
    public CameraWrapper CameraWrapper = new();
    public Tool? ActiveTool;
    public List<Tool> Tools = new();
    public event Action? ActiveToolChanged;
    public bool IsolateSelectedRooms = false;

    public MapScene(Tab tab, Document document) : base(tab, document)
    {
        MapDocument = document as MapDocument;

        TileSettings = new TileSettings(GetTilesetInfos);

        Tools = ToolRegistry.CreateTools(this);
        ToolSelector = new(this);

        SetActiveTool(Tools[0]);
    }

    public override void Update()
    {
        MapDocument?.FinishLoading(this);

        if (MapDocument?.FailedToLoad ?? true)
            return;

        // Runs before everything else in case a keybind modifies some state between updating and rendering
        UpdateKeybinds();

        ToolSelector.Update();
        CameraWrapper.Update(this);

        UpdateRooms();

        ActiveTool?.Update();

        UpdateUniforms();
    }

    public override void Render()
    {
        Raylib.ClearBackground(Color.Black); // In case I ever add custom shader backgrounds (future Dax here: I did)
        DrawDefaultBG();

        if (MapDocument?.FailedToLoad ?? true)
        {
            DrawErrorText();
            return;
        }

        Raylib.BeginMode2D(CameraWrapper.Camera);

        DrawRooms();

        ActiveTool?.RenderPreview();
        MapDocument.CompassMetadata?.DrawComments();

        Raylib.EndMode2D();

        ToolSelector.Render();
    }

    private void UpdateKeybinds()
    {
        if (Input.IsKeyDown(KeyboardKey.LeftAlt) || Input.IsKeyDown(KeyboardKey.RightAlt))
        {
            if (Input.IsKeyPressed(KeyboardKey.C))
            {
                Vector2 mouseScreenPosition = Raylib.GetMousePosition();
                Vector2 mouseWorldPosition = Raylib.GetScreenToWorld2D(mouseScreenPosition, CameraWrapper.Camera);
                MapDocument?.CompassMetadata?.CreateComment(mouseWorldPosition, "Hello!");
            }
        }

        if (Input.IsKeyPressed(KeyboardKey.Tab))
        {
            IsolateSelectedRooms = !IsolateSelectedRooms;

            if (!IsolateSelectedRooms)
                return;

            if (MapDocument?.ActiveRooms.Count == 1)
                Toast.CreateToast(Toast.ToastType.Normal, $"Isolated 1 room");
            else
                Toast.CreateToast(Toast.ToastType.Normal, $"Isolated {MapDocument?.ActiveRooms.Count} rooms");
        }

        if (Input.IsKeyDown(KeyboardKey.LeftShift) || Input.IsKeyDown(KeyboardKey.RightShift))
        {
            if (Input.IsKeyPressed(KeyboardKey.Up))
                SetActiveTool(Tools[
                    int.Clamp(Tools.IndexOf(ActiveTool ?? Tools[0]) - 1, 0, Tools.Count - 1)
                ]);

            if (Input.IsKeyPressed(KeyboardKey.Down))
                SetActiveTool(Tools[
                    int.Clamp(Tools.IndexOf(ActiveTool ?? Tools[0]) + 1, 0, Tools.Count - 1)
                ]);
        }
    }

    private void UpdateRooms()
    {
        List<Room> rooms;

        if (IsolateSelectedRooms)
            rooms = MapDocument?.Rooms.Where(room => MapDocument.ActiveRooms.Contains(room)).ToList() ?? [];
        else
            rooms = MapDocument?.Rooms ?? [];

        foreach (Room room in rooms)
            room.Update();
    }

    private void UpdateUniforms()
    {
        Vector2 bottomLeftWorldPosition = Raylib.GetScreenToWorld2D(new Vector2(0, Raylib.GetScreenHeight()), CameraWrapper.Camera);

        Raylib.SetShaderValue(BackgroundShader, ZoomLoc, CameraWrapper.Camera.Zoom, ShaderUniformDataType.Float);
        Raylib.SetShaderValue(BackgroundShader, CameraPositionLoc, bottomLeftWorldPosition, ShaderUniformDataType.Vec2);
        // Raylib.GetTime() outputs a double, so we need to convert it to a float to prevent the shader from freaking out
        Raylib.SetShaderValue(BackgroundShader, TimeLoc, (float)Raylib.GetTime(), ShaderUniformDataType.Float);
    }

    private void DrawRooms()
    {
        foreach (Room room in MapDocument?.Rooms ?? [])
        {
            // Selected rooms shouldn't be culled imo
            if (!room.Selected && !Raylib.CheckCollisionRecs(room.Bounds, GetVisibleArea()))
                continue;

            if (IsolateSelectedRooms && MapDocument != null && !MapDocument.ActiveRooms.Contains(room))
            {
                room.DrawSilhouette();
                continue;
            }

            room.Render();
        }
    }

    public Rectangle GetVisibleArea()
    {
        Vector2 visibleTopLeft = Raylib.GetScreenToWorld2D(Vector2.Zero, CameraWrapper.Camera);
        Vector2 visibleBottomRight = Raylib.GetScreenToWorld2D(new Vector2(Raylib.GetScreenWidth(), Raylib.GetScreenHeight()), CameraWrapper.Camera);

        return new(
            visibleTopLeft.X,
            visibleTopLeft.Y,
            visibleBottomRight.X - visibleTopLeft.X,
            visibleBottomRight.Y - visibleTopLeft.Y
        );
    }

    public override void Destroy()
    {
        foreach (Room room in MapDocument?.Rooms ?? [])
            room.UnloadResources();
    }

    public Room? GetRoomUnderMouse()
    {
        Vector2 mouseWorld = Raylib.GetScreenToWorld2D(Raylib.GetMousePosition(), CameraWrapper.Camera);
        return MapDocument?.Rooms.FirstOrDefault(room => Raylib.CheckCollisionPointRec(mouseWorld, room.Bounds));
    }

    public IEnumerable<GetTilesetInfos> GetTilesetInfos(TileGrid.Layer layer)
    {
        if (MapDocument?.MapXmls == null)
            return [];

        bool isBackground = layer == TileGrid.Layer.Background;
        TilesetXml xml = isBackground ? MapDocument.MapXmls.BackgroundTiles : MapDocument.MapXmls.ForegroundTiles;

        return xml.GetTilesetInfos(isBackground).OrderBy(info => info.Name, StringComparer.OrdinalIgnoreCase);
    }

    public void SetActiveTool(Tool tool)
    {
        if (ReferenceEquals(ActiveTool, tool))
            return;

        ActiveTool?.OnDeactivated();
        ActiveTool = tool;
        ActiveTool.OnActivated();
        ActiveToolChanged?.Invoke();

        ToolSelector.Refresh();
    }
}
