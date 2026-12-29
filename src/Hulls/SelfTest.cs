namespace Hulls;

/// <summary>"--selftest": checks the parts that need the graphics card, then closes. Exit code 1 if anything fails.</summary>
sealed class SelfTest(App app) : IScreen
{
    readonly HardwareCheck _page = new(app);
    int _frame, _failed;

    void Expect(bool ok, string what)
    {
        if (!ok) _failed++;
        Files.Log($"{(ok ? "ok  " : "FAIL")} {what}");
    }

    public void Update(Controls controls)
    {
        if (++_frame != 20) return;
        app.Sounds.Volume(0);
        app.Canvas.Save(Path.Combine(Files.Home, "selftest.bmp"));
        foreach (var (w, h, scale) in new[] { (1920u, 1080u, 6), (5120u, 1440u, 8), (1300u, 730u, 4), (900u, 500u, 2), (320u, 180u, 1) })
        {
            var fit = Fit.For(w, h);
            var pixels = app.Display.Render(app.Canvas, w, h);
            long wrong = 0;
            for (var y = 0; y < h; y++)
                for (var x = 0; x < w; x++)
                {
                    var (gx, gy) = fit.ToGame(x, y);
                    var expected = (uint)gx < Canvas.Width && (uint)gy < Canvas.Height ? app.Canvas.Pixels[gy * Canvas.Width + gx] : 0xFF000000;
                    if (pixels[y * w + x] != expected) wrong++;
                }
            Expect(wrong == 0 && fit.Scale == scale, $"{w}x{h} is drawn at {fit.Scale}x with {wrong} wrong pixels");
        }
        Expect(Fit.For(5120, 1440).ToGame(1279, 0).X == -1 && Fit.For(5120, 1440).ToGame(1280, 0) == (0, 0), "clicks beside the picture stay outside it");
        Expect(app.Window.Width == app.Window.Height * 16 / 9, $"window opened at {app.Window.Width}x{app.Window.Height}");
        Expect(app.Sounds.Play("airlock"), "sound file plays (silently)");
        Expect(!app.Sounds.Play("no-such-sound"), "a missing sound is reported and survived");
        const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789.,!?'\":;-()/&+=*#%×Ωéöäå";
        Expect(letters.All(app.Font.Has), "every letter is in the font" + string.Concat(letters.Where(c => !app.Font.Has(c)).Select(c => " " + c)));
        Environment.ExitCode = _failed > 0 ? 1 : 0;
        Files.Log(_failed == 0 ? "All passed" : $"{_failed} failed");
        app.Quit();
    }

    public void Draw(Canvas canvas) => _page.Draw(canvas);
}
