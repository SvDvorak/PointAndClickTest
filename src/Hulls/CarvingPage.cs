using Hulls.Story;

namespace Hulls;

/// <summary>A close-up of carved writing. Letters are scratched as strokes, and each hand has its own way of cutting.</summary>
sealed class CarvingPage
{
    // Strokes on a grid 4 wide and 6 high. "|" lifts the tool. Small letters are cut as smaller capitals.
    const string Strokes = """
        A 0,6 2,0 4,6|1,4 3,4
        B 0,0 0,6 3,6 4,5 4,4 3,3 0,3|0,0 3,0 4,1 4,2 3,3
        C 4,1 3,0 1,0 0,1 0,5 1,6 3,6 4,5
        D 0,0 0,6 2,6 4,4 4,2 2,0 0,0
        E 4,0 0,0 0,6 4,6|0,3 3,3
        F 4,0 0,0 0,6|0,3 3,3
        G 4,1 3,0 1,0 0,1 0,5 1,6 3,6 4,5 4,3 2,3
        H 0,0 0,6|4,0 4,6|0,3 4,3
        I 0,0 0,6
        J 3,0 3,5 2,6 1,6 0,5
        K 0,0 0,6|4,0 0,3 4,6
        L 0,0 0,6 3,6
        M 0,6 0,0 2,3 4,0 4,6
        N 0,6 0,0 4,6 4,0
        O 1,0 3,0 4,1 4,5 3,6 1,6 0,5 0,1 1,0
        P 0,6 0,0 3,0 4,1 4,2 3,3 0,3
        Q 1,0 3,0 4,1 4,5 3,6 1,6 0,5 0,1 1,0|2,4 4,6
        R 0,6 0,0 3,0 4,1 4,2 3,3 0,3|2,3 4,6
        S 4,1 3,0 1,0 0,1 0,2 1,3 3,3 4,4 4,5 3,6 1,6 0,5
        T 0,0 4,0|2,0 2,6
        U 0,0 0,5 1,6 3,6 4,5 4,0
        V 0,0 2,6 4,0
        W 0,0 1,6 2.5,2 4,6 5,0
        X 0,0 4,6|4,0 0,6
        Y 0,0 2,3 4,0|2,3 2,6
        Z 0,0 4,0 0,6 4,6
        0 1,0 3,0 4,1 4,5 3,6 1,6 0,5 0,1 1,0
        1 0,1 1,0 1,6
        2 0,1 1,0 3,0 4,1 4,2 0,6 4,6
        3 0,0 4,0 2,2 4,4 4,5 3,6 1,6 0,5
        4 3,6 3,0 0,4 4,4
        5 4,0 0,0 0,3 3,3 4,4 4,5 3,6 0,6
        6 3,0 1,1 0,3 0,5 1,6 3,6 4,5 4,4 3,3 0,3
        7 0,0 4,0 1,6
        8 1,0 3,0 4,1 3,3 1,3 0,1 1,0|1,3 0,5 1,6 3,6 4,5 3,3
        9 4,3 1,3 0,2 0,1 1,0 3,0 4,1 4,4 2,6
        . 0,6 0,6
        , 1,5 0,7
        ' 0,0 0,1
        ! 0,0 0,4|0,6 0,6
        ? 0,1 1,0 3,0 4,1 4,2 2,3 2,4|2,6 2,6
        - 0,3 2,3
        : 0,2 0,2|0,5 0,5
        """;

    static readonly Dictionary<char, (double X, double Y)[][]> Letters = Strokes.Split('\n').Select(l => l.Trim()).ToDictionary(
        l => l[0],
        l => l[2..].Split('|').Select(s => s.Split(' ').Select(p => p.Split(',')).Select(p => (double.Parse(p[0], System.Globalization.CultureInfo.InvariantCulture), double.Parse(p[1]))).ToArray()).ToArray());

