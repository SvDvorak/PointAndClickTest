using Hulls.Story;

namespace Hulls;

/// <summary>Playing the game: one room, Teo, the inventory bar and whatever scene is running.</summary>
sealed class RoomScreen : IScreen
{
    const double Frame = 1 / 60.0;
    const int SlotWidth = 22, SpeechWidth = 170;

    static readonly Dictionary<string, uint> Voices = new()
    {
        ["teo"] = Canvas.Colour("d8c896"), ["tiller"] = Canvas.Colour("5fa377"), ["grille"] = Canvas.Colour("5fa377"), ["note"] = Canvas.Colour("8b8d95"),
    };

    readonly IHost _host;
    readonly Rulebook _rules;
    readonly Dictionary<string, Picture> _pieces = [];
    readonly Dictionary<string, Picture> _icons = Icons.Load();
    readonly Teo _teo = new();
    readonly HashSet<Rule> _done = [];
    readonly Queue<Step> _steps = [];

    Room _room = null!;
    Picture _picture = null!;
    SortedSet<string> _shown = [];      // what the picture shows, which may lag behind the facts during a scene
    double _roomTime, _wait, _burn, _burnLength, _murmurLeft;
    bool _playing, _reveal;
    (string Who, List<string> Lines)? _speech;
    (string Who, string Text) _murmur;
    CarvingPage? _page;
    Rule? _next;                        // waiting for Teo to get there
    Spot? _nextSpot;
    string? _held;
    int _x = -1, _y = -1;

    public Situation Now { get; } = new();
    public bool DrawsPointer => true;
    public bool Busy => _playing || _next != null || _teo.Walking;
    public bool Waiting => _speech != null || _page != null;    // for a click
    public Room Room => _room;
    public string? Saying => _speech is { } s ? string.Join(' ', s.Lines) : null;

    public RoomScreen(IHost host, Book book, string room)
    {
        _host = host;
        _rules = new Rulebook(book);
        Now.Room = room;
        Now.Facts.UnionWith(["cube", "notice"]);
        Enter(null);
    }

    void Enter(string? from)
    {
        _room = _rules.Book.Rooms[Now.Room];
        _picture = Picture.Load($"rooms/{_room.Picture}.png");
        foreach (var piece in _room.Pieces) _pieces.TryAdd(piece.Picture, Picture.Load($"pieces/{piece.Picture}.png"));
        _shown = new SortedSet<string>(Now.Facts, StringComparer.Ordinal);
        _roomTime = 0;
        _done.Clear();
        _teo.Place(_room.Start.X, _room.Start.Y, _room.Start.Facing);
        if (_rules.Find(Now, "enter", _room.Id) is { } rule) Play(rule);
    }

    IEnumerable<Spot> Spots => _room.Spots.Where(s => s.When.Holds(_shown));
    Spot? SpotAt(int x, int y) => y < Canvas.RoomHeight ? Spots.FirstOrDefault(s => s.Contains(x, y)) : null;

    Item? ItemAt(int x, int y)
    {
        if (y < 158 || x < 4) return null;
        var carried = _rules.Carried(_shown).ToList();
        var i = (x - 4) / SlotWidth;
        return i < carried.Count ? carried[i] : null;
    }

    public void Update(Controls c)
    {
        (_x, _y, _reveal) = (c.X, c.Y, c.Reveal);
        _murmurLeft -= Frame;
        if (_page != null)
        {
            if (c.Click || c.Look || c.Skip) _page = null;
            return;
        }
        _teo.Update(Frame);
        if (_playing)
        {
            if (c.Skip) SkipScene();
            else RunScene(c.Click || c.Look);
            return;
        }
        _roomTime += Frame;
        if (Overdue() is { } rule) { _done.Add(rule); Play(rule); return; }
        if (c.Look) LookAt(c.X, c.Y);
        else if (c.Click) ClickOn(c.X, c.Y);
        else if (_next != null && !_teo.Walking) Arrive();
    }

    Rule? Overdue() => _rules.Book.Rules.FirstOrDefault(r =>
        r.Verb == "after" && r.Target == _room.Id && r.Delay <= _roomTime && !_done.Contains(r) && r.When.Holds(Now.Facts));

    void LookAt(int x, int y)
    {
        if (_held != null) { _held = null; return; }
        var target = ItemAt(x, y)?.Id ?? SpotAt(x, y)?.Id;
        if (target != null && _rules.Find(Now, "look", target) is { } rule) { _teo.Stop(); _next = null; Play(rule); }
    }

