using System.Numerics;
using Raylib_cs;

namespace Compass.MapEditor;

public class Trigger : Object
{
    private Vector2? TextSize;

    public override void Render()
    {
        TextSize ??= Raylib.MeasureTextEx(Program.LargeFont, Self!.__name, 5, 0.12f);

        Rectangle rect = MakeRectangle();
        Raylib.DrawRectangleRec(rect, Theme.Instance.TriggerDefault);
        Raylib.DrawRectangleLinesEx(rect, 1, Theme.Instance.TriggerDefault);

        Color textColour = Raylib.ColorLerp(Theme.Instance.TriggerText, Theme.Instance.Accent, Selected ? 0.5f : 0f);
        DrawText(rect, textColour);

        if (Selected)
        {
            float zoom = 1 / Parent.Parent.CameraWrapper.Camera.Zoom;
            Color fill = Theme.Instance.Accent;
            fill.A = 60;

            Rectangle outline = new()
            {
                X = rect.X - zoom,
                Y = rect.Y - zoom,
                Width = rect.Width + (zoom * 2),
                Height = rect.Height + (zoom * 2),
            };
            Raylib.DrawRectangleLinesEx(outline, zoom, Theme.Instance.Accent);
            Raylib.DrawRectangleRec(rect, fill);
        }
    }

    private Rectangle MakeRectangle() =>
        new()
        {
            X = Position.X + Parent.Position.X,
            Y = Position.Y + Parent.Position.Y,
            Width = Dimensions.X,
            Height = Dimensions.Y
        };

    private void DrawText(Rectangle rect, Color colour)
    {
        if (TextSize is null || Self is null)
            return;

        Vector2 textSize = (Vector2)TextSize;

        Vector2 center = new(
            rect.X + (Dimensions.X - textSize.X) / 2,
            rect.Y + (Dimensions.Y - textSize.Y) / 2
        );
        Vector2 shadow = center + new Vector2(0, 0.4f);

        if (ShouldCull(center, textSize))
            return;

        float zoom = Parent.Parent.CameraWrapper.Camera.Zoom;

        if (zoom < 0.5)
        {
            Vector2 start = new(center.X, center.Y + 3);
            Vector2 end = new(center.X + textSize.X, center.Y + 3);

            colour.A = 100;
            Raylib.DrawLineEx(start, end, 2f, colour);

            return;
        }

        Font font = zoom switch
        {
            > 2.5f => Program.LargeFont,
            > 1f => Program.Font,
            _ => Program.SmallFont,
        };

        if (zoom > 1)
            Raylib.DrawTextEx(font, Self.__name, shadow, 5, 0.12f, Theme.Instance.Shadow);

        Raylib.DrawTextEx(font, Self.__name, center, 5, 0.12f, colour);
    }

    private bool ShouldCull(Vector2 textCenter, Vector2 textSize)
    {
        Rectangle textArea = new()
        {
            X = textCenter.X,
            Y = textCenter.Y,
            Width = textSize.X,
            Height = textSize.Y,
        };

        // Don't render the text if it's offscreen. It squeezes out a few more frames, especially in trigger-heavy rooms
        return !Raylib.CheckCollisionRecs(textArea, Parent.Parent.GetVisibleArea());
    }

    public override void Create() { }
    public override void Update() { }
}