    readonly record struct Hand(double Tall, double Small, double Wide, double Slant, double Shake, string Colour);
    // Roux's crew cut neatly, in the warm colour of Tiller's WAIT lamp. Kaul's crew scratch, in the cold colour of CARRY.
    static readonly Dictionary<string, Hand> Hands = new()
    {
        ["neat"] = new(9, 7, 1.15, 0, 0, "d8c896"),
        ["scratched"] = new(10, 7.5, 1.2, 0.2, 0.5, "9cc6ff"),
        ["rough"] = new(10, 8, 1.4, -0.1, 0.55, "b9bbbf"),
        ["child"] = new(13, 11, 1.7, 0.05, 1.3, "eeb07a"),
        ["own"] = new(9, 7.2, 1.2, 0.06, 0.4, "f4e8c4"),
        ["ink"] = new(9, 7, 1.15, 0.12, 0.35, "35211b"),
        ["print"] = new(10, 10, 2, 0, 0, "55352a"),
        ["title"] = new(17, 17, 2.6, 0.05, 0.6, "b9bbbf"),
    };

    const int Left = 22, Wide = 276, Margin = 16;
    readonly List<(Hand Hand, string Text, int Y)> _lines = [];
    readonly int _top, _height;
    readonly bool _paper, _book;

    public int Height => _height;

    public CarvingPage(Carving carving)
    {
        (_paper, _book) = (carving.On is "paper" or "book", carving.On == "book");
        if (!_paper && carving.On != "metal") throw new InvalidDataException($"Nothing can be written on {carving.On}.");
        var y = Margin;
        foreach (var (hand, text) in carving.Lines)
        {
            var h = Hands.TryGetValue(hand, out var known) ? known : throw new InvalidDataException($"No hand called {hand}.");
            foreach (var line in Wrap(h, text)) { _lines.Add((h, line, y)); y += (int)h.Tall + 5; }
            y += 5;
        }
        _height = Math.Max(60, y - 10 + Margin);
        _top = (Canvas.RoomHeight - _height) / 2;
    }

    public static bool CanCarve(char c) => c == ' ' || Letters.ContainsKey(char.ToUpperInvariant(c));

    static double Advance(Hand hand, char c)
    {
        if (c == ' ') return hand.Wide * 3.4;
        if (hand == Hands["print"]) return 10;
        var widest = Letters[char.ToUpperInvariant(c)].Max(s => s.Max(p => p.X));
        return widest * hand.Wide * (char.IsLower(c) ? 0.85 : 1) + 3;
    }

    static List<string> Wrap(Hand hand, string text)
    {
        var lines = new List<string>();
        var line = "";
        foreach (var word in text.Split(' '))
        {
            var longer = line.Length == 0 ? word : line + " " + word;
            if (line.Length > 0 && longer.Sum(c => Advance(hand, c)) > Wide - 2 * Margin) { lines.Add(line); line = word; }
            else line = longer;
        }
        lines.Add(line);
        return lines;
    }

    public void Draw(Canvas canvas)
    {
        canvas.Dim(0.3);
        uint ink = Canvas.Colour("08080d"), plate = Canvas.Colour(_paper ? "d8c896" : "34353f"), edge = Canvas.Colour(_paper ? "f4e8c4" : "4a4b55"),
            low = Canvas.Colour(_paper ? "a07050" : "22222c"), rust = Canvas.Colour("3e3733");
        canvas.Fill(Left - 1, _top - 1, Wide + 2, _height + 2, ink);
        canvas.Fill(Left, _top, Wide, _height, plate);
        for (var i = 0; i < (_paper ? 0 : 46); i++)            // long faint wear marks and a little rust
        {
            int x = Left + 3 + Noise(i, 1) % (Wide - 40), y = _top + 3 + Noise(i, 2) % (_height - 6);
            canvas.Fill(x, y, 6 + Noise(i, 3) % 30, 1, i % 4 == 0 ? rust : low);
        }
        canvas.Fill(Left, _top, Wide, 1, edge);
        canvas.Fill(Left, _top, 1, _height, edge);
        canvas.Fill(Left, _top + _height - 1, Wide, 1, low);
        canvas.Fill(Left + Wide - 1, _top, 1, _height, low);
        if (_book)          // the fold, and the edges of the pages under this one
            foreach (var x in new[] { Left + 8, Left + Wide - 4, Left + Wide - 7 }) canvas.Fill(x, _top, 1, _height, low);
        if (!_paper)
            foreach (var x in new[] { Left + 4, Left + Wide - 7 })
                foreach (var y in new[] { _top + 4, _top + _height - 7 })
                {
                    canvas.Fill(x, y, 3, 3, ink);
                    canvas.Fill(x, y, 2, 2, edge);
                }
        if (!_paper)
            for (var i = 0; i < _lines.Count; i++) Cut(canvas, i, 1, ink);
        for (var i = 0; i < _lines.Count; i++) Cut(canvas, i, 0, Canvas.Colour(_lines[i].Hand.Colour));
    }

