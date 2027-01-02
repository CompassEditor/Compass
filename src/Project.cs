namespace Compass;

public class Project
{
    public string RootFolder = string.Empty;
    public List<Document> ActiveDocuments = new();
    public Document? SelectedDocument;
    
    public void Show(Document document)
    {
        ActiveDocuments.Add(document);
        SelectedDocument = document;
    }
    
    public void Close(Document document)
    {
        int index = ActiveDocuments.IndexOf(document);
    
        document.Scene?.Destroy();
        document.Tab.Parent?.Children.Remove(document.Tab);
        ActiveDocuments.Remove(document);
    
        SelectedDocument = ActiveDocuments.Count > 0
            ? ActiveDocuments[int.Min(index, ActiveDocuments.Count - 1)]
            : null;
    }
}
