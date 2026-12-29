using System.Globalization;

namespace Hulls.Story;

/// <summary>
/// Facts that must be true, or with "!" in front, must not be. "@garden" means Teo is in the garden.
/// Facts starting with "~" only remember what has been said and never decide a puzzle.
/// Facts starting with "#" belong to the picture, such as which lamp is lit.
/// "core|done" is met if either of them is.
/// </summary>
public sealed record Condition(IReadOnlyList<string> Needs)
{
    readonly string[][] _needs = [.. Needs.Select(n => n.Split('|'))];
    public static readonly Condition Always = new([]);
    public bool Holds(IReadOnlySet<string> facts)
    {
        foreach (var any in _needs)
            if (!any.Any(n => n[0] == '!' ? !facts.Contains(n[1..]) : facts.Contains(n))) return false;
        return true;
    }
    static bool IsMinor(string need) => need.Split('|').Any(n => n.TrimStart('!')[0] == '~');
    public bool Minor => Needs.Any(IsMinor);
    public Condition WithoutMinor => Minor ? new([.. Needs.Where(n => !IsMinor(n))]) : this;
    /// <summary>Every fact mentioned, without its "!".</summary>
    public IEnumerable<string> Facts => _needs.SelectMany(n => n).Select(n => n.TrimStart('!'));
}

/// <summary>One step of a scene: what to do, and the rest of the line.</summary>
public sealed record Step(string Do, string Text)
{
    public string[] Words => Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    public double Number => double.Parse(Words[0], CultureInfo.InvariantCulture);
}

/// <summary>Something to click. The area is left, top, right, bottom.</summary>
public sealed class Spot
{
    public required string Id, Name;
    public required Condition When;
    public int Left, Top, Right, Bottom, StandX, StandY;
    public string Facing = "back";
    public bool Contains(int x, int y) => x >= Left && x < Right && y >= Top && y < Bottom;
}

/// <summary>A picture laid over the room while its condition holds. Layer "front" is drawn over Teo. One that "floats" drifts gently and can come to her.</summary>
public sealed record Piece(string Picture, int X, int Y, string Layer, Condition When);

/// <summary>A sound that goes on for as long as its condition holds. Level 1 is as loud as the file.</summary>
public sealed record Loop(string Sound, float Level, Condition When);

public sealed class Room
{
    public required string Id, Name;
    public string Picture = "";
    public (int Left, int Top, int Right, int Bottom) Floor;
    public readonly List<(int X, int Y, string Facing, string From)> Starts = [];
    public readonly List<Spot> Spots = [];
    public readonly List<Piece> Pieces = [];
    public readonly List<Loop> Loops = [];
}

public sealed class Item
{
    public required string Id, Name;
    public readonly List<(string Icon, Condition When)> Icons = [];
}

/// <summary>
/// What happens when the player does something. Verb is "use", "look", "with", "enter", "after", "every" or "topic".
/// The facts change first; the steps only show it.
/// </summary>
public sealed class Rule
{
    public required string Verb, Target, File;
    public required int Line;
    public required Condition When;
    public string Item = "", Label = "";
    public double Delay;
    public readonly List<string> Set = [], Clear = [];
    public string? Go;
    public readonly List<Step> Steps = [];
}

/// <summary>A close-up of writing: what it is on, whose hand each line is in, and what it says.</summary>
public sealed record Carving(string Id, string On, List<(string Hand, string Text)> Lines);

/// <summary>Everything read from the story files.</summary>
public sealed class Book
{
    static readonly HashSet<string> StepWords = ["wait", "pose", "face", "walk", "now", "sound", "open", "burn", "tremor", "swap", "murmur", "arrive", "talk", "leave", "end", "view", "dark", "light", "stand", "pages", "do", "music", "hush", "show", "hide", "near", "away"];
    static readonly HashSet<string> Speakers = ["teo", "tiller", "grille", "note"];

    public readonly Dictionary<string, Room> Rooms = [];
    public readonly Dictionary<string, Item> Items = [];
    public readonly Dictionary<string, Carving> Carvings = [];
    public readonly List<Rule> Rules = [];
    public readonly List<Loop> Loops = [];     // heard in every room
    readonly Dictionary<string, Rule> _scenes = [];     // steps shared by several rules through "do NAME"

    public static Book Load(string folder)
    {
        var book = new Book();
        foreach (var file in Directory.GetFiles(folder, "*.txt").Order(StringComparer.Ordinal)) book.Read(file);
        foreach (var rule in book.Rules)
            for (var i = 0; i < rule.Steps.Count; i++)
                if (rule.Steps[i] is { Do: "do" } step)
                {
                    if (!book._scenes.TryGetValue(step.Text, out var scene)) throw new FormatException($"{rule.File} line {rule.Line}: there is no scene called {step.Text}");
                    rule.Steps.RemoveAt(i);
                    rule.Steps.InsertRange(i--, scene.Steps);
                }
        return book;
    }

