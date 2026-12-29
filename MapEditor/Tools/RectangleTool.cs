using Raylib_cs;

namespace Compass.MapEditor.Tools;

public class RectangleTool : ShapeTool
{
    public override string Name => "Rectangle";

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
            bool onEdge = x == left || x == right || y == top || y == bottom;

            if (filled || onEdge)
                yield return new TilePosition(x, y);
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
