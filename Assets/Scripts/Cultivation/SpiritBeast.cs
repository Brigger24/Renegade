using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(CharacterController),typeof(DomainCombatBody))]
public sealed class SpiritBeast:MonoBehaviour {
[SerializeField] private int requiredRealm=2;
[SerializeField] private float trust;
public Transform Owner{get;private set;}
public bool Feed(CultivationInventory inventory,CultivationContent food){if(inventory==null||food==null||food.kind!=ContentKind.Herb||!inventory.Remove(food))return false;trust=Mathf.Clamp01(trust+.1f);return true;}
public bool Bond(CultivationProgression owner){if(owner==null||Owner!=null||trust<1||(int)owner.CurrentRealm<requiredRealm)return false;Owner=owner.transform;return true;}
private void Update(){if(Owner==null||GetComponent<DomainCombatBody>().Health<=0)return;Vector3 d=Owner.position-transform.position;d.y=0;if(d.magnitude>3)GetComponent<CharacterController>().Move(d.normalized*4*Time.deltaTime);}
}}