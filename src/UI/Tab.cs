using System.Numerics;
using Raylib_cs;

namespace Compass.UI;

public class Tab : Button
{
    public int Width = 220;
    public bool Busy = false;
    public Document? Document;
    
    private bool Hovering = false;
    
    private bool IsSelected =>
        Document is not null && Workspace.CurrentProject.SelectedDocument == Document;
    
    private string TabLabel =>
        string.IsNullOrEmpty(Document?.FilePath) ? "New tab" : Path.GetFileName(Document.FilePath);

    public override void Update()
    {
        if (Document is null)
            return;
    
        Project project = Workspace.CurrentProject;
        Position.X = project.ActiveDocuments.IndexOf(Document) * Width;
        Position.Y = TabBar.BarPadding;
    
        Rectangle selectionArea = new()
        {
            X = Position.X,
            Y = Position.Y - 1,
            Width = Width,
            Height = TabBar.BarHeight
        };
    
        if (IsClicked(selectionArea))
            project.SelectedDocument = Document;
    
        Hovering = IsHovering(selectionArea);
    
        TryInterceptMouseButtons();
        TryInterceptHover();
    }

    public override void Render()
    {
        Rectangle selectionArea = new()
        {
            X = Position.X,
            Y = Position.Y,
            Width = Width,
            Height = TabBar.BarHeight
        };

        bool selected = IsSelected;

        if (Hovering && !selected)
            Input.SetMouseCursor(MouseCursor.PointingHand);

        if (Hovering || selected)
        {
            Raylib.DrawRectangleRec(selectionArea, Theme.Instance.LightSurface);
            Raylib.DrawRectangleLinesEx(selectionArea, 0.5f, new(0, 0, 0, 50));

            if (selected)
                Raylib.DrawLineEx(Position + new Vector2(0, 2), Position + new Vector2(Width, 2), 2, Theme.Instance.Accent);
        }
        else
        {
            float topY = Position.Y + (TabBar.BarHeight / 4);
            float height = TabBar.BarHeight / 2;

            Raylib.DrawRectangle((int)Position.X, (int)topY, 1, (int)height, Theme.Instance.Outline);
            Raylib.DrawRectangle((int)Position.X + Width, (int)topY, 1, (int)height, Theme.Instance.Outline);
        }

        float textPadding = (TabBar.BarHeight - Program.Font.BaseSize) / 2f;
        Vector2 textPosition = Position + new Vector2(MathF.Round(textPadding));

        Raylib.DrawTextEx(Program.Font, TabLabel, textPosition, Program.FontSize, Program.FontSpacing, Theme.Instance.Text);

        if (Document is { HasUnsavedChanges: true })
            DrawCircle();
        else
            DrawX();

        if (Busy)
            Program.DrawBusy((int)(Position.Y + TabBar.BarHeight));
    }

    private void DrawCircle()
    {
        float offsetFromRight = (TabBar.BarHeight - 1) / 2f;
        Vector2 center = Position + new Vector2(Width - offsetFromRight, offsetFromRight);

        Raylib.DrawCircle((int)center.X, (int)center.Y, XButtonSize / 2f, Color.LightGray);
    }

    private const float XButtonSize = 8;
    private void DrawX()
    {
        float offsetFromRight = (TabBar.BarHeight - 1) / 2f;
        Vector2 center = Position + new Vector2(Width - offsetFromRight, offsetFromRight);

        float half = XButtonSize / 2;

        // TL => BR
        Raylib.DrawLineEx(center - new Vector2(half), center + new Vector2(half), 1, Theme.Instance.DarkText);
        // TR => BL
        Raylib.DrawLineEx(center + new Vector2(half, -half), center + new Vector2(-half, half), 1, Theme.Instance.DarkText);
    }
}
