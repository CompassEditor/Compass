using System.Text.Json;
using Raylib_cs;

namespace Compass;

public class Theme
{
    private const string ThemePath = "theme.jsonc";

    private static readonly JsonSerializerOptions SerialiserOptions = new()
    {
        IncludeFields = true,
        WriteIndented = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    public static void Load()
    {
        string file = Path.Combine(Program.GetAppDataDirectory(), ThemePath);

        if (!File.Exists(file))
        {
            File.WriteAllText(file, JsonSerializer.Serialize(Instance, SerialiserOptions));
            return;
        }

        string theme = File.ReadAllText(file);

        try
        {
            Instance = JsonSerializer.Deserialize<Theme>(theme, SerialiserOptions) ?? new();
        }
        catch (JsonException)
        {
            return;
        }

        // Write it again to pick up any new properties
        File.WriteAllText(file, JsonSerializer.Serialize(Instance, SerialiserOptions));
    }

    public static Theme Instance = new();

    public bool IsLightMode { get; set; } = false;
    public Color Canvas { get; set; } = new(24, 24, 30);
    public Color Base { get; set; } = new(18, 18, 24);
    public Color Surface { get; set; } = new(30, 30, 36);
    public Color LightSurface { get; set; } = new(40, 40, 48);
    public Color Text { get; set; } = Color.White;
    public Color DarkText { get; set; } = new(180, 180, 192);
    public Color Shadow { get; set; } = new(0, 0, 20, 120);
    public Color Outline { get; set; } = new(40, 40, 48);
    public Color Accent { get; set; } = new Color(30, 191, 255);
    public Color BlackAccent { get; set; } = new Color(0, 0, 0);
    public Color RoomOrange { get; set; } = new(255, 200, 39);
    public Color RoomGreen { get; set; } = new(48, 207, 48);
    public Color RoomCyan { get; set; } = new(83, 242, 255);
    public Color RoomBlue { get; set; } = new(48, 75, 255);
    public Color RoomPink { get; set; } = new(255, 101, 255);
    public Color RoomRed { get; set; } = new(255, 57, 57);
    public Color TriggerText { get; set; } = Color.White;
    public Color TriggerDefault { get; set; } = new(20, 160, 110, 40);
    public Color Comment { get; set; } = new(60, 60, 68, 200);
    public Color CommentOutline { get; set; } = new(150, 150, 170);
    public Color CommentText { get; set; } = Color.White;
}
