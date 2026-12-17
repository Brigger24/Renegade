using UnityEngine;
namespace Renegade.Cultivation {
public sealed class SpatialPouchRaider:MonoBehaviour {
public CultivationInventory Victim{get;set;}
private bool stolen;
private void Update(){if(stolen||Victim==null||GetComponent<DomainCombatBody>()?.Health<=0||Vector3.Distance(transform.position,Victim.transform.position)>3)return;var body=Victim.GetComponent<DomainCombatBody>();var inv=GetComponent<CultivationInventory>();if(body==null||body.Health>0||inv==null)return;var pouch=Victim.GetComponent<SpatialPouch>();if(pouch==null||!pouch.Steal(inv))return;stolen=true;GetComponent<CultivatorEnemyAI>()?.SetTarget(null);}
}}