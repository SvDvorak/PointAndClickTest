namespace Hulls;

/// <summary>Teo on the floor of a room: where she is, which way she faces and which frame to draw.</summary>
sealed class Teo
{
    const double Speed = 52;          // pixels per second
    const double PixelsPerFrame = 4;  // the walk covers 32 pixels in 8 frames, so planted feet stay put

    readonly Picture _strip = Picture.Load("sprites/teo.png");
    readonly Dictionary<string, (int First, int Count)> _poses = [];
    readonly int _width, _height, _middle, _soles;
    double _toX, _toY, _walked, _time;
    string _pose = "stand";

    public double X, Y;
    public bool FacingLeft;
    public bool Walking { get; private set; }
    public bool Talking;
    public bool Carving => _pose == "carve";
    public bool Down => _pose == "fall";    // on the floor, until a scene lets her get up
    public Action? Stepped;             // each time a foot comes down
    public int HeadTop => (int)Y - 49;

    public Teo()
    {
        var lines = File.ReadAllLines(Files.Asset("sprites/teo.txt"));
        var size = lines[0].Split(' ');
        (_width, _height, _middle, _soles) = (int.Parse(size[1]), int.Parse(size[2]), int.Parse(size[4]), int.Parse(size[5]));
        foreach (var line in lines.Skip(1))
        {
            var w = line.Split(' ');
            _poses.Add(w[0], (int.Parse(w[1]), int.Parse(w[2])));
        }
    }

    public void Pose(string name)
    {
        if (!_poses.ContainsKey(name)) throw new InvalidDataException($"Teo has no pose called {name}.");
        (_pose, _time) = (name, 0);
    }

    public void Place(double x, double y, string facing)
    {
        (X, Y, Walking) = (x, y, false);
        Face(facing);
    }

    public void Face(string facing)
    {
        if (facing is "left" or "right") { FacingLeft = facing == "left"; Pose("stand"); }
        else Pose(facing);
    }

    public void WalkTo(double x, double y)
    {
        (_toX, _toY) = (x, y);
        Walking = Math.Abs(x - X) + Math.Abs(y - Y) > 1;
        if (Walking && Math.Abs(x - X) > 2) FacingLeft = x < X;
        if (Walking) Pose("walk");
    }

    public void Stop()
    {
        if (Walking) Pose("stand");
        Walking = false;
    }

    public void Update(double seconds)
    {
        _time += seconds;
        if (!Walking) return;
        double dx = _toX - X, dy = _toY - Y, left = Math.Sqrt(dx * dx + dy * dy), step = Math.Min(left, Speed * seconds);
        if (left > 0) (X, Y) = (X + dx / left * step, Y + dy / left * step);
        if ((int)((_walked + step) / 16) != (int)(_walked / 16)) Stepped?.Invoke();
        _walked += step;
        if (left - step > 0.01) return;
        (X, Y) = (_toX, _toY);
        Stop();
    }

    int Frame()
    {
        var pose = _pose == "stand" && Talking ? "talk" : _pose;
        var (first, count) = _poses[pose];
        return first + pose switch
        {
            "walk" => (int)(_walked / PixelsPerFrame) % count,
            "stand" or "front" or "back" or "sit" or "cube" => (int)(_time / 1.7) % count,
            "climb" => (int)(_time / 0.28) % count,
            "talk" => (int)(_time / 0.45) % count,
            "carve" => (int)(_time / 0.16) % count,
            "press" => (int)(_time / 0.5) % count,
            "rise" => Math.Min(count - 1, (int)(_time / 0.45)),
            _ => Math.Min(count - 1, (int)(_time / 0.22)),
        };
    }

    public void Draw(Canvas canvas, int shake)
    {
        var frame = Frame();
        int left = (int)Math.Round(X) - _middle + shake, top = (int)Math.Round(Y) - _soles;
        for (var y = 0; y < _height; y++)
            for (var x = 0; x < _width; x++)
            {
                var p = _strip.Pixels[y * _strip.Width + frame * _width + x];
                if (p >> 24 > 127) canvas.Dot(left + (FacingLeft ? 2 * _middle - x : x), top + y, p);
            }
    }
}
