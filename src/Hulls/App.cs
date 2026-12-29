using MoonWorks;
using MoonWorks.Graphics;
using MoonWorks.Input;
using SDL3;
using Hulls.Story;

namespace Hulls;

/// <summary>What the player did this frame, in picture coordinates.</summary>
readonly record struct Controls(int X, int Y, bool Click, bool Look, bool Reveal, bool Skip)
{
    public bool OnPicture => (uint)X < Canvas.Width && (uint)Y < Canvas.Height;
}

interface IScreen
{
    /// <summary>True if the screen paints its own pointer, so the Windows one is hidden over the picture.</summary>
    bool DrawsPointer => false;
    void Update(Controls controls);
    void Draw(Canvas canvas);
}

/// <summary>What a screen needs from its surroundings, with or without a window.</summary>
interface IHost
{
    Font Font { get; }
    Sounds Sounds { get; }
    Settings Settings { get; }
    bool Fullscreen { get; }
    void ToggleFullscreen();
    void Show(IScreen screen);
    void Save(Situation now);
    void Quit();
}

/// <summary>The window and the main loop.</summary>
sealed class App : Game, IHost
{
    readonly Canvas _canvas = new();
    readonly Display _display;
    long _fullscreenReady;

    public Font Font { get; } = new("font.txt");
    public Sounds Sounds { get; }
    public Settings Settings { get; } = Settings.Read();
    public IScreen Screen;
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
        SDL.SDL_GetDisplayUsableBounds(SDL.SDL_GetPrimaryDisplay(), out var area);
        var scale = (uint)StartScale(area.w, area.h);
        MainWindow.SetSize(Canvas.Width * scale, Canvas.Height * scale);
        Sounds.Volume(Settings.Volume / 100f);
        if (Settings.Fullscreen) MainWindow.SetScreenMode(ScreenMode.Fullscreen);
        Screen = first(this);
    }

    public void Show(IScreen screen) => Screen = screen;
    public void Save(Situation now) => Saves.Write(now);

    /// <summary>The largest whole-number size that takes up at most four fifths of the screen height.</summary>
    public static int StartScale(int width, int height) => Math.Max(1, Math.Min(width / Canvas.Width, height * 4 / 5 / Canvas.Height));

    /// <summary>Ignores quick repeats, because a second press would undo the first.</summary>
    public void ToggleFullscreen()
    {
        if (Environment.TickCount64 < _fullscreenReady) return;
        _fullscreenReady = Environment.TickCount64 + 500;
        Settings.Fullscreen = !Fullscreen;
        Settings.Write();
        MainWindow.SetScreenMode(Settings.Fullscreen ? ScreenMode.Fullscreen : ScreenMode.Windowed);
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
        var hide = Screen.DrawsPointer && controls.OnPicture;
        if (hide == Inputs.Mouse.Visible) { if (hide) Inputs.Mouse.Hide(); else Inputs.Mouse.Show(); }
        Screen.Update(controls);
    }

    protected override void Draw(double alpha)
    {
        Screen.Draw(_canvas);
        _display.Present(_canvas, MainWindow);
    }
}
