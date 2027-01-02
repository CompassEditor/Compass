using System.Numerics;
using System.Reflection;
using Compass.Config;
using Compass.Presence;
using Compass.UI;
using Compass.Windows;
using Raylib_cs;

namespace Compass;

public static class Program
{
    public static readonly string Version = Assembly.GetExecutingAssembly()
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
        .InformationalVersion ?? "0.0.0";

    public const int SmallFontSize = 8;
    public const int FontSize = 16;
    public const int LargeFontSize = 64;
    public const float FontSpacing = 0.35f;

    public static Font SmallFont;
    public static Font Font;
    public static Font LargeFont;

    public static Texture2D Icon { get; private set; }

    public static bool FirstTimeUser = false;

    public static Mode? ActiveMode;

    public static bool IsRunning = true;

    public static void Main(string[] args)
    {
        new DiscordPresenceService();
        Theme.Load();
        string data;

        string configPath = Path.Combine(GetAppDataDirectory(), "config.jsonc");

        FirstTimeUser = !File.Exists(configPath);
        if (!FirstTimeUser)
            data = File.ReadAllText(configPath);
        else
            data = "{}";

        EditorConfig.Reload(data);

        // Dimensions of the greeter
        const int ScreenWidth = 700;
        const int ScreenHeight = 500;

        CreateWindow(ScreenWidth, ScreenHeight);

        if (FirstTimeUser)
            GoToMode<Setup>();
        else
            GoToMode<Greeter>();

        while (IsRunning)
        {
            ActiveMode?.Tick();
        
            if (Raylib.WindowShouldClose())
                IsRunning = false;
        }
        
        ActiveMode?.EndMode();
        Raylib.CloseWindow();
    }

    public static string GetAppDataDirectory()
    {
        string path = Path.Combine(Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData,
            Environment.SpecialFolderOption.Create), "CompassEditor"); // macos and linux will return "" if it doesn't exist

        if (!Path.Exists(path))
            Directory.CreateDirectory(path);

