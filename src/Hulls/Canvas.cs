namespace Hulls;

/// <summary>The 320×180 picture that everything is painted into.</summary>
sealed class Canvas
{
    public const int Width = 320, Height = 180, RoomHeight = 156;
    public readonly uint[] Pixels = new uint[Width * Height];

    /// <summary>Turns "b9bbbf" into a pixel.</summary>
    public static uint Colour(string hex)
    {
        var v = Convert.ToUInt32(hex, 16);
        return 0xFF000000 | (v & 0xFF) << 16 | (v & 0xFF00) | v >> 16;
    }

    public void Fill(int x, int y, int w, int h, uint colour)
    {
        int x0 = Math.Max(0, x), x1 = Math.Min(Width, x + w);
        for (var row = Math.Max(0, y); row < Math.Min(Height, y + h) && x1 > x0; row++)
            Pixels.AsSpan(row * Width + x0, x1 - x0).Fill(colour);
    }

    public void Frame(int x, int y, int w, int h, uint colour)
    {
        Fill(x, y, w, 1, colour);
        Fill(x, y + h - 1, w, 1, colour);
        Fill(x, y, 1, h, colour);
        Fill(x + w - 1, y, 1, h, colour);
    }

    public void Dot(int x, int y, uint colour)
    {
        if ((uint)x < Width && (uint)y < Height) Pixels[y * Width + x] = colour;
    }

    public void Draw(Picture picture, int x, int y, bool flip = false)
    {
        for (var row = 0; row < picture.Height; row++)
            for (var col = 0; col < picture.Width; col++)
            {
                var p = picture.Pixels[row * picture.Width + (flip ? picture.Width - 1 - col : col)];
                if (p >> 24 > 127) Dot(x + col, y + row, p);
            }
    }

    /// <summary>Saves the picture as a BMP file, for tests.</summary>
    public void Save(string path)
    {
        using var file = new BinaryWriter(File.Create(path));
        file.Write("BM"u8);
        foreach (var n in new[] { 54 + Pixels.Length * 4, 0, 54, 40, Width, -Height, 1 | 32 << 16, 0, Pixels.Length * 4, 2835, 2835, 0, 0 }) file.Write(n);
        foreach (var p in Pixels) file.Write((p & 0xFF00FF00) | (p & 0xFF) << 16 | (p >> 16 & 0xFF));
    }

    public static uint Darker(uint p, double level)
    {
        if (level >= 1) return p;
        var k = (uint)(level * 256);
        return p & 0xFF000000 | (p & 0xFF00FF) * k >> 8 & 0xFF00FF | (p & 0xFF00) * k >> 8 & 0xFF00;
    }

    /// <summary>Fades everything painted so far: 1 leaves it alone, 0 makes it black.</summary>
    public void Dim(double level)
    {
        if (level >= 1) return;
        var k = (uint)(Math.Max(0, level) * 256);
        for (var i = 0; i < Pixels.Length; i++)
        {
            var p = Pixels[i];
            Pixels[i] = 0xFF000000 | ((p & 0xFF00FF) * k >> 8 & 0xFF00FF) | ((p & 0xFF00) * k >> 8 & 0xFF00);
        }
    }
}
