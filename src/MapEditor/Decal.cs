using System.Numerics;
using Raylib_cs;

namespace Compass.MapEditor;

public class Decal : Object
{
    public static readonly Color DefaultColour = new(200, 200, 40, 120);
    public Texture2D? Texture = null;
    public SpriteRegion? Region = null;

    public bool IsForeground { get; init; }

    private float ScaleX = 1;
    private float ScaleY = 1;
    private float RotationDegrees = 0;

    public override void Render()
    {
        float x = Position.X + Parent.Position.X;
        float y = Position.Y + Parent.Position.Y;

        if (Texture is null || Region is null)
            Raylib.DrawRectangleRec(new Rectangle(x - 2, y - 2, 4, 4), DefaultColour);
        else
            DrawSprite(Texture.Value, Region.Value, x, y);

        if (Selected)
            DrawSelection();
    }

    private void DrawSelection()
    {
        float zoom = 1 / Parent.Parent.CameraWrapper.Camera.Zoom;
        Color fill = Theme.Instance.Accent;
        fill.A = 60;

        Rectangle rect = SelectionBounds;
        rect.X += Parent.Position.X;
        rect.Y += Parent.Position.Y;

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

    private void DrawSprite(Texture2D texture, SpriteRegion region, float x, float y)
    {
        float absoluteScaleX = MathF.Abs(ScaleX);
        float absoluteScaleY = MathF.Abs(ScaleY);

        Rectangle source = new(0, 0, ScaleX < 0 ? -texture.Width : texture.Width, ScaleY < 0 ? -texture.Height : texture.Height);
        Rectangle destination = new(x, y, texture.Width * absoluteScaleX, texture.Height * absoluteScaleY);

        Raylib.DrawTexturePro(texture, source, destination, GetPivot(region), RotationDegrees, Color.White);
    }

    public override void Create()
    {
        ScaleX = ReadNumber("scaleX", 1);
        ScaleY = ReadNumber("scaleY", 1);
        RotationDegrees = ReadNumber("rotation", 0);

        if (!Self!.TryGetAttribute("texture", out string textureName))
            return;

        string spritePath = Path.ChangeExtension("decals/" + textureName.Replace("\\", "/"), null);
        if (!AssetLoader.SpriteRegions.TryGetValue(spritePath, out SpriteRegion region))
            return;

        Region = region;
        Texture = AssetLoader.GetSpriteTexture(spritePath);
    }

    // Maybe I'll make this public and put it in a central class idk
    private float ReadNumber(string attributeName, float fallback) =>
        Self!.Attributes.TryGetValue(attributeName, out object? value) ? Convert.ToSingle(value) : fallback;

    public override void Update() { }

    public override Rectangle SelectionBounds
    {
        get
        {
            if (Texture is not Texture2D texture || Region is not SpriteRegion region)
                return new Rectangle(Position.X - 2, Position.Y - 2, 4, 4);

            Vector2 size = new(texture.Width * MathF.Abs(ScaleX), texture.Height * MathF.Abs(ScaleY));
            (float sin, float cos) = MathF.SinCos(RotationDegrees * MathF.PI / 180f);

            // the sprite rotates around its pivot which isn't always its center cus atlas sprites are trimmed
            Vector2 centreOffset = size / 2 - GetPivot(region);
            float centreX = Position.X + centreOffset.X * cos - centreOffset.Y * sin;
            float centreY = Position.Y + centreOffset.X * sin + centreOffset.Y * cos;

            float width = size.X * MathF.Abs(cos) + size.Y * MathF.Abs(sin);
            float height = size.X * MathF.Abs(sin) + size.Y * MathF.Abs(cos);

            return new Rectangle(centreX - width / 2, centreY - height / 2, width, height);
        }
    }

    private Vector2 GetPivot(SpriteRegion region)
    {
        Vector2 origin;
        origin.X = region.RealWidth * 0.5f + region.OffsetX;
        origin.Y = region.RealHeight * 0.5f + region.OffsetY;

        Vector2 pivot;
        pivot.X = (ScaleX < 0 ? region.Source.Width - origin.X : origin.X) * MathF.Abs(ScaleX);
        pivot.Y = (ScaleY < 0 ? region.Source.Height - origin.Y : origin.Y) * MathF.Abs(ScaleY);

        return pivot;
    }
}
