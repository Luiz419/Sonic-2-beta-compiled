using SkiaSharp;
using SkiaSharp.Views.Maui;
using System;
using System.Collections.Generic;
namespace Sonic2Maui.Controls{
 public class TouchControlsManager{
  private SKBitmap _sheet;
  private readonly Dictionary<string,SKRectI> _r=new(){
   ["dpad"]=SKRectI.Create(2,2,64,64),["left"]=SKRectI.Create(68,2,64,64),["right"]=SKRectI.Create(134,2,64,64),
   ["up"]=SKRectI.Create(200,2,64,64),["down"]=SKRectI.Create(266,2,64,64),["upleft"]=SKRectI.Create(2,124,64,64),
   ["upright"]=SKRectI.Create(68,124,64,64),["downleft"]=SKRectI.Create(134,124,64,64),["downright"]=SKRectI.Create(200,124,64,64),
   ["jump"]=SKRectI.Create(2,68,54,54),["jump_p"]=SKRectI.Create(58,68,54,54),["pause"]=SKRectI.Create(114,68,16,16),["super"]=SKRectI.Create(266,124,32,32)
  };
  public int InputX{get;private set;} public bool InputDown{get;private set;} public bool InputUp{get;private set;}
  public bool JumpHeld{get;private set;} public bool JumpPressed{get;private set;} public bool PausePressed{get;private set;} public bool SuperPressed{get;private set;}
  private bool _pj,_pp,_ps; private readonly Dictionary<long,SKPoint> _t=new();
  public void Load(SKBitmap raw){
   _sheet=new SKBitmap(raw.Width,raw.Height,SKColorType.Rgba8888,SKAlphaType.Premul);
   for(int y=0;y<raw.Height;y++)for(int x=0;x<raw.Width;x++){var c=raw.GetPixel(x,y);_sheet.SetPixel(x,y,(c.Red<15&&c.Green<15&&c.Blue>240)?SKColors.Transparent:c);}
  }
  public void Touch(long id,SKTouchAction act,SKPoint loc){if(act==SKTouchAction.Pressed||act==SKTouchAction.Moved)_t[id]=loc;else if(act==SKTouchAction.Released||act==SKTouchAction.Cancelled)_t.Remove(id);}
  public void Update(float w,float h){
   InputX=0;InputDown=false;InputUp=false;bool j=false,p=false,s=false;float sc=2.8f;
   SKPoint dc=new(130,h-130),jc=new(w-130,h-120),supc=new(w-240,h-95);SKRect pr=SKRect.Create(w-90,30,16*sc,16*sc);
   foreach(var pt in _t.Values){
    float dx=pt.X-dc.X,dy=pt.Y-dc.Y;if(MathF.Sqrt(dx*dx+dy*dy)<55*sc){if(dx<-18)InputX=-1;else if(dx>18)InputX=1;if(dy>18)InputDown=true;else if(dy<-18)InputUp=true;}
    if(SKPoint.Distance(pt,jc)<38*sc)j=true;if(SKPoint.Distance(pt,supc)<24*sc)s=true;if(pr.Contains(pt))p=true;
   }
   JumpHeld=j;JumpPressed=j&&!_pj;SuperPressed=s&&!_ps;PausePressed=p&&!_pp;_pj=j;_pp=p;_ps=s;
  }
  public void Draw(SKCanvas c,float w,float h,bool canSuper){
   if(_sheet==null)return;float sc=2.8f;using var p=new SKPaint{FilterQuality=SKFilterQuality.None,Color=SKColors.White.WithAlpha(215)};
   string k="dpad";if(InputUp&&InputX<0)k="upleft";else if(InputUp&&InputX>0)k="upright";else if(InputDown&&InputX<0)k="downleft";else if(InputDown&&InputX>0)k="downright";else if(InputX<0)k="left";else if(InputX>0)k="right";else if(InputUp)k="up";else if(InputDown)k="down";
   Blit(c,k,130,h-130,sc,p);Blit(c,JumpHeld?"jump_p":"jump",w-130,h-120,sc,p);Blit(c,"pause",w-70,50,sc,p);if(canSuper)Blit(c,"super",w-240,h-95,sc,p);
  }
  private void Blit(SKCanvas c,string k,float cx,float cy,float sc,SKPaint p){var s=_r[k];float w=s.Width*sc,h=s.Height*sc;c.DrawBitmap(_sheet,s,SKRect.Create(cx-w/2f,cy-h/2f,w,h),p);}
 }
}
