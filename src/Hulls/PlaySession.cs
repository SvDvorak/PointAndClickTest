using System.IO.Compression;
using Hulls.Story;

namespace Hulls;

/// <summary>
/// "--play FOLDER move move ...": lets somebody play without a window, one move at a time. Each call repeats all
/// earlier moves from FOLDER/moves.txt, makes the new ones, tells what could be seen, and saves the screen as a picture.
/// </summary>
sealed class PlaySession(string folder) : IHost
{
    const int Zoom = 4;
    const double Frame = 1 / 60.0;

    readonly Canvas _canvas = new();
    readonly Book _book = Book.Load(Files.Asset("story"));
    IScreen _screen = null!;
    bool _tell, _over;
    int _move, _scenes, _x = -1, _y = -1;
    double _clock;
    string _lastMurmur = "", _lastLurch = "";
    (string, string)? _lastSaid;

    public Font Font { get; } = new("font.txt");
    public Sounds Sounds { get; } = new(null, null);
    static readonly HashSet<string> Unmentioned = ["step", "burn", "tremor"];
    public Settings Settings { get; } = new();
    public bool Fullscreen => false;
    public void ToggleFullscreen() => Tell("[Fullscreen can't be tried here]");
    public void Quit() { Tell("[The game closes]"); _over = true; }
    public void Show(IScreen screen) => _screen = screen;
    public void Save(Situation now) => Saves.Write(now);

    void Tell(string line) { if (_tell) Console.WriteLine(line); }

    public int Run(string[] fresh)
    {
        var log = Path.Combine(folder, "moves.txt");
        foreach (var f in new[] { "save.json", "save.previous.json" }) File.Delete(Path.Combine(folder, f));
        var old = File.Exists(log) ? File.ReadAllLines(log) : [];
        _screen = new TitleScreen(this, _book);
        foreach (var move in old) Make(move);
        _tell = true;
        Sounds.Heard = name => { if (!Unmentioned.Contains(name)) Tell($"  (sound: {name})"); };
        foreach (var move in fresh)
        {
            Tell($"> {move}");
            File.AppendAllText(log, move + "\n");
            try { Make(move); }
            catch (Exception e) when (e is FormatException or IndexOutOfRangeException) { Tell("Moves are: click X Y, look X Y, hover X Y, space, escape, wait SECONDS, tap X Y, taplook X Y, tapescape"); }
        }
        var name = $"{_move:000}.png";
        Picture(name);
        Tell($"[Screen saved as {name}. Time played {(int)_clock / 60}:{(int)_clock % 60:00}.{(_screen is RoomScreen { Talking: not null } ? " A list of things to say is open." : "")}{(_screen is RoomScreen { PageOpen: true } ? " A close-up is open; click to close it." : "")}]");
        return 0;
    }

    void Make(string move)
    {
        if (_over) { Tell("[The game was closed]"); return; }
        _move++;
        _scenes = 0;
        var w = move.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (w[0] is "click" or "look" or "hover" or "tap" or "taplook") (_x, _y) = (int.Parse(w[1]) / Zoom, int.Parse(w[2]) / Zoom);
        var c = new Controls(_x, _y, w[0] is "click" or "tap", w[0] is "look" or "taplook", w[0] == "space", w[0] is "escape" or "tapescape");
        switch (w[0])
        {
            case "click" or "look" or "escape": Step(c); Settle(3); break;
            case "tap" or "taplook" or "tapescape": Step(c); for (var i = 0; i < 6; i++) Step(Rest); break;     // doesn't wait for anything
            case "hover": Step(c); if (_screen is RoomScreen r) Tell(r.ActionLine == "" ? "(nothing there)" : r.ActionLine); break;
            case "space": Step(c); break;
            case "wait": Settle(Math.Clamp(double.Parse(w[1], System.Globalization.CultureInfo.InvariantCulture), 0, 120)); break;
            default: throw new FormatException();
        }
    }

    Controls Rest => new(_x, _y, false, false, false, false);

    void Step(Controls c)
    {
        _screen.Update(c);
        _clock += Frame;
        if (_screen is not RoomScreen game) { _lastSaid = null; return; }
        if (game.Speech is { } said && said != _lastSaid) Tell($"  {said.Who}: {said.Text}");
        _lastSaid = game.Speech;
        if (game.Murmur != _lastMurmur && game.Murmur != "") Tell($"  Small voice from the speaker: {game.Murmur}");
        _lastMurmur = game.Murmur;
        if (game.Moving != _lastLurch && game.Moving != "") Tell($"  [{game.Moving}]");
        _lastLurch = game.Moving;
    }

    /// <summary>Goes on until the game waits for the player, reading speech at a normal pace, and then lets some time pass.</summary>
    void Settle(double pause)
    {
        double quiet = 0, spoken = 0, full = 0;
        for (var i = 0; i < 60 * 300 && quiet < pause; i++)
        {
            if (_screen is RoomScreen game)
            {
                if (game.Speech is { } said)
                {
                    spoken += Frame;
                    var done = spoken > 1.2 + said.Text.Length * 0.045;
                    if (done) spoken = 0;
                    Step(Rest with { Click = done });
                    continue;
                }
                spoken = 0;
                if (game.FullPicture)
                {
                    full += Frame;
                    if (_tell && (int)(full / 2.5) >= _scenes) { var name = $"{_move:000}-scene{++_scenes}.png"; Picture(name); Tell($"  [A full-screen scene is playing: {name}]"); }
                }
                quiet = game.Busy ? 0 : quiet + Frame;
                if (game.PageOpen || game.Talking != null && !game.Busy) return;
            }
            else quiet += Frame;
            Step(Rest);
        }
    }

    void Picture(string name)
    {
        _screen.Draw(_canvas);
        using var file = File.Create(Path.Combine(folder, name));
        Png.Write(file, _canvas, Zoom);
    }
}

/// <summary>Just enough of the PNG format to save the canvas, enlarged.</summary>
static class Png
{
    public static void Write(Stream file, Canvas canvas, int zoom)
    {
        int w = Canvas.Width * zoom, h = Canvas.Height * zoom;
        var rows = new byte[h * (w * 3 + 1)];
        for (var y = 0; y < h; y++)
            for (var x = 0; x < w; x++)
            {
                var p = canvas.Pixels[y / zoom * Canvas.Width + x / zoom];
                var at = y * (w * 3 + 1) + 1 + x * 3;
                (rows[at], rows[at + 1], rows[at + 2]) = ((byte)p, (byte)(p >> 8), (byte)(p >> 16));
            }
        var packed = new MemoryStream();
        using (var z = new ZLibStream(packed, CompressionLevel.Fastest, true)) z.Write(rows);
        file.Write([137, 80, 78, 71, 13, 10, 26, 10]);
        Chunk(file, "IHDR", [.. Big(w), .. Big(h), 8, 2, 0, 0, 0]);
        Chunk(file, "IDAT", packed.ToArray());
        Chunk(file, "IEND", []);
    }

    static byte[] Big(int n) => [(byte)(n >> 24), (byte)(n >> 16), (byte)(n >> 8), (byte)n];

    static void Chunk(Stream file, string kind, byte[] data)
    {
        byte[] body = [.. System.Text.Encoding.ASCII.GetBytes(kind), .. data];
        var crc = 0xFFFFFFFF;
        foreach (var b in body)
        {
            crc ^= b;
            for (var i = 0; i < 8; i++) crc = (crc & 1) != 0 ? crc >> 1 ^ 0xEDB88320 : crc >> 1;
        }
        file.Write(Big(data.Length));
        file.Write(body);
        file.Write(Big((int)~crc));
    }
}
