using System.Reflection;
using Compass.UI;

namespace Compass;

public class Document
{
    public Project? Project;
    public string FilePath;
    public Scene? Scene;
    public EditHistory History = new();
    public Tab Tab;
    public bool HasUnsavedChanges =>
        History.IsDirty;

    public virtual Type SceneType =>
        typeof(BlankScene);

    public Document(Project? project, string filePath)
    {
        (Project, FilePath) = (project, filePath);
        Tab = TabBar.Instance!.NewTab();
        Tab.Document = this;
    
        Scene = (Scene)Activator.CreateInstance(SceneType, Tab, this)!;
    }

    public static Document? TryOpenDocument(string filePath)
    {
        string extension = Path.GetExtension(filePath);

        IEnumerable<Type> validDocuments = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(type => type.GetCustomAttribute<FileExtensionAttribute>()?.Extensions.Contains(extension) == true);

        Console.WriteLine(extension);
        Console.WriteLine(validDocuments.Count());

        if (!validDocuments.Any())
            return null;

        Document document = (Document)Activator.CreateInstance(validDocuments.First(), Workspace.CurrentProject, filePath)!;
        Workspace.CurrentProject.Show(document);
        return document;
    }
}
