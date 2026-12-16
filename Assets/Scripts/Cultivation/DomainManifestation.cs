using System;
using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(DomainInsight),typeof(QiResource),typeof(CultivationProgression))]
public sealed class DomainManifestation:MonoBehaviour {
[SerializeField,Min(0)] private float qiPerSecond=2;
[SerializeField,Min(1)] private float radius=10;
public bool IsManifested {get;private set;}
public float Radius=>radius;
public event Action<CultivationContent,bool> ManifestationChanged;
public bool Activate(){
var d=GetComponent<DomainInsight>().ActiveDomain;
if(GetComponent<DomainClash>()?.CanManifest==false)return false;
if(IsManifested||d==null||(int)GetComponent<CultivationProgression>().CurrentRealm<(int)CultivationRealm.SoulFormation)return false;
if(GetComponent<DomainCombatBody>()?.CanUseTechnique==false)return false;
IsManifested=true;ManifestationChanged?.Invoke(d,true);return true;
}
public void Deactivate(){if(!IsManifested)return;IsManifested=false;ManifestationChanged?.Invoke(GetComponent<DomainInsight>().ActiveDomain,false);}
private void Update(){if(IsManifested&&GetComponent<DomainCombatBody>()?.Health<=0){Deactivate();return;}if(IsManifested&&!GetComponent<QiResource>().TrySpend(qiPerSecond*Time.deltaTime))Deactivate();}
private void OnDisable()=>Deactivate();
private void OnDrawGizmos(){if(IsManifested){Gizmos.color=Color.cyan;Gizmos.DrawWireSphere(transform.position,radius);}}
}}
