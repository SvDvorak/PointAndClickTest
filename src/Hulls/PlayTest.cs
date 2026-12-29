using Hulls.Story;

namespace Hulls;

/// <summary>Plays the real game by clicking on it, far faster than real time.</summary>
sealed class PlayTest(IHost host, Func<IScreen?> shown, Action<bool, string> expect, Action<string, IScreen> shot)
{
    static readonly Controls Idle = new(-1, -1, false, false, false, false);
    readonly Book _book = Book.Load(Files.Asset("story"));
    RoomScreen _game = null!;
    public int Clicks { get; private set; }
    public double Seconds { get; private set; }
    public readonly List<string> Lines = [];
    public string? Film;                // take a picture every three seconds and of every line, under this name
    int _frames;

    void Step(Controls c)
    {
        var before = _game.Saying;
        _game.Update(c);
        Seconds += 1 / 60.0;
        if (c.Click || c.Look) Clicks++;
        if (_game.Saying is { } line && line != before)
        {
            Lines.Add(line);
            if (Film != null) shot($"film-{Film}-{_frames++:00}-said", _game);
        }
    }

    /// <summary>Clicks through speech and close-ups until the game waits for the player.</summary>
    void Settle(string? picture = null)
    {
        for (var i = 0; i < 60 * 240; i++)
        {
            if (shown() is not RoomScreen) return;      // the credits
            if (!_game.Busy && !_game.Waiting) return;
            var click = _game.Waiting && i % 30 == 29;
            if (Film != null && i % (Film is "friend" ? 25 : 180) == (Film is "friend" ? 5 : 60)) shot($"film-{Film}-{_frames++:00}", _game);
            if (click && picture != null) { shot(picture, _game); picture = null; }
            Step(click ? Idle with { Click = true } : Idle);
        }
        throw new InvalidOperationException($"Something in {_game.Now.Room} never ends.");
    }

    (int X, int Y) Find(string spot)
    {
        var s = _game.Room.Spots.First(s => s.Id == spot);
        for (var y = s.Top; y < s.Bottom; y++)
            for (var x = s.Left; x < s.Right; x++)
                if (_game.SpotAt(x, y) == s) return (x, y);
        throw new InvalidOperationException($"{spot} can't be clicked in {_game.Now.Room}.");
    }

    void At((int X, int Y) place, bool look = false) => Step(new Controls(place.X, place.Y, !look, look, false, false));
    void Use(string spot, string? picture = null) { At(Find(spot)); Settle(picture); }
    void Look(string spot, string? picture = null) { At(Find(spot), true); Settle(picture); }
    void With(string item, string target, string? picture = null)
    {
        At(_game.SlotOf(item));
        At(_book.Items.ContainsKey(target) ? _game.SlotOf(target) : Find(target));
        Settle(picture);
    }

    void Choose(string label, string? picture = null)
    {
        var list = _game.Talking ?? throw new InvalidOperationException($"No conversation to choose \"{label}\" in.");
        var i = list.Items.FindIndex(t => t.Label == label);
        if (i < 0) throw new InvalidOperationException($"\"{label}\" is not among: {string.Join(" / ", list.Items.Select(t => t.Label))}");
        At(list.Middle(i));
        Settle(picture);
    }

    void Room(string picture)
    {
        for (var i = 0; i < 40; i++) Step(Idle);        // lets the room fade in
        shot(picture, _game);
    }

    void Reach(string what, params string[] facts) => expect(facts.All(_game.Now.View.Contains), what);

