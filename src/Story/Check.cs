namespace Hulls.Story;

/// <summary>
/// Plays every possible order of actions on the real story files and reports what is wrong:
/// dead ends, endings that can't be reached, steps that can be skipped, missing replies and broken references.
/// </summary>
public sealed class Check(Book book)
{
    static readonly string[] Endings = ["ended_home", "ended_find"];
    // Meeting Tiller isn't listed: that scene plays by itself as Teo walks in.
    static readonly string[] Steps = ["pen_on", "levers_carved", "corridors", "calm", "signed", "engineer", "cores_carved", "bridge_open", "note_read", "message", "done"];
    public readonly List<string> Problems = [], Report = [];

    static string Key(Situation s) => s.Room + "|" + string.Join(' ', s.Facts.Where(f => f[0] != '~'));
    static bool Over(Situation s) => Endings.Any(s.Facts.Contains);

    /// <summary>
    /// Every rule that could answer this action. Remarks that depend on what has been said before ("~") may or
    /// may not apply, so all of them are tried up to the first rule that always would.
    /// </summary>
    IEnumerable<Rule> Answers(HashSet<string> view, string verb, string target, string item = "")
    {
        foreach (var rule in book.Rules.Where(r => r.Verb == verb && r.Target == target && r.Item == item && r.When.WithoutMinor.Holds(view)))
        {
            yield return rule;
            if (!rule.When.Minor) yield break;
        }
    }

    public IEnumerable<Rule> Actions(Situation now)
    {
        var view = now.View;
        var room = book.Rooms[now.Room];
        var carried = book.Items.Keys.Where(now.Facts.Contains).ToList();
        var targets = room.Spots.Where(s => s.When.WithoutMinor.Holds(view)).Select(s => s.Id).Concat(carried).Distinct().ToList();
        var found = new List<Rule>();
        foreach (var target in targets)
        {
            var use = Answers(view, "use", target).ToList();
            var look = Answers(view, "look", target).ToList();
            if (use.Count + look.Count == 0) Problem($"no reply to using {target} in {now.Room}");
            if (look.Count == 0) Problem($"no reply to looking at {target} in {now.Room}");
            found.AddRange(use);
            found.AddRange(look);
            foreach (var item in carried.Where(i => i != target))
            {
                var with = Answers(view, "with", target, item).ToList();
                found.AddRange(with);
                if (with.Count == 0 && !book.Rules.Any(r => r.Verb == "with" && r.Target == "*" && (r.Item == item || r.Item == "*") && r.When.WithoutMinor.Holds(view)))
                    Problem($"no reply to using {item} on {target} in {now.Room}");
            }
        }
        found.AddRange(book.Rules.Where(r => r.Verb is "enter" or "after" or "every" && r.Target == now.Room && r.When.WithoutMinor.Holds(view)));
        // Conversations: every topic in a group that something above opens, and in groups those topics open.
        var groups = new HashSet<string>();
        for (var i = 0; i < found.Count; i++)
            foreach (var step in found[i].Steps.Where(s => s.Do == "talk"))
                if (groups.Add(step.Text)) found.AddRange(book.Rules.Where(r => r.Verb == "topic" && r.Target == step.Text && r.When.WithoutMinor.Holds(view)));
        return found.Distinct();
    }

    void Problem(string text) { if (!Problems.Contains(text)) Problems.Add(text); }

    /// <summary>One of every situation a player can get into, as saves.</summary>
    public List<string> Situations() => [.. Explore().Seen.Values.Where(s => !Over(s.State)).Select(s => s.State.ToJson())];

    (Dictionary<string, List<string>> Back, Dictionary<string, (Situation State, int Far)> Seen) Explore(string? without = null)
    {
        var first = Rulebook.NewGame();
        var seen = new Dictionary<string, (Situation, int)> { [Key(first)] = (first, 0) };
        var back = new Dictionary<string, List<string>>();
        var queue = new Queue<Situation>([first]);
        while (queue.TryDequeue(out var now))
        {
            if (Over(now)) continue;
            var from = Key(now);
            foreach (var rule in Actions(now))
            {
                if (without != null && rule.Set.Contains(without)) continue;
                var next = new Situation { Room = now.Room };
                next.Facts.UnionWith(now.Facts.Where(f => f[0] != '~'));
                Rulebook.Apply(next, rule);
                next.Facts.RemoveWhere(f => f[0] == '~');
                var to = Key(next);
                if (to == from) continue;
                if (!back.TryGetValue(to, out var list)) back[to] = list = [];
                list.Add(from);
                if (seen.TryAdd(to, (next, seen[from].Item2 + 1))) queue.Enqueue(next);
            }
        }
        return (back, seen);
    }

