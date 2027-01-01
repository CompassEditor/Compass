using System.Diagnostics;
using System.Numerics;
using System.Runtime;
using Compass.ImageViewer;
using Compass.MapEditor;
using Compass.Presence;
using Compass.UI;
using Compass.Windows;
using NativeFileDialogSharp;
using Raylib_cs;

namespace Compass;

public class Session : Mode
{
    public List<User> Users = new();
    public User PrimaryUser;

    public Session()
    {
        // Be a tidy kiwi
        Raylib.UnloadFont(Program.Font);
        Raylib.UnloadFont(Program.LargeFont);
        Raylib.CloseWindow();
        Program.CreateWindow(1280, 720, true);

        unsafe { WindowBehaviour.Install((nint)Raylib.GetWindowHandle()); }

        if (!Program.IsHypr())
            Raylib.MaximizeWindow();

        UIBuild.BuildEssentials();

        PrimaryUser = new() { IsPrimaryUser = true };

        Scene.GetShaderUniforms();
    }

    public override void Update()
    {
        if (Raylib.WindowShouldClose())
        {
            EndMode();
            return;
        }
        
        if (!Program.IsHypr())
            Program.UpdateWindowResize();

        SetToastPositionToSidebar();

        UpdateKeybinds();
        EnsureTabsAreOk();

        Interactive.Root?.Update();
        Scene.SetUniformsToDefault();
        Program.Tabs[Program.SelectedTab].UpdateScene();
    }

    public override void Render()
    {
        Program.Tabs[Program.SelectedTab].RenderScene();
        Interactive.Root?.Render();

#if DEBUG
        int fpsPadding = 6;
        Raylib.DrawFPS(SideBar.BarWidth + ActionBar.BarWidth + fpsPadding, TabBar.BarHeight + TabBar.BarPadding + fpsPadding);
#endif
    }

    public override void EndMode()
    {
        // ideally Compass should backup any non-saved files in ~/.local/share/CompassEditor/cache, or whatever the alternative is on windows
    }

    private void UpdateKeybinds()
    {
        if (Raylib.IsKeyPressed(KeyboardKey.O) && Raylib.IsKeyDown(KeyboardKey.LeftControl))
            OpenFile();

        if (Raylib.IsKeyPressed(KeyboardKey.W) && Raylib.IsKeyDown(KeyboardKey.LeftControl))
        {
            Tab tab = Program.Tabs[Program.SelectedTab];
            tab.Scene?.Destroy();
            tab.Parent?.Children.Remove(Program.Tabs[Program.SelectedTab]);

            Program.Tabs.Remove(tab);

            // This ensures the GC immediately collects garbage. Tests showed that it doesn't immediately
            // clean up even if hundreds of tabs were closed in quick succession. Keeps my RAM happy!
            GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
            GC.Collect(2, GCCollectionMode.Aggressive, blocking: true, compacting: true);
        }

        if (Raylib.IsKeyPressed(KeyboardKey.F5) && Raylib.IsKeyDown(KeyboardKey.LeftControl))
        {
            string executable = Environment.ProcessPath!;
            Process.Start(new ProcessStartInfo(executable) { UseShellExecute = true });
            Environment.Exit(0);
        }
    }

    private void EnsureTabsAreOk()
    {
        if (Program.Tabs.Count == 0)
        {
            Tab tab = TabBar.Instance!.NewTab();
            BlankScene scene = new(tab, string.Empty);
            Program.Tabs.Add(tab);
        }

        if (Program.Tabs.Count <= Program.SelectedTab)
            Program.SelectedTab = 0; // fallback, in case something goes horribly wrong! (blame Dax's shoddy programming)
    }

    private static void SetToastPositionToSidebar()
    {
        Vector2 toastPos = new()
        {
            Y = Raylib.GetScreenHeight() - 6,
            X = 6 + SideBar.BarWidth + ActionBar.BarWidth
        };
        Toast.ToastPosition = toastPos;
    }

    private static void OpenFile()
    {
        DialogResult result = Dialog.FileOpen();
        if (!result.IsOk)
            return;

        string path = result.Path;

        Tab tab = TabBar.Instance!.NewTab();
        if (TryCreateScene(tab, path) is not null)
        {
            Program.Tabs.Add(tab);
            Program.SelectedTab = Program.Tabs.IndexOf(tab);
        } else
        {
            Toast.CreateToast(Toast.ToastType.Bad, $"Unsupported file format: {Path.GetExtension(path).ToLowerInvariant()}");
        }
    }

    private static Scene? TryCreateScene(Tab tab, string path) =>
        Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".bin" => new MapScene(tab, path),
            ".png" => new ImageScene(tab, path),
            _ => null
        };
}
