using System.Reflection;
using Hulls.Story;
using MoonWorks.Audio;
using MoonWorks.Graphics;
using MoonWorks.Storage;
using SDL3;

namespace Hulls;

/// <summary>
/// "--headless FOLDER": plays and checks the game without ever opening a window.
/// The report (log.txt) and pictures go to the folder. The exit code is 1 if anything fails.
/// </summary>
sealed class Headless : IHost
{
    readonly Canvas _canvas = new();
    int _passed, _failed;

    public Font Font { get; } = new("font.txt");
    public Sounds Sounds { get; private set; } = new(null, null);

    void Expect(bool ok, string what)
    {
        if (ok) _passed++; else _failed++;
        Files.Log($"{(ok ? "ok  " : "FAIL")} {what}");
    }

    public int Run()
    {
        CheckLayout();
        CheckGraphicsCard();
        CheckSound();
        PlayLandingHall();
        Files.Log($"{_passed} passed, {_failed} failed");
        return _failed > 0 ? 1 : 0;
    }

    void CheckLayout()
    {
        Expect(Fit.For(5120, 1440).ToGame(1279, 0).X == -1 && Fit.For(5120, 1440).ToGame(1280, 0) == (0, 0), "clicks beside the picture stay outside it");
        Expect(App.StartScale(5120, 1400) == 6 && App.StartScale(1920, 1040) == 4 && App.StartScale(300, 200) == 1, "the first window size suits the screen");
        const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789.,!?'\":;-()/&+=*#%×Ωéöäå";
        Expect(letters.All(Font.Has), "every letter is in the font");
    }

    /// <summary>The engine only hands these out together with a window, so they are made directly here.</summary>
    static T Make<T>(params object[] with) =>
        (T)Activator.CreateInstance(typeof(T), BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public, null, with, null)!;

    void CheckGraphicsCard()
    {
        if (!SDL.SDL_Init(SDL.SDL_InitFlags.SDL_INIT_VIDEO)) { Expect(false, "graphics start: " + SDL.SDL_GetError()); return; }
        using var storage = new TitleStorage(AppContext.BaseDirectory);
        var device = Make<GraphicsDevice>(storage, ShaderFormat.SPIRV | ShaderFormat.DXIL | ShaderFormat.DXBC, false);
        var display = new Display(device);
        _canvas.Draw(Picture.Load("rooms/landing-hall.png"), 0, 0);
        foreach (var (w, h, scale) in new[] { (1920u, 1080u, 6), (5120u, 1440u, 8), (1300u, 730u, 4), (900u, 500u, 2), (320u, 180u, 1) })
        {
            var fit = Fit.For(w, h);
            var pixels = display.Render(_canvas, w, h);
            long wrong = 0;
            for (var y = 0; y < h; y++)
                for (var x = 0; x < w; x++)
                {
                    var (gx, gy) = fit.ToGame(x, y);
                    var expected = (uint)gx < Canvas.Width && (uint)gy < Canvas.Height ? _canvas.Pixels[gy * Canvas.Width + gx] : 0xFF000000;
                    if ((pixels[y * w + x] | 0xFF000000) != (expected | 0xFF000000)) wrong++;
                }
            Expect(wrong == 0 && fit.Scale == scale, $"{w}x{h} is drawn at {fit.Scale}x with {wrong} wrong pixels");
        }
    }

    void CheckSound()
    {
        var device = Make<AudioDevice>();
        Sounds = new Sounds(device, new TitleStorage(AppContext.BaseDirectory));
        Sounds.Volume(0);
        Expect(Sounds.Play("airlock"), "a sound file plays, muted");
        Expect(!Sounds.Play("no-such-sound"), "a missing sound is reported and survived");
    }

    /// <summary>Clicks through the Landing Hall the way a player would, much faster than real time.</summary>
    void PlayLandingHall()
    {
        var book = Book.Load(Files.Asset("story"));
        var game = new RoomScreen(this, book, "landing");
        var idle = new Controls(-1, -1, false, false, false, false);
        void Run(double seconds) { for (var i = 0; i < seconds * 60; i++) game.Update(idle); }
        void Shot(string name) { game.Draw(_canvas); _canvas.Save(Path.Combine(Files.Home, name + ".bmp")); }
        Controls On(string spot, bool look) => game.Room.Spots.First(s => s.Id == spot) is var s && look
            ? new(s.Left + 2, s.Top + 2, false, true, false, false) : new(s.Left + 2, s.Top + 2, true, false, false, false);
        bool Settle()       // clicks through speech until nothing is happening
        {
            for (var i = 0; i < 1200 && game.Busy; i++) game.Update(i % 20 == 19 && game.Waiting ? idle with { Click = true } : idle);
            return !game.Busy;
        }

        Run(2);
        Expect(game.Saying == "Nobody aboard. Nothing running. Good.", "Teo speaks on arrival");
        Shot("1-arrival");
        Expect(Settle(), "the opening ends");
        game.Update(On("battery_spot", false));
        Run(0.6);
        Shot("2-walking");
        Expect(Settle() && game.Now.Facts.Contains("battery"), "walks to the cart and takes the battery");
        game.Update(On("cup_spot", false));
        Expect(Settle() && game.Now.Facts.Contains("cup"), "takes the cup");
        Run(5);
        Shot("3-murmur");
        game.Update(On("lever_carving", true));
        Run(0.1);
        Shot("4-carving");
        game.Update(idle with { Click = true });
        Settle();
        for (var i = 0; i < 60 * 40 && !game.Now.Facts.Contains("first_burn"); i++) game.Update(idle);
        Run(0.9);
        Shot("5-burn");
        Expect(Settle() && game.Now.Facts.Contains("first_burn"), "the engines fire and the scene ends");
        game.Update(new Controls(4 + 2 * 22 + 5, 165, true, false, false, false));
        game.Update(On("doors", false) with { Click = false });
        Shot("6-holding");
        game.Update(On("doors", false));
        Settle();
        foreach (var spot in game.Room.Spots.Where(s => s.When.Holds(game.Now.Facts)).ToList())
        {
            game.Update(On(spot.Id, true));
            Expect(game.Busy, $"looking at the {spot.Name} ({spot.Id}) says something");
            game.Update(idle with { Click = true });
            Settle();
        }
        var spoken = book.Rules.SelectMany(r => r.Steps).Where(s => s.Do is "say" or "murmur").SelectMany(s => s.Text).Distinct().Where(c => !Font.Has(c)).ToArray();
        var carved = book.Carvings.Values.SelectMany(c => c.Lines).SelectMany(l => l.Text).Distinct().Where(c => !CarvingPage.CanCarve(c)).ToArray();
        Expect(spoken.Length + carved.Length == 0, "every letter used in the story can be drawn " + string.Concat(spoken) + string.Concat(carved));
    }
}
