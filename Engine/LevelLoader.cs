using SkiaSharp;
using System.Text.Json;
namespace Sonic2Maui.Engine{
 public class SpawnObj{public int x{get;set;}public int y{get;set;}public string id{get;set;}="";public string subtype{get;set;}="";public bool Collected{get;set;}}
 public class LevelData{
  public int[][] Chunks{get;set;}=Array.Empty<int[]>();
  public List<SpawnObj> Objects{get;set;}=new();
  public SKBitmap? SonicSheet{get;set;}
  public SKBitmap? BossSheet{get;set;}
  public static async Task<LevelData> LoadAsync(string mapFile,string objFile){
   var d=new LevelData();
   try{using var s=await FileSystem.OpenAppPackageFileAsync($"MAPAS/DATA/MAP/{mapFile}");d.Chunks=JsonSerializer.Deserialize<int[][]>(s)??Array.Empty<int[]>();}catch{}
   try{using var s=await FileSystem.OpenAppPackageFileAsync($"OBJETOS/{objFile}");d.Objects=JsonSerializer.Deserialize<List<SpawnObj>>(s)??new();}catch{}
   try{using var s=await FileSystem.OpenAppPackageFileAsync("SPRITES/DATA/PLAYCG.BIN.png");d.SonicSheet=SKBitmap.Decode(s);}catch{}
   try{using var s=await FileSystem.OpenAppPackageFileAsync("SPRITES/DATA/Y_LASTBO.CG.png");d.BossSheet=SKBitmap.Decode(s);}catch{}
   return d;
  }
  public float GetFloorY(float x,float y){
   int col=(int)(x/128f),row=(int)(y/128f);
   if(row>=0&&row<Chunks.Length&&col>=0&&col<Chunks[row].Length&&Chunks[row][col]!=0)return row*128f;
   return 1800f;
  }
 }
}
