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
/// "--headless FOLDER soak MINUTES" plays at normal speed instead, muted, and watches memory and speed.
/// </summary>
sealed class Headless : IHost
{
    readonly Canvas _canvas = new();
    int _passed, _failed;
    readonly HashSet<string> _heard = [];

    public Font Font { get; } = new("font.txt");
    public Sounds Sounds { get; private set; } = new(null, null);
    public Settings Settings { get; } = new();
    public bool Fullscreen => false;
    IScreen? _screen;
    public void ToggleFullscreen() { }
    public void Quit() { }
    public void Show(IScreen screen) => _screen = screen;
    public void Save(Situation now) { if (Situation.FromJson(now.ToJson()) == null) throw new InvalidDataException("This can't be saved."); }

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
        CheckStory();
        CheckSaves();
        PlayEverything();
        var silent = _heard.Select(n => n.Replace("music: ", "")).Where(n => !File.Exists(Files.Asset($"sounds/{n}.wav"))).Order().ToList();
        Files.Log($"     sounds asked for but not made yet: {(silent.Count == 0 ? "none" : string.Join(", ", silent))}");
        Files.Log($"{_passed} passed, {_failed} failed");
        return _failed > 0 ? 1 : 0;
    }

    /// <summary>A long session at normal speed: real sound (muted), real drawing, random clicks through the whole game.</summary>
    public int Soak(double minutes)
    {
        if (!SDL.SDL_Init(SDL.SDL_InitFlags.SDL_INIT_VIDEO)) { Expect(false, "graphics start: " + SDL.SDL_GetError()); return 1; }
        using var storage = new TitleStorage(AppContext.BaseDirectory);
        var display = new Display(Make<GraphicsDevice>(storage, ShaderFormat.SPIRV | ShaderFormat.DXIL | ShaderFormat.DXBC, false));
        Sounds = new Sounds(Make<AudioDevice>(), new TitleStorage(AppContext.BaseDirectory));
        Sounds.Volume(0);
        var book = Book.Load(Files.Asset("story"));
        var starts = new Check(book).Situations();
        var random = new Random(73);
        var self = System.Diagnostics.Process.GetCurrentProcess();
        System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew(), work = new();
        double worst = 0, total = 0, early = 0, last = 0;
        long frames = 0, inSpan = 0;
        for (var next = 30.0; clock.Elapsed.TotalMinutes < minutes; frames++)
        {
            if (frames % (60 * 45) == 0 || _screen is TitleScreen) _screen = new RoomScreen(this, book, Situation.FromJson(starts[random.Next(starts.Count)])!);
            work.Restart();
            var roll = random.Next(1000);
            _screen!.Update(new Controls(random.Next(Canvas.Width), random.Next(Canvas.Height), roll < 25, roll is >= 25 and < 32, false, roll == 999 && random.Next(8) == 0));
            _screen.Draw(_canvas);
            var ms = work.Elapsed.TotalMilliseconds;
            if (frames > 60) worst = Math.Max(worst, ms);
            (total, inSpan) = (total + ms, inSpan + 1);
            if (frames % 60 == 0) display.Render(_canvas, 1920, 1080);
            if (clock.Elapsed.TotalSeconds > next)
            {
                self.Refresh();
                last = self.PrivateMemorySize64 / 1e6;
                if (early == 0 && next >= Math.Min(180, minutes * 20)) early = last;        // after everything has been loaded once
                Files.Log($"     {next / 60:0.0} min  memory {last:0} MB  managed {GC.GetTotalMemory(false) / 1e6:0} MB  handles {self.HandleCount}  threads {self.Threads.Count}  frame {total / inSpan:0.00} ms, worst {worst:0.0} ms");
                (total, inSpan, worst, next) = (0, 0, 0, next + 30);
            }
            var ahead = frames / 60.0 - clock.Elapsed.TotalSeconds;
            if (ahead > 0.002) Thread.Sleep((int)(ahead * 1000));
        }
        Expect(last < early * 1.25 + 20, $"{minutes} minutes of play: memory went from {early:0} to {last:0} MB, {frames} frames");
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
        Sounds.Hold(new Dictionary<string, float> { ["drone"] = 1, ["landing"] = 0.5f }, 0.1f);
        Thread.Sleep(150);
        Sounds.Hold(new Dictionary<string, float> { ["landing"] = 1 }, 0.1f);
        Thread.Sleep(150);
        Expect(Sounds.Looping.Single() == "landing", "loops start, change level and fade out, muted");
        Sounds = new Sounds(null, null) { Heard = name => _heard.Add(name) };     // the rest runs far too fast to play
    }

    void CheckStory()
    {
        var check = new Check(Book.Load(Files.Asset("story")));
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var ok = check.Run();
        foreach (var line in check.Report) Files.Log("     " + line);
        foreach (var line in check.Problems) Files.Log("FAIL " + line);
        Expect(ok, $"every order of actions can still finish the game ({check.Problems.Count} problems, {clock.Elapsed.TotalSeconds:0.0} s)");
    }

    void CheckSaves()
    {
        var book = Book.Load(Files.Asset("story"));
        var now = Rulebook.NewGame();
        Saves.Write(now);
        now.Facts.Add("battery");
        Saves.Write(now);
        Expect(Saves.Read(book)?.Facts.Contains("battery") == true, "a save can be read back");
        File.WriteAllText(Path.Combine(Files.Home, "save.json"), "{ damaged");
        Expect(Saves.Read(book) is { } spare && !spare.Facts.Contains("battery"), "a damaged save falls back to the previous one");
        foreach (var f in new[] { "save.json", "save.previous.json" }) File.Delete(Path.Combine(Files.Home, f));
        Expect(Saves.Read(book) == null, "no save means no Continue");
    }

    void Try(string what, Action test)
    {
        try { test(); }
        catch (Exception e) { Expect(false, $"{what}: {e.Message}\n{e.StackTrace}"); }
    }

    void PlayEverything()
    {
        void Shot(string name, IScreen screen) { screen.Draw(_canvas); _canvas.Save(Path.Combine(Files.Home, name + ".bmp")); }
        PlayTest New() => new(this, () => _screen, Expect, Shot);
        Try("text", New().Text);
        foreach (var (coreFirst, ending) in new[] { (false, "COME BACK WITH ME."), (true, "GO AND FIND THEM."), (true, "COME BACK WITH ME."), (false, "GO AND FIND THEM.") })
            Try($"walkthrough, core first: {coreFirst}, {ending}", () =>
            {
                Files.Log($"--- walkthrough, {(coreFirst ? "core back first" : "message first")}, {ending}");
                var play = New();
                var trace = new List<string>();
                Sounds.Trace = line => trace.Add(FormattableString.Invariant($"{play.Seconds:0.00} {line}"));
                Sounds.Hold(new Dictionary<string, float>(), 0);
                Sounds.Music(null);
                trace.Clear();
                play.Walkthrough(coreFirst, ending, pictures: !coreFirst && ending.StartsWith("COME"));
                Files.Log($"     {play.Clicks} clicks, {play.Seconds / 60:0.0} minutes if every line were read in half a second");
                Sounds.Trace = null;
                File.WriteAllLines(Path.Combine(Files.Home, $"sounds-{(coreFirst ? "core" : "message")}-{(ending.StartsWith("COME") ? "home" : "find")}.txt"), trace);
                if (!coreFirst && ending.StartsWith("COME")) File.WriteAllLines(Path.Combine(Files.Home, "script.txt"), play.Lines);
            });
        foreach (var seed in new[] { 1, 2 }) Try($"random clicking, seed {seed}", () => New().Monkey(seed, 60));
        var book = Book.Load(Files.Asset("story"));
        Try("menus", () =>
        {
            var title = new TitleScreen(this, book);
            Shot("title", title);
            Expect(title.List.Items.Count == 2, "without a save the title offers New game and Quit");
            var (x, y) = title.List.Middle(0);
            title.Update(new Controls(x, y, true, false, false, false));
            var game = _screen as RoomScreen;
            Expect(game != null, "New game starts the game");
            for (var i = 0; i < 400 && game!.Busy; i++) game.Update(new Controls(1, 1, i % 30 == 0, false, false, false));
            game!.Update(new Controls(1, 1, false, false, false, true));
            Expect(_screen is PauseScreen, "Escape pauses");
            Shot("pause", _screen!);
            _screen!.Update(new Controls(1, 1, false, false, false, true));
            Expect(_screen == game, "Escape again goes back to the same game");
            foreach (var (state, times) in new[] { ("outside", new[] { 0.0 }), ("outside_burn", [0.5, 3, 7]), ("fold_1", [0.4, 0.9, 1.6]), ("fold_2", [0.5, 1.0, 1.8]), ("gone", [0]) })
                foreach (var time in times)
                {
                    var view = new Outside { State = state };
                    view.Update(time);
                    view.Draw(_canvas);
                    _canvas.Save(Path.Combine(Files.Home, $"view-{state}-{time * 10:00}.bmp"));
                }
            var pages = new BookPages(Font);
            var at = 0.0;
            foreach (var time in new[] { 1, 6, 8, 13, 17 })
            {
                for (; at < time; at += 0.1) pages.Update(0.1);
                pages.Draw(_canvas);
                _canvas.Save(Path.Combine(Files.Home, $"book-{time:00}.bmp"));
            }
            var credits = new CreditsScreen(this, book);
            for (var i = 0; i < 60 * 14; i++) credits.Update(new Controls(1, 1, false, false, false, false));
            Shot("credits", credits);
        });
    }
}
