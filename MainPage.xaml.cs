using SkiaSharp;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;
using Sonic2Maui.Physics;
using Sonic2Maui.Entities;
using Sonic2Maui.Controls;
using Sonic2Maui.Engine;

namespace Sonic2Maui
{
    public class MainPage : ContentPage
    {
        SKCanvasView Canvas = new();
        SonicPhysics _sonic = new();
        TouchControlsManager _ctrl = new();
        LevelData _lvl = new();
        List<CutEnemy> _enemies = new();
        float _w, _h, _camX, _camY;
        int _animTick, _rings;

        public MainPage()
        {
            Canvas.EnableTouchEvents = true;
            Canvas.Touch += OnTouch;
            Canvas.PaintSurface += OnPaint;
            Content = Canvas;

            InitGame();
            var t = Dispatcher.CreateTimer();
            t.Interval = TimeSpan.FromMilliseconds(16.66);
            t.Tick += (s, e) =>
            {
                if (_w > 0)
                {
                    _ctrl.Update(_w, _h);
                    float floor = _lvl.GetFloorY(_sonic.X, _sonic.Y + 2);
                    _sonic.Update(_ctrl.InputX, _ctrl.InputDown, _ctrl.JumpPressed, _ctrl.JumpHeld, floor);
                    foreach (var o in _lvl.Objects)
                    {
                        if (!o.Collected && MathF.Abs(_sonic.X - o.x) < 24 && MathF.Abs((_sonic.Y - 16) - o.y) < 24)
                        {
                            o.Collected = true;
                            _rings++;
                        }
                    }
                    foreach (var en in _enemies) en.Update(_sonic.X, _sonic.Y);
                    _camX = MathF.Max(0, _sonic.X - (_w / 4f));
                    _camY = MathF.Max(0, _sonic.Y - (_h / 4f));
                    _animTick++;
                }
                Canvas.InvalidateSurface();
            };
            t.Start();
        }

        async void InitGame()
        {
            try { using var s = await FileSystem.OpenAppPackageFileAsync("Controls/controls_2013.png"); _ctrl.Load(SKBitmap.Decode(s)); } catch { }
            _lvl = await LevelData.LoadAsync("MAP08.BIN.json", "ZONE080.SMP.json");
            foreach (var o in _lvl.Objects.Take(40))
            {
                if (o.id != "0x0" && o.id != "0x1")
                    _enemies.Add((o.x % 2 == 0) ? new ValkyrieBadnik(o.x, o.y) : new GatorBadnik(o.x, o.y));
            }
            if (_lvl.Objects.Count > 0) { _sonic.X = _lvl.Objects[0].x; _sonic.Y = _lvl.Objects[0].y - 32; }
        }

        void OnTouch(object? s, SKTouchEventArgs e) { _ctrl.Touch(e.Id, e.ActionType, e.Location); e.Handled = true; }

        void OnPaint(object? s, SKPaintSurfaceEventArgs e)
        {
            _w = e.Info.Width; _h = e.Info.Height;
            var c = e.Surface.Canvas;
            c.Clear(new SKColor(24, 32, 80));
            c.Save(); c.Scale(2f); c.Translate(-_camX, -_camY);
            using var p = new SKPaint();

            if (_lvl.Chunks.Length > 0)
            {
                int c0 = Math.Max(0, (int)(_camX / 128)), c1 = Math.Min(127, c0 + 7);
                int r0 = Math.Max(0, (int)(_camY / 128)), r1 = Math.Min(_lvl.Chunks.Length - 1, r0 + 5);
                for (int r = r0; r <= r1; r++)
                    for (int col = c0; col <= c1; col++)
                    {
                        int id = _lvl.Chunks[r][col];
                        if (id == 0) continue;
                        p.Color = new SKColor((byte)((id * 37) % 180 + 60), (byte)((id * 73) % 180 + 60), (byte)((id * 19) % 180 + 60));
                        c.DrawRect(col * 128, r * 128, 127, 127, p);
                    }
            }

            p.Color = SKColors.Gold;
            foreach (var o in _lvl.Objects)
                if (!o.Collected && MathF.Abs(o.x - _camX) < 600) c.DrawCircle(o.x, o.y, 6, p);

            foreach (var en in _enemies)
            {
                if (MathF.Abs(en.X - _camX) > 600) continue;
                p.Color = SKColors.Crimson;
                c.DrawRect(en.X - 10, en.Y - 20, 20, 20, p);
            }

            if (_lvl.SonicSheet != null)
            {
                int frame = (_animTick / 6) % 4;
                var src = SKRectI.Create(frame * 32, 0, 32, 32);
                c.Save();
                if (_sonic.Facing < 0) c.Scale(-1, 1, _sonic.X, _sonic.Y);
                c.DrawBitmap(_lvl.SonicSheet, src, SKRect.Create(_sonic.X - 16, _sonic.Y - 32, 32, 32), p);
                c.Restore();
            }
            else { p.Color = SKColors.Blue; c.DrawCircle(_sonic.X, _sonic.Y - 12, 12, p); }

            c.Restore();
            using var hud = new SKPaint { Color = SKColors.Yellow, IsAntialias = true };
            using var font = new SKFont { Size = 42 };
            c.DrawText($"RINGS: {_rings}", 30, 60, SKTextAlign.Left, font, hud);
            _ctrl.Draw(c, _w, _h, _rings >= 50);
        }
    }
}
