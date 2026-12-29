using System.Globalization;
using Hulls.Story;

namespace Hulls;

/// <summary>Playing the game: one room, Teo, the inventory bar, conversations and whatever scene is running.</summary>
sealed class RoomScreen : IScreen
{
    const double Frame = 1 / 60.0;
    const int SlotWidth = 22;
    public const int SpeechWidth = 170;

    static readonly Dictionary<string, uint> Voices = new()
    {
        ["teo"] = Canvas.Colour("d8c896"), ["tiller"] = Canvas.Colour("5fa377"), ["grille"] = Canvas.Colour("5fa377"), ["note"] = Canvas.Colour("8b8d95"),
    };

    readonly IHost _host;
    readonly Rulebook _rules;
    readonly Dictionary<string, Picture> _pictures = [];
    readonly Dictionary<string, Picture> _icons = Icons.Load();
    readonly Teo _teo = new();
    readonly HashSet<Rule> _done = [], _heard = [];
    readonly Dictionary<Rule, double> _again = [];
    readonly Queue<Step> _steps = [];
    readonly Dictionary<string, float> _loops = [];

    Room _room = null!;
    HashSet<string> _shown = [];        // what the picture shows, which may lag behind the facts during a scene
    double _hush;                       // above zero: not a sound
    double _rest;                       // above zero: clicks don't count yet, so a double click can't start something else
    double _drift, _nearness;           // the floating creature: its time, and how close to Teo it has come
    double _roomTime, _wait, _burn, _burnLength, _tremor, _tremorLength, _murmurLeft;
    double _light = 1, _lightGoal = 1, _lightSpeed = 1;
    bool _playing, _moving, _reveal, _near, _unsaved;
    (string Who, List<string> Lines)? _speech;
    (string Who, string Text) _murmur;
    CarvingPage? _page;
    double _pageLeft, _pageTime;        // above zero: the page closes by itself; how long it has been open
    BookPages? _book;
    Outside? _view;                     // the station from outside, instead of the room
    string? _group;                     // the conversation that is open
    Choices? _choices;
    Rule? _next;                        // waiting for Teo to get there
    Spot? _nextSpot;
    string? _held;
    int _x = -1, _y = -1;

    public Situation Now { get; }
    public bool DrawsPointer => true;
    public bool Busy => _playing || _next != null || _teo.Walking || _rest > 0;
    public bool Waiting => _speech != null || _page != null;    // for a click
    public Room Room => _room;
    public Choices? Talking => _playing ? null : _choices;
    public string? Saying => _speech is { } s ? string.Join(' ', s.Lines) : null;

    // What can be seen on the screen, in words.
    public (string Who, string Text)? Speech => _speech is { } s
        ? (s.Who == "teo" ? "Teo" : s.Who == "note" ? "Message" : _room.Id == "chamber" ? "Voice from the tank" : "Voice from the speaker", string.Join(' ', s.Lines)) : null;
    public string Murmur => _murmurLeft > 0 && _page == null ? _murmur.Text : "";
    public string Moving => _burn > 0 ? "The whole room lurches and the lights drop. Teo is thrown off balance" : _tremor > 0 ? "The room trembles and the light dips" : "";
    public bool PageOpen => _page != null && _pageLeft <= 0;
    public bool FullPicture => _book != null || _view != null || _pageLeft > 0;

    public RoomScreen(IHost host, Book book, Situation now)
    {
        _host = host;
        _rules = new Rulebook(book);
        Now = now;
        _room = book.Rooms[now.Room];
        if (now.Facts.Contains("~arrived")) host.Sounds.Music(null);     // a new game keeps the title's music for a while
        _teo.Stepped = () => host.Sounds.Play("step", 0.8f + 0.2f * (float)Random.Shared.NextDouble());
        Enter(null);
    }

    Picture Load(string name)
    {
        if (!_pictures.TryGetValue(name, out var picture)) _pictures[name] = picture = Picture.Load(name + ".png");
        return picture;
    }

