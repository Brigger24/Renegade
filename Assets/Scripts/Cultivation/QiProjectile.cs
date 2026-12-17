using UnityEngine;
namespace Renegade.Cultivation {
public sealed class QiProjectile:MonoBehaviour {
private DomainCombatBody source,target;private float damage,speed,remaining;
public void Initialize(DomainCombatBody s,DomainCombatBody t,float d,float v,float range){source=s;target=t;damage=d;speed=Mathf.Max(1,v);remaining=Mathf.Max(0,range);}
private void Update(){if(source==null||target==null||target.Health<=0||remaining<=0){Destroy(gameObject);return;}Vector3 delta=target.transform.position+Vector3.up-transform.position;float step=Mathf.Min(remaining,speed*Time.deltaTime);if(delta.magnitude<=step){if(source.IsHostileTo(target))target.Damage(damage*source.AttackMultiplier*CultivationPower.Against(source,target));Destroy(gameObject);return;}transform.position+=delta.normalized*step;remaining-=step;}
}}