    void ClickOn(int x, int y)
    {
        _next = null;
        if (ItemAt(x, y) is { } item)
        {
            if (_held == null) { _held = item.Id; return; }
            var used = _held;
            _held = null;
            Start(used == item.Id ? _rules.Find(Now, "use", used) : _rules.Find(Now, "with", item.Id, used), null);
            return;
        }
        if (SpotAt(x, y) is { } spot)
        {
            var with = _held;
            _held = null;
            Start(with != null ? _rules.Find(Now, "with", spot.Id, with) : _rules.Find(Now, "use", spot.Id), spot);
            return;
        }
        if (y >= Canvas.RoomHeight) { _held = null; return; }
        var (left, top, right, bottom) = _room.Floor;
        _teo.WalkTo(Math.Clamp(x, left, right), Math.Clamp(y, top, bottom));
    }

    /// <summary>Replies that need no touching happen at once. For anything else Teo walks there first.</summary>
    void Start(Rule? rule, Spot? spot)
    {
        if (rule == null) return;
        if (spot == null || rule.Verb == "look" || rule.Target == "*") { _teo.Stop(); Play(rule); return; }
        (_next, _nextSpot) = (rule, spot);
        _teo.WalkTo(spot.StandX, spot.StandY);
    }

    void Arrive()
    {
        var (rule, spot) = (_next!, _nextSpot!);
        _next = null;
        _teo.Face(spot.Facing);
        if (rule.When.Holds(Now.Facts)) Play(rule);
    }

    void Play(Rule rule)
    {
        Rulebook.Apply(Now, rule);
        if (rule.Steps.Count > 0 && rule.Steps.All(s => s.Do == "murmur"))
        {
            foreach (var step in rule.Steps) Begin(step);
            return;
        }
        _teo.Stop();
        _next = null;
        foreach (var step in rule.Steps) _steps.Enqueue(step);
        _playing = true;
        RunScene(false);
    }

    void RunScene(bool click)
    {
        if (_speech != null && click) _speech = null;
        _wait -= Frame;
        if (_burn > 0) Burning();
        while (_speech == null && _page == null && _wait <= 0 && _burn <= 0 && !_teo.Walking)
        {
            if (!_steps.TryDequeue(out var step)) { EndScene(); return; }
            Begin(step);
        }
    }

    void Begin(Step step)
    {
        switch (step.Do)
        {
            case "say":
                var who = step.Words[0];
                _speech = (who, _host.Font.Wrap(step.Text[(who.Length + 1)..], SpeechWidth));
                break;
            case "murmur":
                _murmur = (step.Words[0], step.Text[(step.Words[0].Length + 1)..]);
                _murmurLeft = 2.6;
                break;
            case "wait": _wait = step.Number; break;
            case "pose": _teo.Pose(step.Words[0]); break;
            case "face": _teo.Face(step.Words[0]); break;
            case "walk": _teo.WalkTo(double.Parse(step.Words[0]), double.Parse(step.Words[1])); break;
            case "now": _shown = new SortedSet<string>(Now.Facts, StringComparer.Ordinal); break;
            case "sound": _host.Sounds.Play(step.Words[0]); break;
            case "open": _page = new CarvingPage(_rules.Book.Carvings[step.Words[0]]); break;
            case "burn": _burn = _burnLength = step.Number; _teo.Pose("stagger"); break;
            default: throw new InvalidDataException($"No step called {step.Do}.");
        }
    }

    /// <summary>The station lurches: Teo is thrown back a few steps and has to catch herself.</summary>
    void Burning()
    {
        _burn -= Frame;
        var push = _burn / _burnLength;
        if (push > 0.55) _teo.X = Math.Clamp(_teo.X - 0.35 * (_teo.FacingLeft ? -1 : 1), _room.Floor.Left, _room.Floor.Right);
        if (_burn <= 0) _teo.Pose("stand");
    }

    void SkipScene()
    {
        foreach (var step in _steps)
            if (step.Do == "walk") _teo.Place(double.Parse(step.Words[0]), double.Parse(step.Words[1]), "right");
        _steps.Clear();
        (_speech, _wait, _burn) = (null, 0, 0);
        _teo.Stop();
        EndScene();
    }

    void EndScene()
    {
        _playing = false;
        _shown = new SortedSet<string>(Now.Facts, StringComparer.Ordinal);
        if (!_shown.Contains(_held ?? "")) _held = null;
        _teo.Pose("stand");
    }

