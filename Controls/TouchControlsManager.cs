using SkiaSharp;
using SkiaSharp.Views.Maui;
using System;
using System.Collections.Generic;

namespace Sonic2Maui.Controls
{
 public class TouchControlsManager
 {
  public int InputX { get; private set; }
  public bool InputDown { get; private set; }
  public bool InputUp { get; private set; }
  public bool JumpHeld { get; private set; }
  public bool JumpPressed { get; private set; }
  public bool PausePressed { get; private set; }
  public bool SuperPressed { get; private set; }

  private bool _prevJump, _prevPause, _prevSuper;
  private readonly Dictionary<long, SKPoint> _touches = new();

  public void Load(SKBitmap raw) { /* The controls are drawn natively; no external PNG is required. */ }
  public void Touch(long id, SKTouchAction act, SKPoint loc)
  {
   if (act == SKTouchAction.Pressed || act == SKTouchAction.Moved) _touches[id] = loc;
   else if (act == SKTouchAction.Released || act == SKTouchAction.Cancelled) _touches.Remove(id);
  }

  private static SKPoint DpadCenter(float h) => new(115, h - 118);
  private static SKPoint JumpCenter(float w, float h) => new(w - 105, h - 115);
  private static SKPoint SuperCenter(float w, float h) => new(w - 220, h - 78);
  private static SKRect PauseRect(float w) => SKRect.Create(w - 66, 22, 48, 48);

  public void Update(float w, float h)
  {
   InputX = 0; InputDown = false; InputUp = false;
   bool jump = false, pause = false, super = false;
   var dc = DpadCenter(h); var jc = JumpCenter(w,h); var sc = SuperCenter(w,h);
   foreach (var pt in _touches.Values)
   {
    float dx = pt.X - dc.X, dy = pt.Y - dc.Y;
    if (MathF.Sqrt(dx*dx + dy*dy) < 94)
    {
     if (dx < -20) InputX = -1; else if (dx > 20) InputX = 1;
     if (dy > 20) InputDown = true; else if (dy < -20) InputUp = true;
    }
    if (SKPoint.Distance(pt,jc) < 58) jump = true;
    if (SKPoint.Distance(pt,sc) < 38) super = true;
    if (PauseRect(w).Contains(pt)) pause = true;
   }
   JumpHeld = jump; JumpPressed = jump && !_prevJump;
   PausePressed = pause && !_prevPause; SuperPressed = super && !_prevSuper;
   _prevJump = jump; _prevPause = pause; _prevSuper = super;
  }

  public void Draw(SKCanvas c, float w, float h, bool canSuper)
  {
   using var fill = new SKPaint { IsAntialias = true, Color = new SKColor(20,24,36,150), Style = SKPaintStyle.Fill };
   using var edge = new SKPaint { IsAntialias = true, Color = new SKColor(245,245,255,210), Style = SKPaintStyle.Stroke, StrokeWidth = 3 };
   using var glyph = new SKPaint { IsAntialias = true, Color = SKColors.White, TextAlign = SKTextAlign.Center };
   using var font = new SKFont { Size = 34, Typeface = SKTypeface.Default };
   var d = DpadCenter(h); float r = 32;
   // Four directional buttons are individually visible and easy to press.
   DrawButton(c,new SKRect(d.X-r,d.Y-3*r,d.X+r,d.Y-r), "▲",fill,edge,glyph,font);
   DrawButton(c,new SKRect(d.X-r,d.Y+r,d.X+r,d.Y+3*r), "▼",fill,edge,glyph,font);
   DrawButton(c,new SKRect(d.X-3*r,d.Y-r,d.X-r,d.Y+r), "◀",fill,edge,glyph,font);
   DrawButton(c,new SKRect(d.X+r,d.Y-r,d.X+3*r,d.Y+r), "▶",fill,edge,glyph,font);
   var j = JumpCenter(w,h); DrawButton(c,SKRect.Create(j.X-58,j.Y-58,116,116),JumpHeld?"A":"A",fill,edge,glyph,font);
   var pause = PauseRect(w); DrawButton(c,pause,"Ⅱ",fill,edge,glyph,font);
   if (canSuper) { var s=SuperCenter(w,h); DrawButton(c,SKRect.Create(s.X-38,s.Y-38,76,76),"S",fill,edge,glyph,font); }
  }
  private static void DrawButton(SKCanvas c,SKRect rect,string label,SKPaint fill,SKPaint edge,SKPaint glyph,SKFont font)
  {
   c.DrawRoundRect(rect,16,16,fill); c.DrawRoundRect(rect,16,16,edge);
   glyph.TextSize = MathF.Min(34,rect.Height*0.55f);
   c.DrawText(label,rect.MidX,rect.MidY+glyph.TextSize*0.35f,font,glyph);
  }
 }
}