using MoonWorks.Graphics;

namespace Hulls;

/// <summary>A PNG held in memory.</summary>
sealed class Picture(uint[] pixels, int width, int height)
{
    public readonly uint[] Pixels = pixels;
    public readonly int Width = width, Height = height;

    public static unsafe Picture Load(string name)
    {
        var bytes = File.ReadAllBytes(Files.Asset(name));
        var data = ImageUtils.GetPixelDataFromBytes(bytes, out var w, out var h, out _);
        if (data == null) throw new InvalidDataException($"{name} is not a picture this game can read.");
        var pixels = new Span<uint>(data, (int)(w * h)).ToArray();
        ImageUtils.FreePixelData(data);
        return new Picture(pixels, (int)w, (int)h);
    }
}
