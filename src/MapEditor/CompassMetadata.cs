using System.Numerics;
using Raylib_cs;

namespace Compass.MapEditor;

public class CompassMetadata
{
    public required Scene Parent;
    public required Element Self;
    public Element? Comments;
    public void Create()
    {
        Comments = Self.GetOrCreateChild("Comments");
    }

    public void DrawComments()
    {
        foreach (Element child in Comments!.__children)
        {
            Rectangle rect = new()
            {
                X = Convert.ToSingle(child.Attributes["x"]),
                Y = Convert.ToSingle(child.Attributes["y"]),
                Width = 56,
                Height = 6
            };
            Raylib.DrawRectangleRec(rect, Theme.Instance.Comment);
            Raylib.DrawRectangleLinesEx(rect, 0.2f, Theme.Instance.CommentOutline);

            Vector2 offsetTextPosition = new(rect.X + 1, rect.Y + 1.4f);
            Vector2 textPosition = new(rect.X + 1, rect.Y + 1);
            Raylib.DrawTextEx(Program.LargeFont, "Hello, World!", offsetTextPosition, 4, 0.2f, Theme.Instance.Shadow);
            Raylib.DrawTextEx(Program.LargeFont, "Hello, World!", textPosition, 4, 0.2f, Theme.Instance.CommentText);
        }
    }

    public Element CreateComment(Vector2 position, string commentMessage)
    {
        Element comment = Comments!.CreateChild(Guid.NewGuid().ToString());
        comment.Attributes["message"] = commentMessage;
        comment.Attributes["x"] = position.X;
        comment.Attributes["y"] = position.Y;
        return comment;
    }
}
