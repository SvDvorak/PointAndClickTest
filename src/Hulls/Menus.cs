using Hulls.Story;

namespace Hulls;

/// <summary>A short list to choose from. Used for conversations, the title and the pause panel.</summary>
sealed class Choices(Font font, int left, int bottom, int width, List<(string Label, Action Do, bool Heard)> items)
{
    public const int RowHeight = 11;
    public readonly List<(string Label, Action Do, bool Heard)> Items = items;
    int _hover = -1;

    int Top => bottom - Items.Count * RowHeight;
    public (int X, int Y) Middle(int index) => (left + 8, Top + index * RowHeight + RowHeight / 2);

    /// <summary>True if something was chosen.</summary>
    public bool Update(Controls c)
    {
        _hover = c.X >= left && c.X < left + width && c.Y >= Top && c.Y < bottom ? (c.Y - Top) / RowHeight : -1;
        if (!c.Click || _hover < 0) return false;
        Items[_hover].Do();
        return true;
    }

    public void Draw(Canvas canvas, bool backed)
    {
        if (backed)
        {
            canvas.Fill(0, Top - 4, Canvas.Width, Canvas.Height - Top + 4, Canvas.Colour("08080d"));
            canvas.Fill(0, Top - 4, Canvas.Width, 1, Canvas.Colour("3e3733"));
        }
        for (var i = 0; i < Items.Count; i++)
            font.Draw(canvas, Items[i].Label, left, Top + i * RowHeight + 1, Canvas.Colour(i == _hover ? "dcae4a" : Items[i].Heard ? "676973" : "b9bbbf"));
    }
}

static class Pointer
{
    public static void Draw(Canvas canvas, int x, int y, string colour)
    {
        if ((uint)x >= Canvas.Width || (uint)y >= Canvas.Height) return;
        uint ink = Canvas.Colour("08080d"), fill = Canvas.Colour(colour);
        for (var row = 0; row < 9; row++)       // a small arrow
        {
            var width = row < 7 ? row + 1 : 9 - row + 1;
            canvas.Fill(x, y + row, width + 1, 1, ink);
            if (row > 0 && width > 1) canvas.Fill(x + 1, y + row, width - 1, 1, fill);
        }
    }
}

sealed class TitleScreen : IScreen
{
    readonly Outside _view = new();
    Choices _choices;
    int _x = -1, _y = -1;
    public bool DrawsPointer => true;
    public Choices List => _choices;

    public TitleScreen(IHost host, Book book)
    {
        host.Sounds.Hold(new Dictionary<string, float>(), 2);
        host.Sounds.Music("arrival");
        void Start() => host.Show(new RoomScreen(host, book, Rulebook.NewGame()));
        Choices Menu(params (string, Action, bool)[] items) => new(host.Font, 22, 164, items.Max(i => host.Font.Measure(i.Item1)) + 6, [.. items]);
        var saved = Saves.Read(book);
        _choices = null!;
        void Main() => _choices = saved == null
            ? Menu(("New game", Start, false), ("Quit", host.Quit, false))
            : Menu(("Continue", () => host.Show(new RoomScreen(host, book, saved)), false), ("New game", Sure, false), ("Quit", host.Quit, false));
        void Sure() => _choices = Menu(("Keep my saved game", Main, false), ("Start over and lose it", Start, false));
        Main();
    }

    public void Update(Controls c)
    {
        (_x, _y) = (c.X, c.Y);
        _view.Update(1 / 60.0);
        _choices.Update(c);
    }

    public void Draw(Canvas canvas)
    {
        _view.Draw(canvas);
        foreach (var x in new[] { 23, 22 })     // twice, so the strokes are two pixels thick
        {
            CarvingPage.Write(canvas, "title", "SEVENTY-THREE", x, 20);
            CarvingPage.Write(canvas, "title", "HULLS", x, 44);
        }
        _choices.Draw(canvas, false);
        Pointer.Draw(canvas, _x, _y, "b9bbbf");
    }
}

/// <summary>Volume, fullscreen and back to the title, laid over the stopped game.</summary>
sealed class PauseScreen(IHost host, Book book, RoomScreen game) : IScreen
{
    int _x = -1, _y = -1;
    public bool DrawsPointer => true;

    public Choices List => new(host.Font, 118, 118, 100,
    [
        ("Back to the game", () => host.Show(game), false),
        ($"Volume {host.Settings.Volume}%  louder", () => Volume(10), false),
        ($"Volume {host.Settings.Volume}%  quieter", () => Volume(-10), false),
        (host.Fullscreen ? "Back to a window" : "Fullscreen", host.ToggleFullscreen, false),
        ("Back to the title", () => host.Show(new TitleScreen(host, book)), false),
    ]);