    void Cut(Canvas canvas, int index, int down, uint colour)
    {
        var (hand, text, y) = _lines[index];
        Cut(canvas, hand, text, index, Left + Margin, _top + y, down, colour);
    }

    /// <summary>One line of lettering straight onto the picture.</summary>
    public static void Write(Canvas canvas, string hand, string text, int x, int y)
    {
        foreach (var down in new[] { 2, 1 }) Cut(canvas, Hands[hand], text, 0, x, y, down, Canvas.Colour("08080d"));
        Cut(canvas, Hands[hand], text, 0, x, y, 0, Canvas.Colour(Hands[hand].Colour));
    }

    static void Cut(Canvas canvas, Hand hand, string text, int index, double x, int y, int down, uint colour)
    {
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (hand == Hands["print"])
            {
                // Printed letters are stacks of blocks. The same letter always looks the same, but nobody aboard can read it.
                if (c != ' ' && down == 0)
                    for (var cell = 0; cell < 20; cell++)
                        if (Noise(char.ToUpperInvariant(c) * 7, cell / 4 * 2 + Math.Abs(cell % 4 * 2 - 3) / 2) % 100 < 56) canvas.Fill((int)x + cell % 4 * 2, y + cell / 4 * 2, 2, 2, colour);
            }
            else if (c != ' ')
            {
                var tall = char.IsLower(c) ? hand.Small : hand.Tall;
                var wide = hand.Wide * (char.IsLower(c) ? 0.85 : 1);
                var bottom = y + hand.Tall + Wobble(hand, index, i, 0) * 0.6;
                foreach (var (stroke, s) in Letters[char.ToUpperInvariant(c)].Select((v, n) => (v, n)))
                {
                    var points = stroke.Select((p, n) =>
                    {
                        var gy = bottom - tall + p.Y * tall / 6;
                        return (X: x + p.X * wide + hand.Slant * (bottom - gy) + Wobble(hand, index, i, s * 20 + n * 2 + 1),
                                Y: gy + down + Wobble(hand, index, i, s * 20 + n * 2 + 2) * 0.7);
                    }).ToArray();
                    for (var n = 1; n < points.Length; n++) Line(canvas, points[n - 1], points[n], colour);
                }
            }
            x += Advance(hand, c);
        }
    }

    static void Line(Canvas canvas, (double X, double Y) a, (double X, double Y) b, uint colour)
    {
        var steps = (int)Math.Ceiling(Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y)));
        for (var i = 0; i <= steps; i++)
        {
            var t = steps == 0 ? 0 : i / (double)steps;
            canvas.Dot((int)Math.Round(a.X + (b.X - a.X) * t), (int)Math.Round(a.Y + (b.Y - a.Y) * t), colour);
        }
    }

    /// <summary>The same uneven cut every time, so letters don't crawl.</summary>
    static double Wobble(Hand hand, int line, int letter, int point) => hand.Shake * (Noise(line * 131 + letter, point) % 1000 / 500.0 - 1);

    static int Noise(int a, int b)
    {
        var h = (uint)(a * 374761393 + b * 668265263);
        h = (h ^ h >> 13) * 1274126177;
        return (int)((h ^ h >> 16) & 0x7FFFFFFF);
    }
}
