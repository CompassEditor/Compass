using System.Text.Json;
using Compass.UI;

namespace Compass.Config;

public class EditorConfig
{
    public static EditorConfig? Instance;
    public string? CelesteRoot { get; set; } = null;
    public string BackgroundShader { get; set; } = "resources/shaders/bg.fs";

    private static readonly JsonSerializerOptions SerialiserOptions = new()
    {
        WriteIndented = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    public EditorConfig() =>
        Instance = this;

    public static void Reload(string data) =>
        JsonSerializer.Deserialize<EditorConfig>(data, SerialiserOptions);

    public void Write()
    {
        string data = JsonSerializer.Serialize(this, SerialiserOptions);
        string path = Path.Combine(Program.GetAppDataDirectory(), "config.jsonc");

        File.WriteAllText(path, data);
        Toast.CreateToast(Toast.ToastType.Normal, "Saved config");
    }
}
