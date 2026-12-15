using UnityEngine;
namespace Renegade.Cultivation {
public static class QiRealmVisual {
private static readonly Color[] colors={Color.gray,new Color(.4f,.8f,1),new Color(.25f,1,.65f),new Color(1,.75f,.2f),new Color(.65f,.5f,1),new Color(.9f,.4f,1),new Color(1,.5f,.2f),new Color(1,.94f,.65f)};
private static void Dot(Vector2 p,float size,Color c){GUI.color=c;GUI.DrawTexture(new Rect(p.x-size/2,p.y-size/2,size,size),Texture2D.whiteTexture);}
private static void Ring(Vector2 p,float rx,float ry,int count,float phase,Color c){for(int i=0;i<count;i++){float a=i*2*Mathf.PI/count+phase;Dot(p+new Vector2(Mathf.Cos(a)*rx,Mathf.Sin(a)*ry),2,c);}}
public static void Draw(Vector2 p,int realm,float scale){
scale=Mathf.Clamp(scale,.5f,2);float t=Time.unscaledTime;Color c=realm<0?new Color(.85f,.85f,.9f):colors[Mathf.Clamp(realm,0,7)];
if(realm<0){Ring(p,32*scale,48*scale,32,t*.2f,c);GUI.color=c;GUI.Label(new Rect(p.x-8,p.y-12,30,30),"?");return;}
if(realm==0)return;
Vector2 core=p+Vector2.up*12*scale;
for(int i=0;i<8;i++){float y=(i-4)*5*scale;Dot(p+new Vector2(Mathf.Sin(i*.8f+t)*8*scale,y),2,c);}
if(realm>=2){for(int side=-1;side<=1;side+=2)for(int i=0;i<9;i++)Dot(p+new Vector2(side*Mathf.Sin(i*Mathf.PI/8)*12*scale,(i-4)*5*scale),2,c);}
if(realm>=3){Dot(core,8*scale,c);Ring(core,11*scale,7*scale,16,t,c);}
if(realm>=4){Dot(p-Vector2.up*15*scale,5*scale,c);for(int i=0;i<6;i++)Dot(p+Vector2.up*(i*3-10)*scale,3,c);}
if(realm>=5)Ring(p,25*scale,35*scale,32,t*.4f,c);
if(realm>=6){Ring(p,33*scale,16*scale,36,-t*.7f,c);Ring(p,16*scale,43*scale,36,t*.5f,c);}
if(realm>=7){Ring(p,46*scale,55*scale,48,t*.15f,c);for(int i=0;i<8;i++){float a=i*Mathf.PI/4+t*.2f;Dot(p+new Vector2(Mathf.Cos(a)*42,Mathf.Sin(a)*50)*scale,5*scale,c);}}
}
}}
