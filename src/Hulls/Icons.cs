namespace Hulls;

/// <summary>Small pictures typed as letters in assets/icons.txt. The first line says which colour each letter means.</summary>
static class Icons
{
    public static Dictionary<string, Picture> Load()
    {
        var blocks = File.ReadAllText(Files.Asset("icons.txt")).ReplaceLineEndings("\n").Trim().Split("\n\n");
        var key = blocks[0].Split(' ').Skip(1).ToDictionary(k => k[0], k => Canvas.Colour(k[1..]));
        key['.'] = 0;
        var icons = new Dictionary<string, Picture>();
        foreach (var block in blocks.Skip(1))
        {
            var rows = block.Split('\n');
            if (rows.Length != 17 || rows.Skip(1).Any(r => r.Length != 16)) throw new InvalidDataException($"The icon {rows[0]} is not 16 by 16.");
            icons.Add(rows[0], new Picture(rows.Skip(1).SelectMany(r => r.Select(c => key[c])).ToArray(), 16, 16));
        }
        return icons;
    }
}
