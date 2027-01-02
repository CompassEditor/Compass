[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class FileExtensionAttribute : Attribute
{
    public string[] Extensions { get; }

    public FileExtensionAttribute(params string[] extensions) =>
        Extensions = extensions;
}