    void Read(string file)
    {
        Room? room = null;
        object? block = null;
        var number = 0;
        foreach (var raw in File.ReadLines(file))
        {
            number++;
            var line = raw.Trim();
            if (line.Length == 0 || line[0] == '#') continue;
            try
            {
                if (char.IsWhiteSpace(raw[0])) Inside(block ?? throw new FormatException("nothing to belong to"), line);
                else block = Start(line, ref room, Path.GetFileName(file), number);
            }
            catch (Exception e) when (e is FormatException or ArgumentException or IndexOutOfRangeException or InvalidOperationException)
            {
                throw new FormatException($"{Path.GetFileName(file)} line {number}: {e.Message}\n  {line}");
            }
        }
    }

    object Start(string line, ref Room? room, string file, int number)
    {
        var (head, when) = SplitCondition(line);
        var w = head.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var name = head.Contains('"') ? head.Split('"')[1] : "";
        switch (w[0])
        {
            case "room":
                room = new Room { Id = w[1], Name = name };
                Rooms.Add(w[1], room);
                return room;
            case "spot":
                var spot = new Spot { Id = w[1], Name = name, When = when };
                (room ?? throw new FormatException("a spot needs a room")).Spots.Add(spot);
                return spot;
            case "piece":
                var piece = new Piece(w[1], int.Parse(w[2]), int.Parse(w[3]), w.Length > 4 ? w[4] : "", when);
                if (piece.Layer is not ("" or "front" or "floats")) throw new FormatException("a piece can be front or floats");
                (room ?? throw new FormatException("a piece needs a room")).Pieces.Add(piece);
                return piece;
            case "item":
                var item = new Item { Id = w[1], Name = name };
                Items.Add(w[1], item);
                return item;
            case "carving":
                var carving = new Carving(w[1], w.Length > 2 ? w[2] : "metal", []);
                Carvings.Add(w[1], carving);
                return carving;
            case "use" or "look" or "enter":
                return Add(new Rule { Verb = w[0], Target = w[1], When = when, File = file, Line = number });
            case "loop":
                var loop = new Loop(w[1], float.Parse(w[2], CultureInfo.InvariantCulture), when);
                (room == null ? Loops : room.Loops).Add(loop);
                return loop;
            case "scene":
                var scene = new Rule { Verb = "scene", Target = w[1], When = when, File = file, Line = number };
                _scenes.Add(w[1], scene);
                return scene;
            case "topic":
                return Add(new Rule { Verb = "topic", Target = w[1], Item = w[2], Label = name, When = when, File = file, Line = number });
            case "after" or "every":
                return Add(new Rule { Verb = w[0], Target = w[1], Delay = double.Parse(w[2], CultureInfo.InvariantCulture), When = when, File = file, Line = number });
            case "with" when w[2] == "on":
                return Add(new Rule { Verb = "with", Item = w[1], Target = w[3], When = when, File = file, Line = number });
            default:
                throw new FormatException("unknown line");
        }
    }

    Rule Add(Rule rule)
    {
        Rules.Add(rule);
        return rule;
    }

    static void Inside(object block, string line)
    {
        var (head, when) = SplitCondition(line);
        var w = head.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int N(int i) => int.Parse(w[i]);
        switch (block)
        {
            case Room r when w[0] == "picture": r.Picture = w[1]; break;
            case Room r when w[0] == "floor": r.Floor = (N(1), N(2), N(3), N(4)); break;
            case Room r when w[0] == "start": r.Starts.Add((N(1), N(2), w[3], w.Length > 5 ? w[5] : "")); break;
            case Spot s when w[0] == "area": (s.Left, s.Top, s.Right, s.Bottom) = (N(1), N(2), N(3), N(4)); break;
            case Spot s when w[0] == "stand": (s.StandX, s.StandY, s.Facing) = (N(1), N(2), w[3]); break;
            case Item i when w[0] == "icon": i.Icons.Add((w[1], when)); break;
            case Carving c when line.Contains(": "):
                var cut = line.IndexOf(": ", StringComparison.Ordinal);
                c.Lines.Add((line[..cut], line[(cut + 2)..]));
                break;
            case Rule r when w[0] == "set": r.Set.AddRange(w[1..]); break;
            case Rule r when w[0] == "clear": r.Clear.AddRange(w[1..]); break;
            case Rule r when w[0] == "go": r.Go = w[1]; break;
            case Rule r:
                var colon = line.IndexOf(": ", StringComparison.Ordinal);
                if (colon > 0 && Speakers.Contains(line[..colon])) r.Steps.Add(new Step("say", line[..colon] + " " + line[(colon + 2)..]));
                else if (StepWords.Contains(w[0])) r.Steps.Add(new Step(w[0], line[w[0].Length..].Trim()));
                else throw new FormatException("unknown step");
                break;
            default: throw new FormatException("does not belong here");
        }
    }

    static (string, Condition) SplitCondition(string line)
    {
        // Only headings, icons and pieces have conditions; a spoken line may contain the word "if".
        // In a heading, anything in quotes is a name.
        var at = line.IndexOf(" if ", line.StartsWith("topic ") ? line.LastIndexOf('"') : 0, StringComparison.Ordinal);
        if (at < 0 || !line.StartsWith("topic ") && line.IndexOf(": ", StringComparison.Ordinal) is > 0 and var c && c < at) return (line, Condition.Always);
        return (line[..at], new Condition(line[(at + 4)..].Split(' ', StringSplitOptions.RemoveEmptyEntries)));
    }
}
