namespace Compass.MapEditor.Tools;

public class RoomTool : Tool
{
    public override string Name => "Rooms";
    public override bool HandlesSelection => true;

    public override List<ToolChoice> GetChoices()
    {
        List<ToolChoice> choices = new();
        IEnumerable<Room> rooms;

        if (Scene.IsolateSelectedRooms)
            rooms = Scene.MapDocument?.ActiveRooms.Where(room => !room.Filler) ?? [];
        else
            rooms = Scene.MapDocument?.Rooms.Where(room => !room.Filler) ?? [];

        foreach (Room room in rooms)
        {
            choices.Add(
                new ToolChoice(room.Name, room.Name)
            );
        }

        return choices;
    }

    public override void SetChoice(string ID) { }

    public override bool IsActiveID(string ID) => Scene.IsolateSelectedRooms;
}