    /// <summary>The walkthrough from the design document, for one order of the finale and one ending.</summary>
    public void Walkthrough(bool coreFirst, string ending, bool pictures)
    {
        string? P(string name) => pictures ? name : null;
        host.Show(_game = new RoomScreen(host, _book, Rulebook.NewGame()));
        Settle();
        if (pictures) Room("landing");
        Use("levers");
        Look("poster");
        Look("lever_carving");
        Use("battery_spot");
        Use("cup_spot");
        Use("ladder");
        if (pictures) Room("workshop");
        Use("pen_spot");
        Use("tape_spot");
        With("battery", "pen");
        for (var i = 0; i < 60 * 14; i++) Step(Idle);
        Settle();
        Reach("the pen works and the engines have fired", "pen_on", "first_burn");
        Use("floor_hatch");
        With("pen", "labels", P("labels"));
        Use("corridors_lever");
        Use("doors");
        Reach("the levers open the corridor to the Garden", "@garden", "corridors");
        if (pictures) Room("garden-before");
        Use("far_door");
        Use("far_door");
        Reach("the far door leads back to the Garden", "@garden");
        Look("garden_carving", P("pim"));
        With("cup", "soil_tray");
        With("cup", "empty_pan");
        Reach("filling the pan calms the creature", "calm");
        if (pictures) Room("garden-after");
        if (pictures) Film = "friend";
        Use("friend");
        Film = null;
        Use("far_door");
        Reach("the far door now leads to the Crew Hall", "@crew");
        if (pictures) Room("crew-before");
        Use("far_hatch");
        Look("book", P("book-lost"));
        Look("tell_til");
        Use("book");
        Choose("Sign it.");
        if (pictures) Film = "tape";
        With("tape", "crew_window");
        Film = null;
        Reach("signing, then taping, makes Teo an engineer", "engineer");
        if (pictures) Room("crew-after");
        Use("far_hatch");
        Reach("Teo meets Tiller", "@chamber", "met");
        Use("tank");
        if (pictures) shot("conversation", _game);
        if (pictures)
        {
            Choose("That's all.");
            for (var i = 0; i < 60 * 26; i++) Step(Idle);
            Settle();
            shot("amber", _game);
            Use("tank");
        }
        Choose("Why do the engines keep firing?", P("tiller-speaks"));
        Choose("What did you do, before me?");
        Choose("Can I just order you to stop?");
        Choose("What are the glass cylinders?");
        Choose("That's all.");
        With("pen", "core_labels", P("core-labels"));
        Use("named_loyalty");
        Choose("Give me LOYALTY.", P("loyalty"));
        Choose("Never mind.");
        Choose("ARITHMETIC.");
        Choose("Give me ARITHMETIC.");
        Reach("without ARITHMETIC the station is still and the bridge opens", "core", "bridge_open");
        if (pictures) Room("chamber-still");
        Use("bridge_door");
        Reach("Teo reaches the bridge", "@bridge");
        Look("order_wait", P("order"));
        Look("note", P("note"));
        With("pen", "strip");
        With("pen", "note");
        if (pictures) Room("bridge-before");
        if (pictures) Film = "note";
        With("pen", "cup", P("cup"));
        Film = null;
        Reach("copying the note onto the cup makes it readable", "note_read");
        With("cup", "strip");
        if (coreFirst)
        {
            Use("chamber_door");
            With("core", "empty_slot");
            expect(!_game.Now.Facts.Contains("core") && !_game.Now.Facts.Contains("done"), "the turns start again, and nothing is finished yet");
            Use("bridge_door");
            With("pen", "strip", P("message"));
        }
        else
        {
            With("pen", "strip");
            expect(!_game.Now.Facts.Contains("done"), "without ARITHMETIC the message is felt but not counted");
            Use("chamber_door");
            if (pictures) Film = "letter";
            With("core", "empty_slot");
            Film = null;
        }
        Reach("the letter arrives", "done", "message");
        expect(Lines[^1] == "I do not know what comes next.", "Tiller finishes both orders");
        if (!coreFirst)
        {
            if (pictures) Room("chamber-after");
            Use("tank");
            Choose("What will you do now?");
            Choose("That's all.");
            Use("crew_door");
            With("pen", "tell_til", P("told"));
            Look("book");
            Reach("Teo finishes the carving in the Crew Hall", "told");
            Use("far_hatch");
            Use("bridge_door");
        }
        With("pen", "message_spot");
        if (pictures) shot("offer", _game);
        if (!coreFirst) Film = ending.StartsWith("COME") ? "home" : "find";
        Choose(ending, P("ending"));
        expect(shown() is CreditsScreen, $"{ending} plays through to the credits");
    }

