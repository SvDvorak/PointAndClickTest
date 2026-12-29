namespace Hulls;

/// <summary>A small bitmap font read from assets/font.txt, where each letter is drawn with # and dots.</summary>
sealed class Font
{
    public const int LineHeight = 10;
    readonly record struct Glyph(int Width, int Top, string[] Rows);
    readonly Dictionary<char, Glyph> _glyphs = [];

    public Font(string name)
    {
        foreach (var line in File.ReadLines(Files.Asset(name)))
        {
            if (line.Length < 5) continue;
            var rows = line[4..].Split('/');
            if (rows.Any(r => r.Length != rows[0].Length)) throw new InvalidDataException($"Uneven letter: {line}");
            _glyphs.Add(line[0], new Glyph(rows[0].Length, line[2] - '0', rows));
        }
    }

    public bool Has(char c) => c == ' ' || _glyphs.ContainsKey(c);

    int Advance(char c) => c == ' ' ? 3 : (_glyphs.TryGetValue(c, out var g) ? g.Width : _glyphs['?'].Width) + 1;

    public int Measure(string text) => Math.Max(0, text.Sum(Advance) - 1);

    /// <summary>Splits text into lines no wider than the given number of pixels.</summary>
    public List<string> Wrap(string text, int width)
    {
        var lines = new List<string>();
        var line = "";
        foreach (var word in text.Split(' '))
        {
            var longer = line.Length == 0 ? word : line + " " + word;
            if (line.Length > 0 && Measure(longer) > width) { lines.Add(line); line = word; }
            else line = longer;
        }
        lines.Add(line);
        return lines;
    }

    public void Draw(Canvas canvas, string text, int x, int y, uint colour, bool outline = true)
    {
        var black = Canvas.Colour("08080d");
        if (outline)
            for (var dy = -1; dy <= 1; dy++)
                for (var dx = -1; dx <= 1; dx++)
                    if (dx != 0 || dy != 0) Paint(canvas, text, x + dx, y + dy, black);
        Paint(canvas, text, x, y, colour);
    }

    void Paint(Canvas canvas, string text, int x, int y, uint colour)
    {
        foreach (var c in text)
        {
            if (c != ' ')
            {
                var glyph = _glyphs.TryGetValue(c, out var g) ? g : _glyphs['?'];
                for (var row = 0; row < glyph.Rows.Length; row++)
                    for (var col = 0; col < glyph.Width; col++)
                        if (glyph.Rows[row][col] == '#') canvas.Dot(x + col, y + glyph.Top + row, colour);
            }
            x += Advance(c);
        }
    }
}
