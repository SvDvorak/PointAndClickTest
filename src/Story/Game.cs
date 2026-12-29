using System.Text.Json;

namespace Hulls.Story;

/// <summary>Where the player is and what is true. This is all that a save needs.</summary>
public sealed class Situation
{
    public const int Version = 1;
    public string Room = "";
    public readonly SortedSet<string> Facts = new(StringComparer.Ordinal);
    /// <summary>Facts in the order they first became true, so that items keep their place in the bar.</summary>
    public readonly List<string> Order = [];

    sealed record Saved(int Version, string Room, string[] Facts, string[]? Order);

    /// <summary>The facts plus which room Teo is in, for testing conditions.</summary>
    public HashSet<string> View => [.. Facts, "@" + Room];

    public string ToJson() => JsonSerializer.Serialize(new Saved(Version, Room, [.. Facts], [.. Order]));

    /// <summary>Returns null if the text is damaged or from another version.</summary>
    public static Situation? FromJson(string json)
    {
        try
        {
            if (JsonSerializer.Deserialize<Saved>(json) is not { Version: Version, Room: not null, Facts: not null } saved) return null;
            var now = new Situation { Room = saved.Room };
            now.Facts.UnionWith(saved.Facts);
            now.Order.AddRange(saved.Order ?? []);
            return now;
        }
        catch (JsonException) { return null; }
    }
}

/// <summary>Applies the rules. Knows nothing about pictures, sound or windows.</summary>
public sealed class Rulebook(Book book)
{
    readonly Dictionary<string, int> _turns = [];
    public Book Book => book;

    public static Situation NewGame()
    {
        var now = new Situation { Room = "landing" };
        now.Facts.UnionWith(["cube", "notice"]);
        return now;
    }

    /// <summary>The first rule that fits. Using something with no rule of its own looks at it instead.</summary>
    public Rule? Find(Situation now, string verb, string target, string item = "")
    {
        var view = now.View;
        IEnumerable<Rule> Fits(string v, string t, string i) => book.Rules.Where(r => r.Verb == v && r.Target == t && r.Item == i && r.When.Holds(view));
        if (verb == "with")
            return Fits("with", target, item).FirstOrDefault() ?? NextInTurn(item, Fits("with", "*", item)) ?? NextInTurn("*", Fits("with", "*", "*"));
        return Fits(verb, target, "").FirstOrDefault() ?? (verb == "use" ? Fits("look", target, "").FirstOrDefault() : null);
    }

    public List<Rule> Topics(Situation now, string group)
    {
        var view = now.View;
        return [.. book.Rules.Where(r => r.Verb == "topic" && r.Target == group && r.When.Holds(view))];
    }

    /// <summary>
    /// A general reply with a condition comes first, because it says what is wrong right now.
    /// Those without one take turns, so the same one isn't heard twice in a row.
    /// </summary>
    Rule? NextInTurn(string key, IEnumerable<Rule> rules)
    {
        var list = rules.ToList();
        if (list.Count == 0) return null;
        if (list[0].When.Needs.Count > 0) return list[0];
        var n = _turns[key] = _turns.GetValueOrDefault(key, -1) + 1;
        return list[n % list.Count];
    }

    public static void Apply(Situation now, Rule rule)
    {
        now.Facts.ExceptWith(rule.Clear);
        now.Facts.UnionWith(rule.Set);
        now.Order.AddRange(rule.Set.Where(f => !now.Order.Contains(f)).ToList());
        if (rule.Go != null) now.Room = rule.Go;
    }

    /// <summary>What Teo carries, first picked up first.</summary>
    public IEnumerable<Item> Carried(IReadOnlySet<string> facts, List<string> order) =>
        book.Items.Values.Where(i => facts.Contains(i.Id)).OrderBy(i => order.IndexOf(i.Id));
}
