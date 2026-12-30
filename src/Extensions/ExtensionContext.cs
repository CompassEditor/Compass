using System.Reflection;
using System.Runtime.Loader;
using System.Xml.Serialization;

namespace Compass.Extensions;

public class ExtensionContext : AssemblyLoadContext
{
    private AssemblyDependencyResolver? Resolver;

    public string? ExtName { get; set; }
    [XmlIgnore]
    public string? RootPath;
    public string? AssemblyPath { get; set; }
    public string? Entrance { get; set; }
    [XmlIgnore]
    public string? TrueAssemblyPath;

    public ExtensionContext() : base(isCollectible: true) { }

    public void Init(string modRoot)
    {
        RootPath = modRoot;
        TrueAssemblyPath = Path.Combine(modRoot, AssemblyPath ?? "");
        Resolver = new AssemblyDependencyResolver(TrueAssemblyPath);
    }

    protected override Assembly? Load(AssemblyName name)
    {
        string? path = Resolver?.ResolveAssemblyToPath(name);
        return path is null ? null : LoadFromAssemblyPath(path);
    }

    protected override nint LoadUnmanagedDll(string name)
    {
        string? path = Resolver?.ResolveUnmanagedDllToPath(name);
        return path is null ? nint.Zero : LoadUnmanagedDllFromPath(path);
    }

    public void ExecuteEntrance(Assembly assembly)
    {
        Type entryType = assembly.GetType(Entrance ?? "") ?? throw new TypeLoadException($"Entrance {Entrance} was not found");

        MethodInfo startMethod = entryType.GetMethod("Start", Type.EmptyTypes) ?? throw new MissingMethodException(entryType.FullName, "Start");

        object? instance = Activator.CreateInstance(entryType);
        startMethod.Invoke(instance, []);
    }
}
