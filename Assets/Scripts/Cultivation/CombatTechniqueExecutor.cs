using UnityEngine;
using System.Collections.Generic;
namespace Renegade.Cultivation {
public enum TechniqueDelivery {Sword,Projectile,Spirit,Area}
[RequireComponent(typeof(TechniqueAndArtifactUser),typeof(DomainCombatBody))]
public sealed class CombatTechniqueExecutor:MonoBehaviour {
[System.Serializable] public class Technique {public CultivationContent content;public TechniqueDelivery delivery;public float damage=20,range=15,radius=5,speed=20;}
[SerializeField] private Technique[] techniques;
[SerializeField] private LayerMask targets=~0;
private TechniqueAndArtifactUser user;
private DomainCombatBody body;
private DomainCombatBody pending;
private void Awake(){user=GetComponent<TechniqueAndArtifactUser>();body=GetComponent<DomainCombatBody>();}
private void OnEnable(){user.TechniqueActivated+=Execute;}
private void OnDisable(){user.TechniqueActivated-=Execute;}
public bool Cast(CultivationContent content,DomainCombatBody target){var t=Find(content);if(t==null||body.Health<=0)return false;if(t.delivery!=TechniqueDelivery.Area&&(target==null||target.Health<=0||!body.IsHostileTo(target)||Vector3.Distance(transform.position,target.transform.position)>t.range))return false;pending=target;try{return user.Activate(content);}finally{pending=null;}}
private Technique Find(CultivationContent c){if(techniques!=null)foreach(var t in techniques)if(t!=null&&t.content==c)return t;return null;}
private void Execute(CultivationContent c){var t=Find(c);if(t==null)return;if(t.delivery==TechniqueDelivery.Area){var seen=new HashSet<DomainCombatBody>();foreach(var hit in Physics.OverlapSphere(transform.position,t.radius,targets)){var victim=hit.GetComponentInParent<DomainCombatBody>();if(victim!=null&&body.IsHostileTo(victim)&&seen.Add(victim))Hit(victim,t);}return;}if(pending==null)return;if(t.delivery==TechniqueDelivery.Projectile){var g=GameObject.CreatePrimitive(PrimitiveType.Sphere);g.transform.position=transform.position+Vector3.up;g.transform.localScale=Vector3.one*.25f;var col=g.GetComponent<Collider>();col.enabled=false;var p=g.AddComponent<QiProjectile>();p.Initialize(body,pending,t.damage,t.speed,t.range);return;}Hit(pending,t);}
private void Hit(DomainCombatBody victim,Technique t){if(t.delivery==TechniqueDelivery.Spirit)victim.GetComponent<CultivationInjury>()?.ApplyBacklash(Mathf.Clamp(t.damage*CultivationPower.Against(body,victim)/1000f,0,.2f));else victim.Damage(t.damage*body.AttackMultiplier*CultivationPower.Against(body,victim));}
}}
