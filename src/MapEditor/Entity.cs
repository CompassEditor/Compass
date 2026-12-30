using System.Numerics;
using Raylib_cs;

namespace Compass.MapEditor;

public class Entity : Object
{
    public static readonly Color DefaultColour = new(160, 20, 110, 120);

    public override void Create()
    {
        if (Self!.Attributes.TryGetValue("width", out object? widthObj))
        {
            float width = Convert.ToSingle(widthObj);
            Dimensions.X = width;
        } else
        {
            Dimensions.X = 4;
            MarkerOffset.X = -2;
        }

        if (Self!.Attributes.TryGetValue("height", out object? heightObj))
        {
            float height = Convert.ToSingle(heightObj);
            Dimensions.Y = height;
        } else
        {
            Dimensions.Y = 4;
            MarkerOffset.Y = -2;
        }
    }
    public override void Render()
    {
        Rectangle rect = SelectionBounds;
        rect.X += Parent.Position.X;
        rect.Y += Parent.Position.Y;

        Raylib.DrawRectangleRec(rect, DefaultColour);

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

    public override void Update() { }

    private Vector2 MarkerOffset;

    public override Rectangle SelectionBounds =>
        new(Position.X + MarkerOffset.X, Position.Y + MarkerOffset.Y, Dimensions.X, Dimensions.Y);
}