    public void Draw(Canvas canvas)
    {
        canvas.Fill(0, 0, Canvas.Width, Canvas.Height, Canvas.Colour("08080d"));
        var (shake, light) = Lurch();
        canvas.Draw(_picture, shake, 0);
        foreach (var piece in _room.Pieces.Where(p => p.When.Holds(_shown))) canvas.Draw(_pieces[piece.Picture], piece.X + shake, piece.Y);
        _teo.Draw(canvas, shake);
        canvas.Dim(light);
        if (_reveal && !_playing) foreach (var s in Spots) canvas.Frame(s.Left, s.Top, s.Right - s.Left, s.Bottom - s.Top, Canvas.Colour("676973"));
        if (_murmurLeft > 0) Say(canvas, _murmur.Who, [_murmur.Text]);
        _page?.Draw(canvas);
        if (_speech is { } speech) Say(canvas, speech.Who, speech.Lines);
        DrawBar(canvas);
        if (!_playing && _page == null) DrawActionLine(canvas);
        DrawPointer(canvas);
    }

    (int Shake, double Light) Lurch()
    {
        if (_burn <= 0) return (0, 1);
        double gone = 1 - _burn / _burnLength, strength = Math.Min(1, Math.Min(gone * 8, (1 - gone) * 2.5));
        var flicker = Math.Sin(gone * 90) * Math.Sin(gone * 37) > 0.2 ? 0.2 : 0;
        return ((int)Math.Round(3 * strength * Math.Sin(gone * _burnLength * 38)), 1 - strength * (0.42 + flicker));
    }

    void Say(Canvas canvas, string who, List<string> lines)
    {
        var grille = _room.Spots.FirstOrDefault(s => s.Id == "grille");
        var (middle, bottom) = who switch
        {
            "teo" => ((int)_teo.X, _teo.HeadTop - 3),
            "note" or _ when grille == null || who == "note" => (Canvas.Width / 2, 84),
            _ => ((grille.Left + grille.Right) / 2, grille.Bottom + 4 + lines.Count * Font.LineHeight),
        };
        var top = Math.Max(3, bottom - lines.Count * Font.LineHeight);
        for (var i = 0; i < lines.Count; i++)
        {
            var width = _host.Font.Measure(lines[i]);
            _host.Font.Draw(canvas, lines[i], Math.Clamp(middle - width / 2, 4, Canvas.Width - 4 - width), top + i * Font.LineHeight, Voices[who]);
        }
    }

    void DrawBar(Canvas canvas)
    {
        canvas.Fill(0, Canvas.RoomHeight, Canvas.Width, Canvas.Height - Canvas.RoomHeight, Canvas.Colour("08080d"));
        canvas.Fill(0, Canvas.RoomHeight, Canvas.Width, 1, Canvas.Colour("3e3733"));
        var carried = _rules.Carried(_shown).ToList();
        for (var i = 0; i < carried.Count; i++)
        {
            var x = 4 + i * SlotWidth;
            if (ItemAt(_x, _y) == carried[i] && !_playing) canvas.Frame(x, 159, 18, 18, Canvas.Colour("676973"));
            if (carried[i].Id != _held) canvas.Draw(IconOf(carried[i]), x + 1, 160);
        }
    }

    Picture IconOf(Item item) => _icons[item.Icons.First(i => i.When.Holds(_shown)).Icon];

    void DrawActionLine(Canvas canvas)
    {
        var target = ItemAt(_x, _y)?.Name ?? SpotAt(_x, _y)?.Name;
        var held = _held == null ? null : _rules.Book.Items[_held].Name;
        var line = (held, target) switch
        {
            (null, null) => "",
            (null, { } t) => char.ToUpperInvariant(t[0]) + t[1..],
            ({ } h, null) => $"Use {h} on ...",
            ({ } h, { } t) => $"Use {h} on {t}",
        };
        _host.Font.Draw(canvas, line, (Canvas.Width - _host.Font.Measure(line)) / 2, 144, Canvas.Colour("b9bbbf"));
    }

    void DrawPointer(Canvas canvas)
    {
        if ((uint)_x >= Canvas.Width || (uint)_y >= Canvas.Height) return;
        if (_held != null) canvas.Draw(IconOf(_rules.Book.Items[_held]), _x + 3, _y + 3);
        var hot = !_playing && _page == null && (SpotAt(_x, _y) != null || ItemAt(_x, _y) != null);
        uint ink = Canvas.Colour("08080d"), fill = Canvas.Colour(_playing ? "676973" : hot ? "dcae4a" : "b9bbbf");
        for (var row = 0; row < 9; row++)       // a small arrow
        {
            var width = row < 7 ? row + 1 : 9 - row + 1;
            canvas.Fill(_x, _y + row, width + 1, 1, ink);
            if (row > 0 && width > 1) canvas.Fill(_x + 1, _y + row, width - 1, 1, fill);
        }
    }
}
