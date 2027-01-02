namespace Compass.ImageViewer;

[FileExtension(".png", ".bmp", ".gif", ".qoi")]
public class ImageDocument : Document
{
    public ImageDocument(Project? project, string filePath)
        : base(project, filePath) { }

    public override Type SceneType =>
        typeof(ImageScene);
}
