using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(SpiritualDevelopment))]
public sealed class DivineSenseView:MonoBehaviour {
[SerializeField] private LayerMask detectableLayers;
private bool active;
private Collider[] detected=new Collider[128];
private int count;
private CultivationProgression[] distant=new CultivationProgression[0];
private float nextScan;
public bool Active=>active;
private void Update(){
if(Input.GetKeyDown(KeyCode.V))active=!active;
if(active&&Time.time>=nextScan){nextScan=Time.time+.5f;distant=FindObjectsByType<CultivationProgression>(FindObjectsSortMode.None);count=Physics.OverlapSphereNonAlloc(transform.position,GetComponent<SpiritualDevelopment>().DivineSenseRadius,detected,detectableLayers);}
}
private void OnGUI(){
var cam=Camera.main;if(!active||cam==null||GetComponent<SeaOfMemories>()?.IsInside==true)return;
Color old=GUI.color;GUI.color=new Color(.12f,.4f,.65f,.18f);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
for(int x=0;x<16;x++)for(int y=0;y<9;y++){float sx=(x+.5f)*Screen.width/16,sy=(y+.5f)*Screen.height/9;var ray=cam.ScreenPointToRay(new Vector3(sx,sy,0));float q=AmbientQiField.Sample(ray.GetPoint(20));GUI.color=new Color(.3f,.8f,1,Mathf.Clamp(q*.12f,.025f,.55f));GUI.DrawTexture(new Rect(sx-3,Screen.height-sy-3,6,6),Texture2D.whiteTexture);}
GUI.color=Color.white;GUI.Label(new Rect(20,190,350,25),"Divine Sense | Ambient Qi: "+AmbientQiField.Sample(transform.position).ToString("F2"));
var seen=new System.Collections.Generic.HashSet<CultivationProgression>();
for(int i=0;i<count;i++){if(detected[i]==null)continue;var target=detected[i].GetComponentInParent<CultivationProgression>();if(target==null||target.gameObject==gameObject||!seen.Add(target))continue;int realm=target.GetComponent<QiConcealment>()?.PerceivedRealm(GetComponent<CultivationProgression>())??QiConcealment.NaturalReading((int)target.CurrentRealm,GetComponent<CultivationProgression>());
Vector3 p=cam.WorldToScreenPoint(detected[i].bounds.center);if(p.z<=0||p.x<0||p.x>Screen.width||p.y<0||p.y>Screen.height)continue;
QiRealmVisual.Draw(new Vector2(p.x,Screen.height-p.y),realm,(int)GetComponent<CultivationProgression>().CurrentRealm,Mathf.Clamp(12/p.z,.5f,2));GUI.color=Color.white;GUI.Label(new Rect(p.x-70,Screen.height-p.y-65,220,25),realm<0?"Unfathomable cultivation":((CultivationRealm)realm).ToString());}
foreach(var target in distant){if(target==null||target.gameObject==gameObject||seen.Contains(target))continue;var observer=GetComponent<CultivationProgression>();int realm=target.GetComponent<QiConcealment>()?.PerceivedRealm(observer)??QiConcealment.NaturalReading((int)target.CurrentRealm,observer);float distance=Vector3.Distance(transform.position,target.transform.position);if(distance>QiRealmVisual.DetectionRadius(realm,(int)observer.CurrentRealm))continue;Vector3 p=cam.WorldToScreenPoint(target.transform.position+Vector3.up);if(p.z<=0||p.x<0||p.x>Screen.width||p.y<0||p.y>Screen.height)continue;QiRealmVisual.Draw(new Vector2(p.x,Screen.height-p.y),realm,(int)observer.CurrentRealm,Mathf.Clamp(30/p.z,.15f,2));}
foreach(var formation in PlacedFormation.Detected(this,true)){Vector3 p=cam.WorldToScreenPoint(formation.transform.position);if(p.z<=0||p.x<0||p.x>Screen.width||p.y<0||p.y>Screen.height)continue;GUI.color=new Color(1,.7f,.25f);GUI.Label(new Rect(p.x-75,Screen.height-p.y,200,25),"Restriction: "+formation.Blueprint.kind);}
GUI.color=old;
}
}}
