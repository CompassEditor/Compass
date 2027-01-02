using System.Numerics;
using Compass.MapEditor.Operations;
using Raylib_cs;

namespace Compass.MapEditor.Tools;

// better than spamming (int) explicit conversions everywhere
public readonly record struct TilePosition(int X, int Y);

// Other tools like line, rect, ellipse, etc, should inherit from this class
public abstract class ShapeTool : Tool
{
    private List<Room> DragRooms = new();
    private TilePosition DragStart;
    private TilePosition DragMiddle;
    private TilePosition DragEnd;

    protected abstract IEnumerable<TilePosition> GetShapeTiles(TilePosition start, TilePosition end, bool filled);

    public override IEnumerable<OptionGroup> OptionGroups =>
        [Scene.TileSettings.Layer, Scene.TileSettings.Mode, Scene.TileSettings.Material];

    public override void OnDeactivated() =>
        DragRooms = new();

    public override void Update()
    {
        if (DragRooms.Count == 0)
        {
            TryBeginDrag();
            return;
        }

        // Ideally users should be able to press Esc to cancel
        // Not sure how useful this would be, so this feature might be removed
        if (Input.IsKeyPressed(KeyboardKey.Escape))
        {
            DragRooms = new();
            return;
        }

        DragEnd = GetTileUnderMouse();
        ApplyDragModifiers();

        if (Raylib.IsMouseButtonReleased(MouseButton.Left))
            CommitDrag();
    }

    private void ApplyDragModifiers()
    {
        if (Input.IsKeyDown(KeyboardKey.LeftShift) || Input.IsKeyDown(KeyboardKey.RightShift))
            DragEnd = ConstrainToSquare(DragMiddle, DragEnd);
    
        if (Input.IsKeyDown(KeyboardKey.LeftAlt) || Input.IsKeyDown(KeyboardKey.RightAlt))
            DragStart = new TilePosition(DragMiddle.X * 2 - DragEnd.X, DragMiddle.Y * 2 - DragEnd.Y);
        else
            DragStart = DragMiddle;
    }

    private void TryBeginDrag()
    {
        if (!Input.IsMouseButtonPressed(MouseButton.Left))
            return;

        List<Room> targets = GetTargetRooms();
        if (targets.Count == 0)
            return;

        DragRooms = targets;
        DragStart = DragMiddle = DragEnd = GetTileUnderMouse();
    }

    private List<Room> GetTargetRooms()
    {
        if (Scene.MapDocument?.ActiveRooms.Count > 0)
            return Scene.MapDocument?.ActiveRooms.Where(room => !room.Filler).ToList() ?? [];

        return new();
    }

    private TilePosition GetTileUnderMouse()
    {
        Vector2 mouseWorldPosition = Raylib.GetScreenToWorld2D(Raylib.GetMousePosition(), Scene.CameraWrapper.Camera);

        return new TilePosition(
            (int)MathF.Floor(mouseWorldPosition.X / TileGrid.TileSize),
            (int)MathF.Floor(mouseWorldPosition.Y / TileGrid.TileSize));
    }

    private void CommitDrag()
    {
        List<Room> rooms = DragRooms;
        DragRooms = new();

        if (Scene.TileSettings.SelectedTile is not char tile)
            return; // Would throwing be better?

        List<TilePosition> worldTiles = GetShapeTiles(DragStart, DragEnd, Scene.TileSettings.IsFilled).ToList();

        List<IEditOperation> operations = rooms
            .Select(room => CreateRoomOperation(room, worldTiles, tile))
            .OfType<IEditOperation>()
            .ToList();

        if (operations.Count > 0)
            Scene.Document.History.Push(new CompoundOperation(operations));
    }

    private IEditOperation? CreateRoomOperation(Room room, List<TilePosition> worldTiles, char tile)
    {
        TileGrid? tileset = Scene.TileSettings.GetTileGrid(room);
        if (tileset == null)
            return null;

        List<TilePosition> roomTiles = ClipToRoom(room, worldTiles).ToList();
        return roomTiles.Count > 0 ? new SetTilesOperation(tileset, roomTiles, tile) : null;
    }