    void Volume(int by)
    {
        host.Settings.Volume = Math.Clamp(host.Settings.Volume + by, 0, 100);
        host.Settings.Write();
        host.Sounds.Volume(host.Settings.Volume / 100f);
        host.Sounds.Play("lever");
    }

    public void Update(Controls c)
    {
        (_x, _y) = (c.X, c.Y);
        if (c.Skip) host.Show(game);
        else List.Update(c);
    }

    public void Draw(Canvas canvas)
    {
        game.Draw(canvas, false);
        canvas.Dim(0.3);
        canvas.Fill(108, 44, 116, 82, Canvas.Colour("08080d"));
        canvas.Frame(108, 44, 116, 82, Canvas.Colour("4a4b55"));
        host.Font.Draw(canvas, "Paused", 118, 50, Canvas.Colour("676973"));
        var list = List;
        list.Update(new Controls(_x, _y, false, false, false, false));
        list.Draw(canvas, false);
        Pointer.Draw(canvas, _x, _y, "b9bbbf");
    }
}

/// <summary>Starts in silence, then the credits roll. A click goes back to the title.</summary>
sealed class CreditsScreen(IHost host, Book book) : IScreen
{
    readonly string[] _lines = File.ReadAllLines(Files.Asset("credits.txt"));
    double _time;
    public bool DrawsPointer => true;
    static readonly Dictionary<string, float> Nothing = [];
    double Gone => Math.Max(0, _time - 3) * 14;

    public void Update(Controls c)
    {
        _time += 1 / 60.0;
        host.Sounds.Hold(Nothing, 3);
        host.Sounds.Music(_time > 3.5 ? "ending" : null);       // the credits start in silence
        if (_time > 1.5 && (c.Click || c.Skip) || Gone > Canvas.Height + _lines.Length * Font.LineHeight + 20) host.Show(new TitleScreen(host, book));
    }

    public void Draw(Canvas canvas)
    {
        canvas.Fill(0, 0, Canvas.Width, Canvas.Height, Canvas.Colour("08080d"));
        for (var i = 0; i < _lines.Length; i++)
        {
            var y = Canvas.Height + i * Font.LineHeight - (int)Gone;
            if (y > -Font.LineHeight && y < Canvas.Height)
                host.Font.Draw(canvas, _lines[i], (Canvas.Width - host.Font.Measure(_lines[i])) / 2, y, Canvas.Colour(i == 0 ? "d8c896" : "8b8d95"));
        }
    }
}

/// <summary>The crew book turning from Lost to Ashore: three names slowly, then all the rest faster than they can be read.</summary>
sealed class BookPages(Font font, Action<string>? sound = null)
{
    const int Rows = 14, PerSpread = Rows * 2;
    readonly string[] _names = File.ReadAllLines(Files.Asset("names.txt"));
    double _time;

    public int Count => _names.Length;
    public bool Finished => _time > 18.5;
    public void Update(double seconds)
    {
        var before = Ashore;
        _time += seconds;
        if (Ashore == before) return;
        if (Ashore <= 3) sound?.Invoke("sign");                                             // the ink moving by itself
        else if (Ashore / PerSpread != before / PerSpread || before == 3) sound?.Invoke("page");
    }

    int Ashore => _time switch
    {
        < 3 => 0,
        < 5.5 => 1,
        < 7.5 => 2,
        < 9 => 3,
        _ => Math.Min(_names.Length, 3 + (int)(Math.Pow((_time - 9) / 7, 1.6) * (_names.Length - 3))),
    };

    public void Draw(Canvas canvas)
    {
        uint paper = Canvas.Colour("d8c896"), shade = Canvas.Colour("a07050"), ink = Canvas.Colour("35211b"), red = Canvas.Colour("7a4e38");
        canvas.Fill(0, 0, Canvas.Width, Canvas.Height, Canvas.Colour("08080d"));
        canvas.Fill(8, 8, 304, 164, shade);
        canvas.Fill(9, 9, 302, 161, paper);
        canvas.Fill(159, 8, 2, 164, shade);
        var done = Ashore;
        var first = Math.Min(done, _names.Length - 1) / PerSpread * PerSpread;
        for (var i = 0; i < PerSpread && first + i < _names.Length; i++)
        {
            int x = 16 + i / Rows * 152, y = 16 + i % Rows * Font.LineHeight;
            font.Draw(canvas, _names[first + i], x, y, ink, false);
            var after = x + font.Measure(_names[first + i]) + 4;
            var ashore = first + i < done;
            font.Draw(canvas, ashore ? "Ashore." : "Lost.", after, y, ashore ? ink : red, false);
        }
    }

    public int Widest => _names.Max(n => font.Measure(n) + 4 + font.Measure("Ashore."));
}
