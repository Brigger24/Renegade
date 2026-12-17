using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(CultivationInventory))]
public sealed class SpatialPouch:MonoBehaviour {
[SerializeField,Min(1)] private int capacity=100;
[SerializeField,Min(1)] private float sealStrength=100;
private CultivationInventory owner,holder;
private float seal;
public int Capacity=>capacity;
public bool Accessible=>holder==owner;
public CultivationInventory Holder=>holder;
private void Awake(){owner=holder=GetComponent<CultivationInventory>();seal=sealStrength;}
public bool Steal(CultivationInventory thief){if(thief==null||holder==null||thief==holder||Vector3.Distance(thief.transform.position,holder.transform.position)>3||holder.GetComponent<DomainCombatBody>()?.Health!=0)return false;holder=thief;return true;}
public bool BreakSeal(CultivationInventory actor){if(actor==null||actor!=holder||actor==owner)return false;var qi=actor.GetComponent<QiResource>();if(qi==null||!qi.TrySpend(10))return false;seal=Mathf.Max(0,seal-5*RestrictionMastery.Of(actor));return seal<=0;}
public bool Loot(CultivationInventory actor){if(actor==null||actor!=holder||actor==owner||seal>0)return false;owner.TransferAllTo(actor);return true;}
public bool Recover(CultivationInventory actor){if(actor!=owner||holder==null||Vector3.Distance(actor.transform.position,holder.transform.position)>3||holder.GetComponent<DomainCombatBody>()?.Health!=0)return false;holder=owner;seal=sealStrength;return true;}
}}