    public bool Run()
    {
        References();
        if (Problems.Count > 0) return false;
        var (back, seen) = Explore();
        var playing = seen.Where(s => !Over(s.Value.State)).Select(s => s.Key).ToHashSet();
        Report.Add($"situations checked: {playing.Count}");
        foreach (var ending in Endings)
        {
            var good = seen.Where(s => s.Value.State.Facts.Contains(ending)).Select(s => s.Key).ToHashSet();
            var fewest = good.Count == 0 ? 0 : good.Min(k => seen[k].Far);
            var queue = new Queue<string>(good);
            while (queue.TryDequeue(out var key))
                foreach (var prev in back.GetValueOrDefault(key, []))
                    if (good.Add(prev)) queue.Enqueue(prev);
            var stuck = playing.Where(k => !good.Contains(k)).OrderBy(k => k.Length).ToList();
            Report.Add($"{ending}: {stuck.Count} dead ends, fewest changes {fewest}");
            if (fewest == 0) Problem($"{ending} can never be reached");
            foreach (var s in stuck.Take(3)) Problem($"stuck before {ending}: {s}");
        }
        foreach (var room in book.Rooms.Keys.Where(r => seen.Values.All(s => s.State.Room != r))) Problem($"room {room} can't be reached");
        foreach (var step in Steps)
            if (Explore(step).Seen.Values.Any(s => Over(s.State))) Problem($"the ending can be reached without {step}");
        Report.Add($"steps that can't be skipped: {string.Join(", ", Steps)}");
        foreach (var (state, _) in seen.Values)
            if (Situation.FromJson(state.ToJson()) is not { } copy || Key(copy) != Key(state)) Problem($"does not survive saving: {Key(state)}");
        Report.Add("every situation survives saving and loading");
        return Problems.Count == 0;
    }

    void References()
    {
        var set = book.Rules.SelectMany(r => r.Set).Concat(["cube", "notice"]).ToHashSet();
        var needs = book.Rules.Select(r => (Where: $"{r.File} line {r.Line}", r.When.Facts))
            .Concat(book.Rooms.Values.SelectMany(r => r.Spots.Select(s => ($"spot {s.Id}", s.When.Facts)).Concat(r.Pieces.Select(p => ($"piece {p.Picture}", p.When.Facts)))))
            .Concat(book.Rooms.Values.SelectMany(r => r.Loops).Concat(book.Loops).Select(l => ($"loop {l.Sound}", l.When.Facts)))
            .Concat(book.Items.Values.SelectMany(i => i.Icons.Select(c => ($"icon {c.Icon}", c.When.Facts))));
        foreach (var (where, list) in needs)
            foreach (var need in list)
                if (need[0] == '@' ? !book.Rooms.ContainsKey(need[1..]) : need[0] != '#' && !set.Contains(need)) Problem($"{where}: nothing ever makes \"{need}\" true");
        var spots = book.Rooms.Values.SelectMany(r => r.Spots).Select(s => s.Id).Concat(book.Items.Keys).ToHashSet();
        var topics = book.Rules.Where(r => r.Verb == "topic").Select(r => r.Target).ToHashSet();
        foreach (var r in book.Rules)
        {
            var where = $"{r.File} line {r.Line}";
            if (r.Verb is "use" or "look" or "with" && r.Target != "*" && !spots.Contains(r.Target)) Problem($"{where}: there is no {r.Target}");
            if (r.Verb is "enter" or "after" or "every" && !book.Rooms.ContainsKey(r.Target)) Problem($"{where}: there is no room {r.Target}");
            if (r.Verb == "with" && r.Item != "*" && !book.Items.ContainsKey(r.Item)) Problem($"{where}: there is no item {r.Item}");
            if (r.Go != null && !book.Rooms.ContainsKey(r.Go)) Problem($"{where}: there is no room {r.Go}");
            foreach (var s in r.Steps)
            {
                if (s.Do == "open" && !book.Carvings.ContainsKey(s.Words[0])) Problem($"{where}: there is no writing called {s.Text}");
                if (s.Do is "show" or "hide" && s.Text[0] != '#' && !set.Contains(s.Text)) Problem($"{where}: there is no {s.Text} to {s.Do}");
                if (s.Do == "talk" && !topics.Contains(s.Text)) Problem($"{where}: there are no topics called {s.Text}");
            }
        }
        foreach (var room in book.Rooms.Values)
        {
            foreach (var s in room.Spots.Where(s => s.StandX < room.Floor.Left || s.StandX > room.Floor.Right || s.StandY < room.Floor.Top || s.StandY > room.Floor.Bottom))
                Problem($"{room.Id}: Teo can't stand where {s.Id} wants her");
            foreach (var s in room.Spots.Where(s => s.Right <= s.Left || s.Bottom <= s.Top || s.Name == "")) Problem($"{room.Id}: {s.Id} has no size or no name");
        }
        foreach (var i in book.Items.Values.Where(i => i.Icons.Count == 0 || i.Icons[^1].When.Needs.Count > 0)) Problem($"item {i.Id} needs an icon that always fits, listed last");
    }
}
