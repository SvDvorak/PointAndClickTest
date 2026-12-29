namespace Hulls.Story;

/// <summary>Where the player is and what is true. This is all that a save needs.</summary>
public sealed class Situation
{
    public string Room = "";
    public readonly SortedSet<string> Facts = new(StringComparer.Ordinal);
}

/// <summary>Applies the rules. Knows nothing about pictures, sound or windows.</summary>
public sealed class Rulebook(Book book)
{
    readonly Dictionary<string, int> _turns = [];
    public Book Book => book;

    /// <summary>The first rule that fits. Using something with no rule of its own looks at it instead.</summary>
    public Rule? Find(Situation now, string verb, string target, string item = "")
    {
        var facts = now.Facts;
        IEnumerable<Rule> Fits(string v, string t, string i) => book.Rules.Where(r => r.Verb == v && r.Target == t && r.Item == i && r.When.Holds(facts));
        if (verb == "with")
            return Fits("with", target, item).FirstOrDefault() ?? NextInTurn(item, Fits("with", "*", item)) ?? NextInTurn("*", Fits("with", "*", "*"));
        return Fits(verb, target, "").FirstOrDefault() ?? (verb == "use" ? Fits("look", target, "").FirstOrDefault() : null);
    }

    /// <summary>General replies take turns, so the same one isn't heard twice in a row.</summary>
    Rule? NextInTurn(string key, IEnumerable<Rule> rules)
    {
        var list = rules.ToList();
        if (list.Count == 0) return null;
        var n = _turns[key] = _turns.GetValueOrDefault(key, -1) + 1;
        return list[n % list.Count];
    }

    public static void Apply(Situation now, Rule rule)
    {
        now.Facts.ExceptWith(rule.Clear);
        now.Facts.UnionWith(rule.Set);
        if (rule.Go != null) now.Room = rule.Go;
    }

    public IEnumerable<Item> Carried(IReadOnlySet<string> facts) => book.Items.Values.Where(i => facts.Contains(i.Id));
}