    /// <summary>
    /// Clicks anywhere, any time, including Escape, starting from every situation a player can get into.
    /// Nothing may crash.
    /// </summary>
    public void Monkey(int seed, int seconds)
    {
        var random = new Random(seed);
        var starts = new Check(_book).Situations();
        var visited = new Dictionary<string, int>();
        var endings = 0;
        foreach (var start in starts)
        {
            host.Show(new RoomScreen(host, _book, Situation.FromJson(start)!));
            for (var i = 0; i < seconds * 60 && shown() is RoomScreen game; i++)
            {
                var roll = random.Next(1000);
                var c = new Controls(random.Next(-5, Canvas.Width + 5), random.Next(-5, Canvas.Height + 5), roll < 60, roll is >= 60 and < 80, roll < 300, roll is 999 && random.Next(4) == 0);
                game.Update(c);
                visited[game.Now.Room] = visited.GetValueOrDefault(game.Now.Room) + 1;
            }
            if (shown() is CreditsScreen) endings++;
        }
        expect(visited.Count == _book.Rooms.Count, $"random clicking from {starts.Count} situations, {seconds} s each, broke nothing. Minutes per room: {string.Join(", ", visited.Select(v => $"{v.Key} {v.Value / 3600}"))}. Reached the credits {endings} times.");
    }

    /// <summary>Everything written must fit where it is shown and use letters that exist.</summary>
    public void Text()
    {
        var says = _book.Rules.SelectMany(r => r.Steps.Where(s => s.Do is "say" or "murmur")).ToList();
        expect(says.SelectMany(s => s.Text).Concat(_book.Rules.SelectMany(r => r.Label)).Concat(File.ReadAllText(Files.Asset("credits.txt")).Where(c => c >= ' ')).Distinct().All(host.Font.Has), "every spoken letter exists");
        expect(_book.Carvings.Values.SelectMany(c => c.Lines).SelectMany(l => l.Text).All(CarvingPage.CanCarve), "every carved letter exists");
        var tall = says.Where(s => host.Font.Wrap(s.Text[(s.Words[0].Length + 1)..], RoomScreen.SpeechWidth).Count > 5).Select(s => s.Text).ToList();
        expect(tall.Count == 0, "no speech is longer than five lines " + string.Join(" | ", tall));
        var high = _book.Carvings.Values.Where(c => new CarvingPage(c).Height > 150).Select(c => c.Id).ToList();
        expect(high.Count == 0, "every close-up fits " + string.Join(" ", high));
        var wide = _book.Rules.Where(r => host.Font.Measure(r.Label) > 300).Select(r => r.Label).ToList();
        expect(wide.Count == 0, "every choice fits on one line " + string.Join(" | ", wide));
        var pages = new BookPages(host.Font);
        expect(pages.Count == 212 && pages.Widest <= 140, $"the crew book has {pages.Count} people and its widest line is {pages.Widest} pixels");
        expect(File.ReadAllLines(Files.Asset("credits.txt")).All(l => host.Font.Measure(l) <= 310), "the credits fit");
        var missing = _book.Rooms.Values.Select(r => $"rooms/{r.Picture}.png")
            .Concat(_book.Rooms.Values.SelectMany(r => r.Pieces).Select(p => $"pieces/{p.Picture}.png"))
            .Distinct().Where(f => !File.Exists(Files.Asset(f))).ToList();
        expect(missing.Count == 0, "every picture exists " + string.Join(" ", missing));
        var steps = _book.Rules.SelectMany(r => r.Steps).ToList();
        var silent = steps.Where(s => s.Do is "sound" or "music" && s.Text != "none").Select(s => s.Text).Concat(_book.Loops.Concat(_book.Rooms.Values.SelectMany(r => r.Loops)).Select(l => l.Sound))
            .Distinct().Where(n => !File.Exists(Files.Asset($"sounds/{n}.wav"))).ToList();
        expect(silent.Count == 0, "every sound in the story exists " + string.Join(" ", silent));
        var teo = new Teo();
        foreach (var s in steps.Where(s => s.Do == "pose")) teo.Pose(s.Text);       // throws if there is no such pose
        expect(_book.Rules.SelectMany(r => r.Steps).Where(s => s.Do == "view" && s.Text != "none").All(s => Outside.States.Contains(s.Text)), "every outside view exists");
        var icons = Icons.Load();
        expect(_book.Items.Values.SelectMany(i => i.Icons).All(i => icons.ContainsKey(i.Icon)), "every item has its icon");
        Files.Log($"     {says.Count} spoken lines, {_book.Carvings.Count} close-ups, {_book.Rules.Count} rules");
    }
}
