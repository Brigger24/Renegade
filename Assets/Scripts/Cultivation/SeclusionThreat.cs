using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(MeditationController),typeof(CultivationInventory),typeof(CultivationProgression))]
public sealed class SeclusionThreat:MonoBehaviour {
[SerializeField] private CultivatorEnemyAI[] raiderPrefabs;
[SerializeField,Min(10)] private float graceSeconds=180;
private float exposure,nextCheck;
private CultivatorEnemyAI raider;
public event System.Action Warning;
private void Update(){var med=GetComponent<MeditationController>();var inv=GetComponent<CultivationInventory>();if(!med.IsMeditating||ProtectedCultivationZone.Contains(transform.position)){exposure=0;return;}if(raider!=null)return;exposure+=Time.deltaTime*(PlacedFormation.Has(inv,transform.position,FormationKind.Concealment)?.15f:1f);if(exposure<graceSeconds||Time.time<nextCheck)return;nextCheck=Time.time+15;if(Random.value>Mathf.Clamp01((exposure-graceSeconds)/300f+.05f))return;if(raiderPrefabs==null||raiderPrefabs.Length==0)return;var prefab=raiderPrefabs[Random.Range(0,raiderPrefabs.Length)];if(prefab==null)return;Vector3 pos=transform.position+Quaternion.Euler(0,Random.Range(0,360),0)*Vector3.forward*18;if(Physics.Raycast(pos+Vector3.up*50,Vector3.down,out var hit,100))pos=hit.point+Vector3.up;raider=Instantiate(prefab,pos,Quaternion.identity);raider.SetTarget(transform);var theft=raider.gameObject.AddComponent<SpatialPouchRaider>();theft.Victim=inv;exposure=0;if(PlacedFormation.Has(inv,transform.position,FormationKind.Alarm))Warning?.Invoke();}
}}