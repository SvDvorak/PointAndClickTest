namespace Hulls;

/// <summary>"play check": a small page for trying the window, the mouse and the sound by hand.</summary>
sealed class HardwareCheck(App app) : IScreen
{
    readonly Picture _room = Picture.Load("rooms/landing-hall.png");
    readonly uint _text = Canvas.Colour("b9bbbf"), _mark = Canvas.Colour("dcae4a"), _line = Canvas.Colour("4a4b55");
    (int X, int Y)? _clicked;
    int _clicks, _x, _y;
    string _sound = "Not tried yet";

    (int X, string Label, Action Do)[] Buttons =>
    [
        (8, app.Fullscreen ? "Back to window" : "Fullscreen", app.ToggleFullscreen),
        (112, "Play a sound", () => _sound = app.Sounds.Play("airlock") ? "Playing an airlock, 5 seconds" : "The sound failed, see the log"),
        (216, "Close", app.Quit),
    ];

    public void Update(Controls controls)
    {
        (_x, _y) = (controls.X, controls.Y);
        if (!controls.Click) return;
        _clicked = (controls.X, controls.Y);
        _clicks++;
        foreach (var (x, _, action) in Buttons)
            if (controls.X >= x && controls.X < x + 96 && controls.Y >= 160 && controls.Y < 176) action();
    }

    public void Draw(Canvas canvas)
    {
        canvas.Fill(0, 0, Canvas.Width, Canvas.Height, Canvas.Colour("08080d"));
        canvas.Draw(_room, 0, 0);
        var fit = Fit.For(app.Window.Width, app.Window.Height);
        string[] lines =
        [
            $"Window {app.Window.Width} x {app.Window.Height}, picture at {fit.Scale}x",
            $"Pointer at {_x}, {_y}   Clicks: {_clicks}",
            $"Sound: {_sound}",
        ];
        for (var i = 0; i < lines.Length; i++) app.Font.Draw(canvas, lines[i], 8, 112 + i * Font.LineHeight, _text);
        foreach (var (x, label, _) in Buttons)
        {
            canvas.Frame(x, 160, 96, 16, _line);
            app.Font.Draw(canvas, label, x + (96 - app.Font.Measure(label)) / 2, 164, _text);
        }
        if (_clicked is { } c)
        {
            canvas.Fill(c.X - 4, c.Y, 9, 1, _mark);
            canvas.Fill(c.X, c.Y - 4, 1, 9, _mark);
        }
    }
}