    /// <summary>Puts the picture and Teo in the room the facts say she is in.</summary>
    void Arrive(string? from)
    {
        _moving = false;
        _room = _rules.Book.Rooms[Now.Room];
        _shown = Now.View;
        _roomTime = 0;
        _done.Clear();
        _again.Clear();
        (_murmurLeft, _tremor, _near, _nearness) = (0, 0, false, 0);
        var start = _room.Starts.Where(s => s.From == from).Append(_room.Starts.First(s => s.From == "")).First();
        _teo.Place(start.X, start.Y, start.Facing);
        (_light, _lightGoal, _lightSpeed) = (0, 1, 2.5);
        _rest = 0.4;
    }

    void Enter(string? from)
    {
        Arrive(from);
        Save();
        if (_rules.Find(Now, "enter", _room.Id) is { } rule) Play(rule);
    }

    /// <summary>Never saves a finished game, so "Continue" leads back to the last choice.</summary>
    void Save()
    {
        _unsaved = false;
        if (!Over) _host.Save(Now);
    }

    bool Over => Now.Facts.Contains("ended_home") || Now.Facts.Contains("ended_find");

    IEnumerable<Spot> Spots => _room.Spots.Where(s => s.When.Holds(_shown));
    public Spot? SpotAt(int x, int y) => (uint)y < Canvas.RoomHeight ? Spots.FirstOrDefault(s => s.Contains(x, y)) : null;

    Item? ItemAt(int x, int y)
    {
        if (y < 158 || x < 4) return null;
        var carried = _rules.Carried(_shown, Now.Order).ToList();
        var i = (x - 4) / SlotWidth;
        return i < carried.Count ? carried[i] : null;
    }

    /// <summary>The middle of an item's slot in the bar, for tests.</summary>
    public (int X, int Y) SlotOf(string item) => (4 + SlotWidth * _rules.Carried(_shown, Now.Order).ToList().FindIndex(i => i.Id == item) + 9, 168);

    public void Update(Controls c)
    {
        (_x, _y, _reveal) = (c.X, c.Y, c.Reveal);
        _murmurLeft -= Frame;
        _tremor -= Frame;
        _hush -= Frame;
        _drift += Frame;
        _nearness = Math.Clamp(_nearness + (_near ? Frame : -Frame) / 1.8, 0, 1);
        Ambience();
        _light = _light < _lightGoal ? Math.Min(_lightGoal, _light + _lightSpeed * Frame) : Math.Max(_lightGoal, _light - _lightSpeed * Frame);
        if (_page != null)
        {
            _pageTime += Frame;
            if (_pageLeft > 0 ? (_pageLeft -= Frame) <= 0 || c.Skip || c.Click && _pageTime > 2.5 : c.Click || c.Look || c.Skip) (_page, _pageLeft) = (null, 0);
            return;
        }
        _teo.Update(Frame);
        _view?.Update(Frame);
        _teo.Talking = _speech?.Who == "teo";
        if (_playing)
        {
            if (c.Skip) SkipScene();
            else RunScene(c.Click || c.Look);
            return;
        }
        if ((_rest -= Frame) > 0) c = c with { Click = false, Look = false };
        if (_choices != null)
        {
            if (c.Look || c.Skip) { (_group, _choices) = (null, null); _teo.Pose("stand"); }
            else _choices.Update(c);
            return;
        }
        if (c.Skip) { _host.Show(new PauseScreen(_host, _rules.Book, this)); return; }
        _roomTime += Frame;
        if (Due() is { } rule) { Play(rule); return; }
        if (c.Look) LookAt(c.X, c.Y);
        else if (c.Click) ClickOn(c.X, c.Y);
        else if (_next != null && !_teo.Walking) ReachSpot();
    }

