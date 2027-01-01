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
    public ToolSelector ToolSelector;
    public CompassMetadata? CompassMetadata;
    public EverestMeta? EverestMeta;
    public TileSettings TileSettings;
    public CameraWrapper CameraWrapper = new();
    public Root? Map;
    public List<Room> Rooms = new();
    public List<Room> ActiveRooms = new();
    public MapXmls? MapXmls;
    public bool FailedToLoad = false;
    public bool IsolateSelectedRooms = false;
    public Tool? ActiveTool;
    public List<Tool> Tools = new();
    public event Action? ActiveToolChanged;

    private Task? LoadTask;

    public MapScene(Tab tab, string path) : base(tab, path)
    {
        SetTabLabel();
        LoadTask = Task.Run(() => Load(path));

        TileSettings = new TileSettings(GetTilesetInfos);

        Tools = ToolRegistry.CreateTools(this);
        ToolSelector = new(this);

        SetActiveTool(Tools[0]);
    }

    private async Task Load(string path)
    {
        Tab.Busy = true;
        Toast.CreateToast(Toast.ToastType.Normal, $"Opening: {path}");
        Map = MapSerialiser.DeserialiseFile(path, out var output);

        FailedToLoad = output != MapSerialiser.SerialiserOutput.OK;

        if (!FailedToLoad)
            return;

        switch (output)
        {
            case MapSerialiser.SerialiserOutput.MALFORMED:
                Toast.CreateToast(Toast.ToastType.VeryBad, "Failed to load map: Malformed data");
                break;

            case MapSerialiser.SerialiserOutput.NOT_A_MAP:
                Toast.CreateToast(Toast.ToastType.VeryBad, "Failed to load map: Not a map");
                break;

            default:
                Toast.CreateToast(Toast.ToastType.VeryBad, "Failed to load map");
                break;
        }
    }

    private void FinishLoading()
    {
        if (LoadTask is not { IsCompleted: true })
            return;

        Tab.Busy = false;

        Task completedTask = LoadTask;
        LoadTask = null;

        if (FailedToLoad)
            return;

        completedTask.GetAwaiter().GetResult();

        // Raylib needs these on the main thread because "graphics"
        MapXmls = new(EditorConfig.Instance!.CelesteRoot!);

        TileSettings.RefreshMaterials();
        ToolSelector.Refresh();

        GetEmbeddedMetadata();
        CreateRooms();
    }
    public override void SetTabLabel() =>
        Tab?.TabLabel = Path.GetFileName(FilePath) ?? "Map";

    private void GetEmbeddedMetadata()
    {
        Element? compassMetaElement = Map?.GetOrCreateChild("CompassEditor");
        if (compassMetaElement != null)
        {
            CompassMetadata = new CompassMetadata() { Self = compassMetaElement, Parent = this };
            CompassMetadata.Create();
        }

        Element? everestMetaElement = Map?.GetOrCreateChild("meta");
        if (everestMetaElement != null)
            EverestMeta = new EverestMeta() { Self = everestMetaElement };
    }

    public override void Update()
    {
        FinishLoading();

        if (FailedToLoad)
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

        if (FailedToLoad)
        {
            DrawErrorText();
            return;
        }

        Raylib.BeginMode2D(CameraWrapper.Camera);

        DrawRooms();

        ActiveTool?.RenderPreview();
        CompassMetadata?.DrawComments();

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
                CompassMetadata?.CreateComment(mouseWorldPosition, "Hello!");
            }
        }

        if (Input.IsKeyPressed(KeyboardKey.Tab))
        {
            IsolateSelectedRooms = !IsolateSelectedRooms;

            if (!IsolateSelectedRooms)
                return;

            if (ActiveRooms.Count == 1)
                Toast.CreateToast(Toast.ToastType.Normal, $"Isolated 1 room");
            else
                Toast.CreateToast(Toast.ToastType.Normal, $"Isolated {ActiveRooms.Count} rooms");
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
            rooms = Rooms.Where(room => ActiveRooms.Contains(room)).ToList();
        else
            rooms = Rooms;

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
        foreach (Room room in Rooms)
        {
            // Selected rooms shouldn't be culled imo
            if (!room.Selected && !Raylib.CheckCollisionRecs(room.Bounds, GetVisibleArea()))
                continue;

            if (IsolateSelectedRooms && !ActiveRooms.Contains(room))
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

    private void CreateRooms()
    {
        foreach (Element room in Map!.__children.First(child => child.__name == "levels").__children ?? [])
        {
            Room roomObject = new()
            {
                Position = new Vector2(Convert.ToSingle(room.Attributes["x"]), Convert.ToSingle(room.Attributes["y"])),
                Dimensions = new Vector2(Convert.ToSingle(room.Attributes["width"]), Convert.ToSingle(room.Attributes["height"])),
                Self = room,
                Filler = false,
                Name = (string)room.Attributes["name"],
                Parent = this
            };
            Rooms.Add(roomObject);

            roomObject.Create();
        }

        Element fillerelement = Map.__children.FirstOrDefault(child => child.__name == "Filler") ?? new();
        foreach (Element room in fillerelement.__children)
        {
            Room roomObject = new()
            {
                Position = new Vector2(Convert.ToSingle(room.Attributes["x"]), Convert.ToSingle(room.Attributes["y"])) * 8,
                Dimensions = new Vector2(Convert.ToSingle(room.Attributes["w"]), Convert.ToSingle(room.Attributes["h"])) * 8,
                Self = room,
                Filler = true,
                Name = "Filler",
                Parent = this
            };
            Rooms.Add(roomObject);

            roomObject.Create();
        }
    }

    public override void Destroy()
    {
        foreach (Room room in Rooms)
            room.UnloadResources();
    }

    public Room? GetRoomUnderMouse()
    {
        Vector2 mouseWorld = Raylib.GetScreenToWorld2D(Raylib.GetMousePosition(), CameraWrapper.Camera);
        return Rooms.FirstOrDefault(room => Raylib.CheckCollisionPointRec(mouseWorld, room.Bounds));
    }

    public IEnumerable<GetTilesetInfos> GetTilesetInfos(TileGrid.Layer layer)
    {
        if (MapXmls == null)
            return [];

        bool isBackground = layer == TileGrid.Layer.Background;
        TilesetXml xml = isBackground ? MapXmls.BackgroundTiles : MapXmls.ForegroundTiles;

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