    private static IEnumerable<TilePosition> ClipToRoom(Room room, IEnumerable<TilePosition> worldTiles)
    {
        // Floats can be weird, so I'm not going to trust Vector2s
        int originX = (int)(room.Position.X / TileGrid.TileSize);
        int originY = (int)(room.Position.Y / TileGrid.TileSize);
        int widthInTiles = (int)(room.Dimensions.X / TileGrid.TileSize);
        int heightInTiles = (int)(room.Dimensions.Y / TileGrid.TileSize);

        foreach (TilePosition tile in worldTiles)
        {
            int localX = tile.X - originX;
            int localY = tile.Y - originY;

            if (localX >= 0 && localX < widthInTiles && localY >= 0 && localY < heightInTiles)
                yield return new TilePosition(localX, localY);
        }
    }

    private readonly List<Rectangle> PreviewStrips = new();
    private (TilePosition Start, TilePosition End, bool Filled)? PreviewKey;

    public override void RenderPreview()
    {
        if (DragRooms.Count == 0)
            return;

        RefreshPreviewStrips();

        Color previewColour = Theme.Instance.Text;
        previewColour.A = 60;

        foreach (Rectangle strip in PreviewStrips)
            Raylib.DrawRectangleRec(strip, previewColour);
    }

    private void RefreshPreviewStrips()
    {
        var currentKey = (DragStart, DragEnd, Scene.TileSettings.IsFilled);
        if (PreviewKey == currentKey)
            return;

        PreviewKey = currentKey;
        PreviewStrips.Clear();

        List<TilePosition> worldTiles = GetShapeTiles(DragStart, DragEnd, Scene.TileSettings.IsFilled).ToList();

        foreach (Room room in DragRooms)
            AddRoomStrips(room, worldTiles);
    }

    private void AddRoomStrips(Room room, List<TilePosition> worldTiles)
    {
        TilePosition? previousTile = null;

        foreach (TilePosition tile in ClipToRoom(room, worldTiles))
        {
            bool continueStrip = previousTile is TilePosition previous && tile.Y == previous.Y && tile.X == previous.X + 1;
            previousTile = tile;

            if (continueStrip)
            {
                Rectangle strip = PreviewStrips[^1];
                strip.Width += TileGrid.TileSize;
                PreviewStrips[^1] = strip;
                continue;
            }

            Vector2 position = room.Position + new Vector2(tile.X, tile.Y) * TileGrid.TileSize;
            PreviewStrips.Add(new Rectangle(position.X, position.Y, TileGrid.TileSize, TileGrid.TileSize));
        }
    }

    public override List<ToolChoice> GetChoices()
    {
        List<ToolChoice> choices = new()
        {
            new ToolChoice("Air", "0")
        };

        IEnumerable<GetTilesetInfos> tilesets = Scene.GetTilesetInfos(TileGrid.Layer.Foreground);

        foreach (var tileset in tilesets)
        {
            ToolChoice choice = new() { Name = tileset.Name, ID = tileset.ID.ToString() };
            choices.Add(choice);
        }

        return choices;
    }

    public override void SetChoice(string ID) =>
        Scene.TileSettings.Material.Selected?.Value = ID[0];

    public override bool IsActiveID(string ID) =>
        Scene.TileSettings.SelectedTile == ID[0];

    public TilePosition ConstrainToSquare(TilePosition start, TilePosition end)
    {
        int deltaX = end.X - start.X;
        int deltaY = end.Y - start.Y;
        int size = System.Math.Max(System.Math.Abs(deltaX), System.Math.Abs(deltaY));

        // Keeps the size at least 1 or -1
        int directionX = deltaX < 0 ? -1 : 1;
        int directionY = deltaY < 0 ? -1 : 1;

        return new TilePosition(start.X + size * directionX, start.Y + size * directionY);
    }
}
