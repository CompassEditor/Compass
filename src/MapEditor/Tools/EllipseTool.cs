using Raylib_cs;

namespace Compass.MapEditor.Tools;

public class EllipseTool : ShapeTool
{
    public override string Name => "Ellipse";
    public EllipseTool() =>
        Icon = Raylib.LoadTexture(Path.Combine(GetToolImageDirectory(), "circle.png"));

    protected override IEnumerable<TilePosition> GetShapeTiles(TilePosition start, TilePosition end, bool filled)
    {
        if (Input.IsKeyDown(KeyboardKey.LeftShift) || Input.IsKeyDown(KeyboardKey.RightShift))
            end = ConstrainToSquare(start, end);

        int left = System.Math.Min(start.X, end.X);
        int right = System.Math.Max(start.X, end.X);
        int top = System.Math.Min(start.Y, end.Y);
        int bottom = System.Math.Max(start.Y, end.Y);
        int width = right - left + 1;
        int height = bottom - top + 1;

        for (int i = 0; i < width * height; i++)
        {
            int x = left + i % width;
            int y = top + i / width;

            if (!IsInside(x, y))
                continue;

            bool onEdge = !IsInside(x - 1, y) || !IsInside(x + 1, y) || !IsInside(x, y - 1) || !IsInside(x, y + 1);

            if (filled || onEdge)
                yield return new TilePosition(x, y);
        }

        bool IsInside(int x, int y)
        {
            // doubled so centers falling between two tiles stay integers
            long offsetX = System.Math.Abs(2 * x - left - right);
            long offsetY = System.Math.Abs(2 * y - top - bottom);

            if (offsetX >= width || offsetY >= height)
                return false;

            if (offsetX <= 1 || offsetY <= 1)
                return true;

            long scaledX = offsetX * height;
            long scaledY = offsetY * width;
            long scaledRadius = (long)width * height;

            return scaledX * scaledX + scaledY * scaledY <= scaledRadius * scaledRadius;
        }
    }

    private static TilePosition ConstrainToSquare(TilePosition start, TilePosition end)
    {
        int deltaX = end.X - start.X;
        int deltaY = end.Y - start.Y;
        int size = System.Math.Max(System.Math.Abs(deltaX), System.Math.Abs(deltaY));

        // Keeps the size at least 1 or -1
        int directionX = deltaX < 0 ? -1 : 1;
        int directionY = deltaY < 0 ? -1 : 1;

        return new TilePosition(start.X + size * directionX, start.Y + size * directionY);
    }
}
