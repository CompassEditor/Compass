using System.Diagnostics;
using System.Numerics;
using System.Runtime;
using Compass.Presence;
using Compass.UI;
using Compass.Windows;
using NativeFileDialogSharp;
using Raylib_cs;

namespace Compass;

public sealed class Workspace : Mode
{
    public static Project CurrentProject = new();
    public PresenceTracker Tracker;
    public Workspace()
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

        Tracker = new();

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
        EnsureDocumentIsOpen();
        
        Interactive.Root?.Update();
        Scene.SetUniformsToDefault();
        
        Scene? scene = CurrentProject.SelectedDocument?.Scene;
        scene?.UpdateDefaultKeybinds();
        scene?.Update();
    }

    public override void Render()
    {
        CurrentProject.SelectedDocument?.Scene?.Render();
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

    private static void UpdateKeybinds()
    {
        HandleFileDialogResult();
        if (Raylib.IsKeyPressed(KeyboardKey.O) && Raylib.IsKeyDown(KeyboardKey.LeftControl))
            OpenFile();

        if (Raylib.IsKeyPressed(KeyboardKey.W) && Raylib.IsKeyDown(KeyboardKey.LeftControl))
            CloseSelectedDocument();

        if (Raylib.IsKeyPressed(KeyboardKey.F5) && Raylib.IsKeyDown(KeyboardKey.LeftControl))
        {
            string executable = Environment.ProcessPath!;
            Process.Start(new ProcessStartInfo(executable) { UseShellExecute = true });
            Environment.Exit(0);
        }
    }

    private static void CloseSelectedDocument()
    {
        if (CurrentProject.SelectedDocument is not Document document)
            return;
    
        CurrentProject.Close(document);
    
        // This ensures the GC immediately collects garbage. Tests showed that it doesn't immediately
        // clean up even if hundreds of tabs were closed in quick succession. Keeps my RAM happy!
        GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
        GC.Collect(2, GCCollectionMode.Aggressive, blocking: true, compacting: true);
    }

    private static void EnsureDocumentIsOpen()
    {
        if (CurrentProject.SelectedDocument is null)
            CurrentProject.Show(new Document(CurrentProject, string.Empty));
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

    private static Task<DialogResult>? FileDialogTask;
    
    private static void OpenFile() =>
        FileDialogTask ??= Task.Run(() => Dialog.FileOpen());
    
    private static void HandleFileDialogResult()
    {
        if (FileDialogTask is not { IsCompleted: true } completedTask)
            return;
    
        FileDialogTask = null;
    
        DialogResult result = completedTask.Result;
        if (!result.IsOk)
            return;
    
        if (Document.TryOpenDocument(result.Path) is null)
            Toast.CreateToast(Toast.ToastType.Bad, $"Unsupported file format: {Path.GetExtension(result.Path)}");
    }
}
