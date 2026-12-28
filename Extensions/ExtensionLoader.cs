using System.Reflection;
using System.Runtime.Loader;
using System.Xml.Serialization;

namespace Compass.Extensions;

public static class ExtensionLoader
{
    private const string Config = "compass.xml";
    private const string MODULE = "EXTENSIONS";

    private static readonly XmlSerializer Serializer = CreateSerializer();

    public static List<ExtensionContext> Extensions { get; private set; } = new();

    public static void LoadFolder(string path)
    {
        if (!Directory.Exists(path))
            return;

        IEnumerable<string> extensions = Directory.EnumerateDirectories(Path.GetFullPath(path));

        foreach (string extension in extensions)
            TryLoadExtension(extension);
    }

    public static void LoadExtension(string path)
    {
        path = Path.GetFullPath(path);
        Logger.Log(MODULE, Logger.LogType.INFO, $"Loading: {path}");

        string configPath = Path.Combine(path, Config);

        if (!File.Exists(configPath))
        {
            NotAnExtension(path);
            return;
        }

        using FileStream stream = File.OpenRead(configPath);
        ExtensionContext? ext = (ExtensionContext?)Serializer.Deserialize(stream);

        if (ext == null)
        {
            NotAnExtension(path);
            return;
        }

        // Checked before Init because the dependency resolver needs the assembly to exist
        string assemblyPath = Path.Combine(path, ext.AssemblyPath ?? "");

        if (!File.Exists(assemblyPath))
        {
            Logger.Log(MODULE, Logger.LogType.WARN, $"Assembly not found: {assemblyPath}");
            return;
        }

        ext.Init(path);

        Assembly assembly = ext.LoadFromAssemblyPath(assemblyPath);
        ext.ExecuteEntrance(assembly);

        Extensions.Add(ext);
    }

    private static void TryLoadExtension(string path)
    {
        // A broken extension shouldn't stop the others from loading
        try
        {
            LoadExtension(path);
        }
        catch (Exception exception)
        {
            Logger.Log(MODULE, Logger.LogType.WARN, $"Failed to load {path}: {exception}");
        }
    }

    private static XmlSerializer CreateSerializer()
    {
        XmlAttributeOverrides overrides = new();
        XmlAttributes ignored = new() { XmlIgnore = true };

        overrides.Add(typeof(AssemblyLoadContext), nameof(AssemblyLoadContext.Assemblies), ignored);

        return new XmlSerializer(typeof(ExtensionContext), overrides);
    }

    private static void NotAnExtension(string path) =>
        Logger.Log(MODULE, Logger.LogType.WARN, $"Not an extension: {path}");
}
