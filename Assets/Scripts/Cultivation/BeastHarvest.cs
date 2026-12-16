using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(DomainCombatBody))]
public sealed class BeastHarvest:MonoBehaviour {
[SerializeField] private Ingredient[] drops;
private bool harvested;
public bool Harvest(CultivationInventory hunter){if(harvested||hunter==null||GetComponent<DomainCombatBody>().Health>0||GetComponent<SpiritBeast>()?.Owner!=null||Vector3.Distance(hunter.transform.position,transform.position)>3||drops==null)return false;bool any=false;foreach(var d in drops)if(hunter.Add(d.item,d.quantity))any=true;harvested=true;return any;}
}}