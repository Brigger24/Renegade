using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(SpiritualDevelopment))]
public sealed class DivineSenseView:MonoBehaviour {
[SerializeField] private LayerMask detectableLayers;
private bool active;
private Collider[] detected=new Collider[128];
private int count;
private void Update(){
if(Input.GetKeyDown(KeyCode.V))active=!active;
if(active)count=Physics.OverlapSphereNonAlloc(transform.position,GetComponent<SpiritualDevelopment>().DivineSenseRadius,detected,detectableLayers);
}
private void OnGUI(){
if(!active || Camera.main==null)return;
GUI.Label(new Rect(20,190,300,25),"Divine Sense");
for(int i=0;i<count;i++){
if(detected[i]==null || detected[i].transform.root==transform.root)continue;
Vector3 p=Camera.main.WorldToScreenPoint(detected[i].bounds.center);
if(p.z>0 && p.x>=0 && p.x<=Screen.width && p.y>=0 && p.y<=Screen.height)
GUI.Label(new Rect(p.x-40,Screen.height-p.y-15,100,30),"◇ "+detected[i].name);
}
}
}}
