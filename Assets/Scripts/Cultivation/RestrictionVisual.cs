using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(PlacedFormation))]
public sealed class RestrictionVisual:MonoBehaviour {
private PlacedFormation formation;
private LineRenderer[] rings;
private Material material;
private void Start(){formation=GetComponent<PlacedFormation>();var shader=Shader.Find("Sprites/Default");if(shader==null){enabled=false;return;}material=new Material(shader);rings=new LineRenderer[3];for(int j=0;j<3;j++){var g=new GameObject("Qi circuit");g.transform.SetParent(transform,false);var l=g.AddComponent<LineRenderer>();l.useWorldSpace=false;l.loop=true;l.positionCount=64;l.widthMultiplier=.045f;l.sharedMaterial=material;rings[j]=l;}}
private void Update(){if(rings==null||formation.Blueprint==null)return;var cam=Camera.main;var observer=cam==null?null:cam.GetComponentInParent<CultivationInventory>();bool visible=formation.Active&&(!formation.Hidden||(observer!=null&&formation.CanDetect(observer,observer.GetComponent<DivineSenseView>()?.Active==true)));for(int j=0;j<rings.Length;j++){var l=rings[j];l.enabled=visible;if(!visible)continue;Color c=Color.HSVToRGB((int)formation.Blueprint.kind/9f,.7f,1);l.startColor=l.endColor=c;float radius=formation.Blueprint.radius*(1-j*.22f);for(int i=0;i<64;i++){float a=i*Mathf.PI*2/64+Time.time*.15f*(j+1);l.SetPosition(i,new Vector3(Mathf.Cos(a)*radius,.15f+j*.08f,Mathf.Sin(a)*radius));}}}
private void OnDestroy(){if(material!=null)Destroy(material);}
}}