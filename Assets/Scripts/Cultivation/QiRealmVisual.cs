using UnityEngine;
namespace Renegade.Cultivation {
public static class QiRealmVisual {
private static readonly Color[] colors={Color.clear,new Color(.4f,.8f,1),new Color(.25f,1,.65f),new Color(1,.75f,.2f),new Color(.65f,.5f,1),new Color(.9f,.4f,1),new Color(1,.5f,.2f),new Color(1,.94f,.65f)};
public static float RelativeSize(float realm,float observerRealm)=>realm<0?12f:realm==0?0f:Mathf.Clamp(Mathf.Pow(2.5f,realm-observerRealm),.2f,5f);
private static Texture2D glow;
private static Texture2D Glow(){if(glow!=null)return glow;glow=new Texture2D(64,64,TextureFormat.RGBA32,false);glow.hideFlags=HideFlags.HideAndDontSave;for(int y=0;y<64;y++)for(int x=0;x<64;x++){float d=Vector2.Distance(new Vector2(x,y),new Vector2(31.5f,31.5f))/31.5f;glow.SetPixel(x,y,new Color(1,1,1,Mathf.Pow(Mathf.Clamp01(1-d),2)));}glow.Apply();return glow;}
public static float DetectionRadius(float realm,float observerRealm)=>realm<0?1200f:realm==0?0:60f*RelativeSize(realm,observerRealm);
public static void Draw(Vector2 p,float realm,float observerRealm,float scale){
if(realm==0)return;
Color c=realm<0?new Color(.85f,.85f,.9f):colors[Mathf.Clamp(Mathf.FloorToInt(realm),0,7)];
float radius=RelativeSize(realm,observerRealm);
float size=Mathf.Clamp(12+radius*32*scale,realm<0?48:12,Mathf.Max(80,Screen.height*.95f));
float pulse=1+.07f*Mathf.Sin(Time.unscaledTime*2);size*=pulse;
GUI.color=new Color(c.r,c.g,c.b,.65f);GUI.DrawTexture(new Rect(p.x-size/2,p.y-size*.75f,size,size*1.5f),Glow());
GUI.color=new Color(c.r,c.g,c.b,.9f);GUI.DrawTexture(new Rect(p.x-size*.15f,p.y-size*.25f,size*.3f,size*.5f),Glow());
if(realm<0){GUI.color=new Color(1,1,1,.95f);GUI.DrawTexture(new Rect(p.x-size*.06f,p.y-size*.09f,size*.12f,size*.18f),Glow());}
GUI.color=Color.white;
}
}}
