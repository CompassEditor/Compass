using System.Numerics;
using Raylib_cs;

namespace Compass.MapEditor;

public abstract class Object
{
    public required Room Parent;
    public Element? Self;
    public Vector2 Position;
    public Vector2 Dimensions = new(4);
    public bool Selected = false;
    public abstract void Create();
    public abstract void Update();
    public abstract void Render();
    public virtual Rectangle SelectionBounds =>
        new(Position.X, Position.Y, Dimensions.X, Dimensions.Y);

    public MapScene Scene =>
        (Parent.Parent.Scene as MapScene)!;
}