    /// <summary>Keeps the right loops going for what the picture shows.</summary>
    void Ambience()
    {
        _loops.Clear();
        if (_hush <= 0 && _view == null)
            foreach (var loop in _rules.Book.Loops.Concat(_room.Loops))
                if (loop.When.Holds(_shown)) _loops[loop.Sound] = loop.Level;
        _host.Sounds.Hold(_loops, _hush > 0 ? 0.2f : 0.9f);
    }

    /// <summary>Things that happen by themselves: "after" once, "every" again and again.</summary>
    Rule? Due()
    {
        var view = Now.View;
        foreach (var r in _rules.Book.Rules.Where(r => r.Verb is "after" or "every" && r.Target == _room.Id && r.When.Holds(view)))
        {
            if (r.Verb == "after" ? r.Delay > _roomTime || !_done.Add(r) : _roomTime < _again.GetValueOrDefault(r, 0) + r.Delay) continue;
            _again[r] = _roomTime;
            return r;
        }
        return null;
    }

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

    void ReachSpot()
    {
        var (rule, spot) = (_next!, _nextSpot!);
        _next = null;
        _teo.Face(spot.Facing);
        if (rule.When.Holds(Now.View)) Play(rule);
    }

    void Play(Rule rule)
    {
        var from = Now.Room;
        Rulebook.Apply(Now, rule);
        // Saved when the scene is over: whoever closes the window in the middle gets to see it again.
        if (rule.Go != null || rule.Set.Count + rule.Clear.Count > 0) _unsaved = true;
        if (rule.Go != null) (_moving, _from) = (true, from);
        if (rule.Steps.Count > 0 && rule.Verb is "after" or "every" or "enter" && rule.Steps.All(s => s.Do is "murmur" or "tremor" or "swap" or "sound"))
        {
            foreach (var step in rule.Steps) Begin(step);       // goes on in the background
            if (_unsaved) Save();
            return;
        }
        _teo.Stop();
        (_next, _choices) = (null, null);
        foreach (var step in rule.Steps) _steps.Enqueue(step);
        _playing = true;
        RunScene(false);
    }
    string? _from;

    void RunScene(bool click)
    {
        if (_speech != null && click) _speech = null;
        _wait -= Frame;
        if (_burn > 0) Burning();
        if (_book != null)
        {
            _book.Update(Frame);
            if (_book.Finished) _book = null;
        }
        while (_speech == null && _page == null && _book == null && _wait <= 0 && _burn <= 0 && !_teo.Walking)
        {
            if (!_steps.TryDequeue(out var step)) { EndScene(); return; }
            if (step.Do == "end") { _host.Show(new CreditsScreen(_host, _rules.Book)); return; }
            Begin(step);
        }
    }