        return path;
    }

    public static void GoToMode<ModeType>() where ModeType : Mode =>
        ActiveMode = Activator.CreateInstance<ModeType>();

    public static void CreateWindow(int width, int height, bool resizeable = false)
    {
        if (resizeable)
            Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint | ConfigFlags.UndecoratedWindow | ConfigFlags.ResizableWindow);
        else
            Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint | ConfigFlags.UndecoratedWindow);
        Raylib.InitWindow(width, height, "Compass Editor");
        Raylib.SetTargetFPS(-1);
        Raylib.SetExitKey(KeyboardKey.Null);
        Raylib.SetTraceLogLevel(TraceLogLevel.Warning);

        Scene.LoadBGShader();

        WindowBehaviour.EnableRoundedCorners();

        string fontPath = Path.Combine(AppContext.BaseDirectory, "resources", "Lexend-Regular.ttf");
        SmallFont = Raylib.LoadFontEx(fontPath, SmallFontSize, null, 0);
        Font = Raylib.LoadFontEx(fontPath, FontSize, null, 0);
        LargeFont = Raylib.LoadFontEx(fontPath, LargeFontSize, null, 0);

        Raylib.SetTextureFilter(Font.Texture, TextureFilter.Bilinear);
        Raylib.SetTextureFilter(LargeFont.Texture, TextureFilter.Bilinear);

        string iconPath = Path.Combine(AppContext.BaseDirectory, "resources", "icon.png");
        Icon = Raylib.LoadTexture(iconPath);
    }

    public static void SetToastPositionToCorner()
    {
        Vector2 toastPos = new()
        {
            Y = Raylib.GetScreenHeight() - 6,
            X = 6
        };
        Toast.ToastPosition = toastPos;
    }

    public static void RunGreeter()
    {
        Scene.GetShaderUniforms();
    }

    public static bool IsHypr()
    {
        string? instanceSignature = Environment.GetEnvironmentVariable("HYPRLAND_INSTANCE_SIGNATURE");
        return !string.IsNullOrEmpty(instanceSignature);
    }

    private const int ResizeBorderSize = 8;
    private const int MinimumWindowWidth = 320;
    private const int MinimumWindowHeight = 240;

    private static bool IsResizingWidth;
    private static bool IsResizingHeight;
    private static bool IsResizingLeft;
    private static bool IsResizingTop;
    private static Vector2 LastResizeMousePosition;

    public static void UpdateWindowResize()
    {
        if (Raylib.IsWindowMaximized())
            return; // The window would be scaleable even in fullscreen otherwise

        Vector2 mousePosition = Raylib.GetMousePosition();
        int screenWidth = Raylib.GetScreenWidth();
        int screenHeight = Raylib.GetScreenHeight();

        bool isOverLeftEdge = mousePosition.X < ResizeBorderSize;
        bool isOverTopEdge = mousePosition.Y < ResizeBorderSize;
        bool isOverRightEdge = mousePosition.X >= screenWidth - ResizeBorderSize;
        bool isOverBottomEdge = mousePosition.Y >= screenHeight - ResizeBorderSize;

        if (Raylib.IsMouseButtonPressed(MouseButton.Left))
        {
            IsResizingLeft = isOverLeftEdge;
            IsResizingTop = isOverTopEdge;
            IsResizingWidth = isOverLeftEdge || isOverRightEdge;
            IsResizingHeight = isOverTopEdge || isOverBottomEdge;
            LastResizeMousePosition = mousePosition;
        }

        if (Raylib.IsMouseButtonReleased(MouseButton.Left))
        {
            IsResizingWidth = false;
            IsResizingHeight = false;
        }

        if (!IsResizingWidth && !IsResizingHeight)
        {
            UpdateResizeCursor(
                isOverLeftEdge || isOverRightEdge,
                isOverTopEdge || isOverBottomEdge,
                isOverLeftEdge != isOverTopEdge);
            return;
        }

        // The position is stale after the window moves, until the mouse moves again
        if (mousePosition == LastResizeMousePosition)
            return;

        LastResizeMousePosition = mousePosition;
        ResizeWindow(mousePosition);
    }

    private static void ResizeWindow(Vector2 mousePosition)
    {
        int screenWidth = Raylib.GetScreenWidth();
        int screenHeight = Raylib.GetScreenHeight();
        int newWidth = screenWidth;
        int newHeight = screenHeight;

        if (IsResizingWidth)
        {
            float requestedWidth = IsResizingLeft ? screenWidth - mousePosition.X : mousePosition.X;
            newWidth = System.Math.Max((int)requestedWidth, MinimumWindowWidth);
        }

        if (IsResizingHeight)
        {
            float requestedHeight = IsResizingTop ? screenHeight - mousePosition.Y : mousePosition.Y;
            newHeight = System.Math.Max((int)requestedHeight, MinimumWindowHeight);
        }

        if (IsResizingLeft || IsResizingTop)
        {
            Vector2 windowPosition = Raylib.GetWindowPosition();
            int newX = (int)windowPosition.X + (IsResizingLeft ? screenWidth - newWidth : 0);
            int newY = (int)windowPosition.Y + (IsResizingTop ? screenHeight - newHeight : 0);
            Raylib.SetWindowPosition(newX, newY);
        }

        Raylib.SetWindowSize(newWidth, newHeight);
    }

    private static void UpdateResizeCursor(bool isHorizontal, bool isVertical, bool isRisingDiagonal)
    {
        MouseCursor cursor = (isHorizontal, isVertical) switch
        {
            (true, true) => isRisingDiagonal ? MouseCursor.ResizeNesw : MouseCursor.ResizeNwse,
            (true, false) => MouseCursor.ResizeEw,
            (false, true) => MouseCursor.ResizeNs,
            _ => MouseCursor.Default,
        };

        Raylib.SetMouseCursor(cursor);
    }

    public static void DrawBusy(int y)
    {
        float amplitude = 0.4f;
        float widthMultiplier = (1 - amplitude) + (float.Sin((float)Raylib.GetTime()) * amplitude);

        Rectangle line = new()
        {
            X = (float)(Raylib.GetTime() * Raylib.GetScreenWidth() % Raylib.GetScreenWidth() * 2) - Raylib.GetScreenWidth(),
            Y = y,
            Width = Raylib.GetScreenWidth() * widthMultiplier,
            Height = 3
        };
        Raylib.DrawRectangleRec(line, Theme.Instance.Accent);
    }
}
