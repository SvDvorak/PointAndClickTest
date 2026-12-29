using MoonWorks;
using MoonWorks.Graphics;
using MoonWorks.Input;
using SDL3;

namespace Hulls;

/// <summary>What the player did this frame, in picture coordinates.</summary>
readonly record struct Controls(int X, int Y, bool Click, bool Look, bool Reveal, bool Skip)
{
    public bool OnPicture => (uint)X < Canvas.Width && (uint)Y < Canvas.Height;
}

interface IScreen
{
    void Update(Controls controls);
    void Draw(Canvas canvas);
}

/// <summary>The window and the main loop.</summary>
sealed class App : Game
{
    readonly Canvas _canvas = new();
    readonly Display _display;
    long _fullscreenReady;

    public readonly Font Font = new("font.txt");
    public readonly Sounds Sounds;
    public IScreen Screen;
    public Display Display => _display;
    public Canvas Canvas => _canvas;
    public Window Window => MainWindow;
    public bool Fullscreen => MainWindow.ScreenMode == ScreenMode.Fullscreen;

    public App(Func<App, IScreen> first) : base(
        new AppInfo("SeventyThreeHulls", "Engine"),
        new WindowCreateInfo("Seventy-Three Hulls", Canvas.Width * 2, Canvas.Height * 2, ScreenMode.Windowed, systemResizable: true),
        FramePacingSettings.CreateCapped(60, 4),
        ShaderFormat.SPIRV | ShaderFormat.DXIL | ShaderFormat.DXBC)
    {
        _display = new Display(GraphicsDevice);
        Sounds = new Sounds(AudioDevice, RootTitleStorage);
        SDL.SDL_SetWindowMinimumSize(MainWindow.Handle, Canvas.Width, Canvas.Height);
        var scale = (uint)StartScale();
        MainWindow.SetSize(Canvas.Width * scale, Canvas.Height * scale);
        Screen = first(this);
    }

    /// <summary>The largest whole-number size that takes up at most four fifths of the screen height.</summary>
    static int StartScale()
    {
        SDL.SDL_GetDisplayUsableBounds(SDL.SDL_GetPrimaryDisplay(), out var area);
        return Math.Max(1, Math.Min(area.w / Canvas.Width, area.h * 4 / 5 / Canvas.Height));
    }

    /// <summary>Ignores quick repeats, because a second press would undo the first.</summary>
    public void ToggleFullscreen()
    {
        if (Environment.TickCount64 < _fullscreenReady) return;
        _fullscreenReady = Environment.TickCount64 + 500;
        MainWindow.SetScreenMode(Fullscreen ? ScreenMode.Windowed : ScreenMode.Fullscreen);
    }

    protected override void Step() { }

    protected override void Update(TimeSpan delta)
    {
        var keys = Inputs.Keyboard;
        if (keys.IsPressed(KeyCode.F11)) ToggleFullscreen();
        var (x, y) = Fit.For(MainWindow.Width, MainWindow.Height).ToGame(Inputs.Mouse.X, Inputs.Mouse.Y);
        var controls = new Controls(x, y, false, false, keys.IsDown(KeyCode.Space), keys.IsPressed(KeyCode.Escape));
        if (controls.OnPicture)
            controls = controls with { Click = Inputs.Mouse.LeftButton.IsPressed, Look = Inputs.Mouse.RightButton.IsPressed };
        Screen.Update(controls);
    }

    protected override void Draw(double alpha)
    {
        Screen.Draw(_canvas);
        _display.Present(_canvas, MainWindow);
    }
}