    static double Number(string word) => double.Parse(word, CultureInfo.InvariantCulture);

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
            case "pose":
                _teo.Pose(step.Words[0]);
                if (step.Text == "climb") _host.Sounds.Play("ladder");
                if (step.Text == "carve") _host.Sounds.Play("engrave");
                break;
            case "face": _teo.Face(step.Words[0]); break;
            case "walk": _teo.WalkTo(Number(step.Words[0]), Number(step.Words[1])); break;
            case "stand": _teo.Place(Number(step.Words[0]), Number(step.Words[1]), step.Words[2]); break;
            case "now": _shown = Now.View; break;
            case "show": _shown.Add(step.Text); break;          // in the picture only, until the next "now"
            case "hide": _shown.Remove(step.Text); break;
            case "near": _near = true; _teo.FacingLeft = _teo.X > 200; break;     // the side it comes to
            case "away": _near = false; break;
            case "swap": SwapLamps(step.Text); _host.Sounds.Play("relay"); break;
            case "music": _host.Sounds.Music(step.Text == "none" ? null : step.Text); break;
            case "hush": _hush = step.Number; break;
            case "sound": _host.Sounds.Play(step.Words[0]); break;
            case "open":
                if (_teo.Carving) _teo.Pose("back");        // done: she lowers the pen
                _page = new CarvingPage(_rules.Book.Carvings[step.Words[0]]);
                (_pageLeft, _pageTime) = (step.Words.Length > 1 ? Number(step.Words[1]) : 0, 0);
                if (_rules.Book.Carvings[step.Words[0]].On is var on and not "metal") _host.Sounds.Play(on == "book" ? "page" : "paper");
                break;
            case "pages": _book = new BookPages(_host.Font, name => _host.Sounds.Play(name)); break;
            case "burn": _burn = _burnLength = step.Number; _teo.Pose(step.Words.Length > 1 ? step.Words[1] : "stagger"); _host.Sounds.Play("burn"); break;
            case "tremor": _tremor = _tremorLength = step.Number; _host.Sounds.Play("tremor", step.Number < 1.5 ? 0.5f : 1); break;
            case "arrive": Arrive(_from); break;
            case "talk": _group = step.Text; break;
            case "leave": _group = null; break;
            case "view":
                if (step.Text == "none") _view = null;
                else (_view ??= new Outside()).State = step.Text;
                if (step.Text == "outside_burn") _host.Sounds.Play("burn_home");
                if (step.Text.StartsWith("fold")) _host.Sounds.Play("fold");
                break;
            case "dark" or "light":
                (_lightGoal, _lightSpeed, _wait) = (step.Do == "light" ? 1 : 0, 1 / step.Number, step.Number);
                break;
            default: throw new InvalidDataException($"No step called {step.Do}.");
        }
    }

    /// <summary>
    /// The other captain's turn, or the one named: "amber" waits, "blue" carries.
    /// Which lamp is lit belongs to the picture, not to the rules.
    /// </summary>
    void SwapLamps(string lamp)
    {
        var carry = lamp == "" ? !Now.Facts.Contains("#carry") : lamp == "blue";
        foreach (var facts in new ISet<string>[] { Now.Facts, _shown })
            if (carry) facts.Add("#carry"); else facts.Remove("#carry");
        foreach (var r in _rules.Book.Rules.Where(r => r.Verb == "every" && r.Target == _room.Id)) _again[r] = _roomTime;    // a full turn from here
    }

    /// <summary>The station lurches: Teo is thrown back a few steps and has to catch herself.</summary>
    void Burning()
    {
        _burn -= Frame;
        var push = _burn / _burnLength;
        if (push > 0.55) _teo.X = Math.Clamp(_teo.X - 0.35 * (_teo.FacingLeft ? -1 : 1), _room.Floor.Left, _room.Floor.Right);
        if (_burn <= 0 && !_teo.Down) _teo.Pose("stand");
    }

    void SkipScene()
    {
        (_speech, _book, _wait, _burn) = (null, null, 0, 0);
        _teo.Stop();
        while (_steps.TryDequeue(out var step))
            switch (step.Do)
            {
                case "walk": _teo.Place(Number(step.Words[0]), Number(step.Words[1]), "right"); break;
                case "stand" or "arrive" or "talk" or "leave" or "swap" or "music": Begin(step); break;
                case "end": _steps.Clear(); _host.Show(new CreditsScreen(_host, _rules.Book)); return;
            }
        EndScene();
    }

    void EndScene()
    {
        _playing = false;
        (_view, _near) = (null, false);
        (_lightGoal, _rest) = (1, 0.2);
        if (_moving) { _group = null; Enter(_from); return; }
        if (_unsaved) Save();
        _shown = Now.View;
        if (!_shown.Contains(_held ?? "")) _held = null;
        _teo.Pose(_group == null ? "stand" : "back");
        if (_group == null) return;
        var topics = _rules.Topics(Now, _group);
        _choices = topics.Count == 0 ? null
            : new Choices(_host.Font, 10, 176, 300, [.. topics.Select(t => (t.Label, (Action)(() => { _heard.Add(t); Play(t); }), _heard.Contains(t) && t.Steps.All(s => s.Do is not "leave" and not "talk")))]);
    }

    public void Draw(Canvas canvas) => Draw(canvas, true);

    public void Draw(Canvas canvas, bool pointer)
    {
        canvas.Fill(0, 0, Canvas.Width, Canvas.Height, Canvas.Colour("08080d"));
        var (shake, light) = Lurch();
        void Pieces(string layer)
        {
            foreach (var piece in _room.Pieces.Where(p => p.Layer == layer && p.When.Holds(_shown))) canvas.Draw(Load("pieces/" + piece.Picture), piece.X + shake, piece.Y);
        }
        if (_book != null) _book.Draw(canvas);
        else if (_view != null) { _view.Draw(canvas); canvas.Dim(_light); }
        else
        {
            canvas.Draw(Load("rooms/" + _room.Picture), shake, 0);
            Pieces("");
            canvas.Fill(0, Canvas.RoomHeight, Canvas.Width, Canvas.Height - Canvas.RoomHeight, Canvas.Colour("08080d"));
            _teo.Draw(canvas, shake);
            Pieces("front");
            foreach (var piece in _room.Pieces.Where(p => p.Layer == "floats" && p.When.Holds(_shown))) DrawFloating(canvas, piece);
            canvas.Dim(light * _light);
            if (_reveal && !_playing && _choices == null) foreach (var s in Spots) canvas.Frame(s.Left, s.Top, s.Right - s.Left, s.Bottom - s.Top, Canvas.Colour("676973"));
            if (_murmurLeft > 0 && _page == null) Say(canvas, _murmur.Who, _host.Font.Wrap(_murmur.Text, SpeechWidth));
        }
        _page?.Draw(canvas);
        if (_speech is { } speech) Say(canvas, speech.Who, speech.Lines);
        if (_book != null || _view != null || Over) return;       // the endings have no bar and no pointer
        if (_choices != null && !_playing) _choices.Draw(canvas, true);
        else DrawBar(canvas);
        if (!_playing && _page == null && _choices == null) DrawActionLine(canvas);
        if (pointer) DrawPointer(canvas);
    }

    /// <summary>The creature drifts where it is, ribbons waving, or comes down to lean on Teo.</summary>
    void DrawFloating(Canvas canvas, Piece piece)
    {
        static double Ease(double t) => (t = Math.Clamp(t, 0, 1)) * t * (3 - 2 * t);
        var left = _teo.X > 200;            // which side of Teo there is room on
        // Across first and then down, so that it never passes in front of her face.
        double across = Ease(_nearness / 0.65), down = Ease((_nearness - 0.45) / 0.55), wander = 5 * (1 - across), way = Math.Cos(_drift * 0.45);
        double x = piece.X + ((left ? _teo.X - 64 : _teo.X + 12) - piece.X) * across + wander * Math.Sin(_drift * 0.45),
               y = piece.Y + (_teo.Y - 53 - piece.Y) * down + 1.6 * Math.Sin(_drift * 1.1);
        var leaning = _nearness > 0.45 || Math.Abs(way) > 0.8;      // it tips the wing on the side it is moving to
        var picture = Load("pieces/" + (leaning ? "lodger_lean" : piece.Picture));
        var flip = leaning && (_nearness > 0.45 ? left : way > 0);
        var level = _room.Id == "chamber" ? 0.7 + 0.3 * across : 1;     // Tiller is what matters in there
        for (var row = 0; row < picture.Height; row++)
        {
            var hang = Math.Max(0, row - 14) / (double)(picture.Height - 14);       // the ribbons, more towards their ends
            var wave = (int)Math.Round(2 * hang * Math.Sin(_drift * 2.1 - row * 0.28));
            for (var col = 0; col < picture.Width; col++)
                if (picture.Pixels[row * picture.Width + (flip ? picture.Width - 1 - col : col)] is var p && p >> 24 > 127 && (int)Math.Round(y) + row < Canvas.RoomHeight)
                    canvas.Dot((int)Math.Round(x) + col + wave, (int)Math.Round(y) + row, Canvas.Darker(p, level));
        }
    }

    (int Shake, double Light) Lurch()
    {
        if (_burn > 0)
        {
            double gone = 1 - _burn / _burnLength, strength = Math.Min(1, Math.Min(gone * 8, (1 - gone) * 2.5));
            var flicker = Math.Sin(gone * 90) * Math.Sin(gone * 37) > 0.2 ? 0.2 : 0;
            return ((int)Math.Round(3 * strength * Math.Sin(gone * _burnLength * 38)), 1 - strength * (0.42 + flicker));
        }
        if (_tremor > 0)
        {
            double gone = 1 - _tremor / _tremorLength, strength = Math.Min(1, Math.Min(gone * 6, (1 - gone) * 2.5));
            return ((int)Math.Round(1.4 * strength * Math.Sin(gone * _tremorLength * 30)), 1 - 0.22 * strength);
        }
        return (0, 1);
    }

    void Say(Canvas canvas, string who, List<string> lines)
    {
        var from = who == "teo" ? null : _room.Spots.FirstOrDefault(s => s.Id == (_room.Id == "chamber" ? "tank" : "grille"));
        var (middle, bottom) = who == "teo" ? ((int)_teo.X, _teo.HeadTop - 3)
            : from == null || who == "note" ? (Canvas.Width / 2, 84)
            : from.Id == "tank" ? ((from.Left + from.Right) / 2, 30 + lines.Count * Font.LineHeight)
            : ((from.Left + from.Right) / 2, Math.Max(from.Top - 2, 3 + lines.Count * Font.LineHeight));     // above the speaker, clear of what is on the walls
        var widest = lines.Max(_host.Font.Measure) / 2 + 12;
        if (who != "teo" && Math.Abs(Math.Clamp(middle, widest, Canvas.Width - widest) - _teo.X) < widest && _view == null) bottom = Math.Min(bottom, _teo.HeadTop - 3);     // never over her face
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
        var carried = _rules.Carried(_shown, Now.Order).ToList();
        for (var i = 0; i < carried.Count; i++)
        {
            var x = 4 + i * SlotWidth;
            if (ItemAt(_x, _y) == carried[i] && !_playing) canvas.Frame(x, 159, 18, 18, Canvas.Colour("676973"));
            if (carried[i].Id != _held) canvas.Draw(IconOf(carried[i]), x + 1, 160);
        }
    }

    Picture IconOf(Item item) => _icons[item.Icons.First(i => i.When.Holds(_shown)).Icon];

    public string ActionLine { get
    {
        if (_playing || _page != null || _choices != null) return "";
        var target = ItemAt(_x, _y)?.Name ?? SpotAt(_x, _y)?.Name;
        var held = _held == null ? null : _rules.Book.Items[_held].Name;
        return (held, target) switch
        {
            (null, null) => "",
            (null, { } t) => char.ToUpperInvariant(t[0]) + t[1..],
            ({ } h, null) => $"Use {h} on ...",
            ({ } h, { } t) when h == t => $"Use {h}",
            ({ } h, { } t) => $"Use {h} on {t}",
        };
    } }

    void DrawActionLine(Canvas canvas)
    {
        var line = ActionLine;
        _host.Font.Draw(canvas, line, (Canvas.Width - _host.Font.Measure(line)) / 2, 144, Canvas.Colour("b9bbbf"));
    }

    void DrawPointer(Canvas canvas)
    {
        if ((uint)_x >= Canvas.Width || (uint)_y >= Canvas.Height) return;
        if (_held != null && _choices == null) canvas.Draw(IconOf(_rules.Book.Items[_held]), _x + 3, _y + 3);
        var hot = _choices == null && (SpotAt(_x, _y) != null || ItemAt(_x, _y) != null);
        Pointer.Draw(canvas, _x, _y, _playing ? "676973" : hot && _page == null ? "dcae4a" : "b9bbbf");
    }
}
