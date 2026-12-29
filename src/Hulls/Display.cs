using MoonWorks;
using MoonWorks.Graphics;

namespace Hulls;

/// <summary>Where the picture sits in a window: the largest whole-number size that fits, centred.</summary>
readonly record struct Fit(int Scale, int Left, int Top)
{
    public static Fit For(uint width, uint height)
    {
        var scale = (int)Math.Max(1, Math.Min(width / Canvas.Width, height / Canvas.Height));
        return new Fit(scale, ((int)width - Canvas.Width * scale) / 2, ((int)height - Canvas.Height * scale) / 2);
    }

    /// <summary>Turns a window position into a picture position. Rounds down, so the borders stay outside.</summary>
    public (int X, int Y) ToGame(int x, int y) =>
        ((int)Math.Floor((x - Left) / (double)Scale), (int)Math.Floor((y - Top) / (double)Scale));
}

/// <summary>Puts the finished picture on the screen.</summary>
sealed class Display(GraphicsDevice device)
{
    readonly Texture _canvas = Texture.Create2D(device, "canvas", Canvas.Width, Canvas.Height,
        TextureFormat.R8G8B8A8Unorm, TextureUsageFlags.Sampler);
    readonly ResourceUploader _uploader = new(device, Canvas.Width * Canvas.Height * 4);

    public void Present(Canvas canvas, Window window)
    {
        _uploader.SetTextureData(new TextureRegion(_canvas), (ReadOnlySpan<uint>)canvas.Pixels, true);
        _uploader.Upload();
        var commands = device.AcquireCommandBuffer();
        var target = commands.AcquireSwapchainTexture(window);
        if (target != null) commands.Blit(Letterbox(target));
        device.Submit(commands);
    }

    BlitInfo Letterbox(Texture target)
    {
        var fit = Fit.For(target.Width, target.Height);
        return new BlitInfo
        {
            Source = new BlitRegion(_canvas),
            Destination = new BlitRegion
            {
                Texture = target.Handle,
                X = (uint)Math.Max(0, fit.Left),
                Y = (uint)Math.Max(0, fit.Top),
                W = Math.Min(target.Width, (uint)(Canvas.Width * fit.Scale)),
                H = Math.Min(target.Height, (uint)(Canvas.Height * fit.Scale)),
            },
            LoadOp = LoadOp.Clear,
            ClearColor = new FColor { R = 0, G = 0, B = 0, A = 1 },
            Filter = Filter.Nearest,
        };
    }

    /// <summary>Draws at any window size without a window and returns the result, for testing.</summary>
    public uint[] Render(Canvas canvas, uint width, uint height)
    {
        _uploader.SetTextureData(new TextureRegion(_canvas), (ReadOnlySpan<uint>)canvas.Pixels, true);
        _uploader.Upload();
        using var target = Texture.Create2D(device, "test", width, height, TextureFormat.R8G8B8A8Unorm,
            TextureUsageFlags.ColorTarget | TextureUsageFlags.Sampler);
        using var buffer = TransferBuffer.Create<uint>(device, "test", TransferBufferUsage.Download, width * height);
        var commands = device.AcquireCommandBuffer();
        commands.Blit(Letterbox(target));
        var copy = commands.BeginCopyPass();
        copy.DownloadFromTexture(new TextureRegion(target), new TextureTransferInfo { TransferBuffer = buffer.Handle });
        commands.EndCopyPass(copy);
        var fence = device.SubmitAndAcquireFence(commands);
        device.WaitForFence(fence);
        device.ReleaseFence(fence);
        var pixels = buffer.Map<uint>(false).ToArray();
        buffer.Unmap();
        return pixels;
    }
}
