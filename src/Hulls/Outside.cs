namespace Hulls;

/// <summary>The station seen from outside: still, burning for home, or folding away.</summary>
sealed class Outside
{
    public static readonly string[] States = ["outside", "outside_burn", "fold_1", "fold_2", "gone"];
    const int Left = 108, Top = 50;
    const double FoldTime = 1.5;

    readonly Picture _sky = Picture.Load("views/sky.png"), _station = Picture.Load("views/station.png");
    readonly uint _blue = Canvas.Colour("2c62e0"), _deep = Canvas.Colour("12307a"), _pale = Canvas.Colour("9cc6ff"), _glow = Canvas.Colour("c55f2e");
    string _state = "outside";
    double _time;

    public string State
    {
        get => _state;
        set
        {
            if (!States.Contains(value)) throw new InvalidDataException($"No view called {value}.");
            (_state, _time) = (value, 0);
        }
    }

    public void Update(double seconds) => _time += seconds;

    public void Draw(Canvas canvas)
    {
        canvas.Draw(_sky, 0, 0);
        int w = _station.Width, h = _station.Height;
        switch (_state)
        {
            case "outside":
                Station(canvas, (int)Math.Round(Math.Sin(_time * 0.5)), 0, w, h);
                break;
            case "outside_burn":
                // One long, even burn. The station slowly gathers way.
                var x = (int)(_time * _time * 0.35);
                Flames(canvas, Left + x, Math.Min(1, _time / 1.5));
                Station(canvas, 0, x, w, h);
                break;
            case "fold_1":
                // The right half swings over onto the left half, like a page.
                Station(canvas, 0, 0, w / 2, h);
                Fold(canvas, Math.Min(1, _time / FoldTime), sideways: true);
                break;
            case "fold_2":
                var t = Math.Min(1, _time / FoldTime);
                if (_time < FoldTime + 0.1)
                {
                    Station(canvas, 0, 0, w / 2, h, fromRow: h / 2);
                    Fold(canvas, t, sideways: false);
                }
                else
                {
                    // What is left closes to a line, and the line to a point.
                    var rest = Math.Max(0, 1 - (_time - FoldTime - 0.1) / 0.5);
                    var half = (int)(w / 4 * rest * rest);
                    if (rest > 0) canvas.Fill(Left + w / 4 - half, Top + h / 2, 2 * half + 1, 1, rest > 0.4 ? _glow : _pale);
                }
                break;
        }
    }

    void Station(Canvas canvas, int down, int right, int columns, int rows, int fromRow = 0)
    {
        for (var y = fromRow; y < rows; y++)
            for (var x = 0; x < columns; x++)
                if (_station.Pixels[y * _station.Width + x] is var p && p >> 24 > 127) canvas.Dot(Left + right + x, Top + down + y, p);
    }

    /// <summary>One half of what is left, turning about its inner edge until it lies on the other half.</summary>
    void Fold(Canvas canvas, double t, bool sideways)
    {
        int w = _station.Width, h = _station.Height, middle = sideways ? w / 2 : h / 2;
        var turn = Math.Cos(t * Math.PI);
        for (var step = 0; step <= middle * 2; step++)      // half pixels, so that nothing is left out
        {
            var far = step / 2.0;
            var source = sideways ? middle + (int)far : middle - 1 - (int)far;
            if (source < 0 || source >= (sideways ? w : h)) continue;
            var target = sideways ? middle + (int)Math.Round(far * turn) : middle - (int)Math.Round(far * turn);
            for (var other = 0; other < (sideways ? h : w / 2); other++)
            {
                var p = sideways ? _station.Pixels[other * w + source] : _station.Pixels[source * w + other];
                if (p >> 24 > 127) canvas.Dot(Left + (sideways ? target : other), Top + (sideways ? other : target), p);
            }
        }
        if (t is > 0 and < 1)
            if (sideways) canvas.Fill(Left + middle, Top + 4, 1, h - 8, _glow);
            else canvas.Fill(Left + 4, Top + middle, w / 2 - 8, 1, _glow);
    }

    void Flames(Canvas canvas, int x, double strength)
    {
        var beat = (int)(_time * 14) % 3;
        foreach (var (dx, dy, tall) in new[] { (2, 29, 5), (6, 38, 3), (2, 44, 4) })
        {
            var reach = (int)((tall * 6 + beat) * strength);
            for (var row = -tall / 2; row <= tall / 2; row++)
            {
                var length = Math.Max(0, reach - Math.Abs(row) * reach / (tall / 2 + 1));
                canvas.Fill(x + dx - length, Top + dy + row, length, 1, _deep);
                canvas.Fill(x + dx - length * 2 / 3, Top + dy + row, length * 2 / 3, 1, _blue);
                if (row == 0 || tall > 4 && Math.Abs(row) == 1) canvas.Fill(x + dx - length / 3, Top + dy + row, length / 3, 1, _pale);
            }
        }
    }
}
