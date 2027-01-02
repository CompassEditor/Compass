using System.Numerics;
using Compass.Config;
using Compass.UI;

namespace Compass.MapEditor;

[FileExtension(".bin")]
public class MapDocument : Document
{
    public CompassMetadata? CompassMetadata;
    public EverestMeta? EverestMeta;
    public Root? Map;
    public List<Room> Rooms = new();
    public List<Room> ActiveRooms = new();
    public MapXmls? MapXmls;
    public bool FailedToLoad = false;

    public MapDocument(Project? project, string filePath)
        : base(project, filePath)
    {
        LoadTask = Task.Run(() => Load(filePath));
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

    private Task? LoadTask;
    public void FinishLoading(MapScene mapScene)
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

        mapScene.TileSettings.RefreshMaterials();
        mapScene.ToolSelector.Refresh();

        GetEmbeddedMetadata();
        CreateRooms();
    }

    private void GetEmbeddedMetadata()
    {
        Element? compassMetaElement = Map?.GetOrCreateChild("CompassEditor");
        if (compassMetaElement != null)
        {
            CompassMetadata = new CompassMetadata() { Self = compassMetaElement, Parent = (Scene as MapScene)! };
            CompassMetadata.Create();
        }

        Element? everestMetaElement = Map?.GetOrCreateChild("meta");
        if (everestMetaElement != null)
            EverestMeta = new EverestMeta() { Self = everestMetaElement };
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

    public override Type SceneType =>
        typeof(MapScene);
}
