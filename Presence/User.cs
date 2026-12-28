namespace Compass.Presence;

public sealed class User
{
    public string DisplayName { get; private set; } = "User";
    public bool IsPrimaryUser { get; set; } = false;
    public string IPAddress { get; private set; } = "127.0.0.1";
    public ulong ID { get; private set; }

}
