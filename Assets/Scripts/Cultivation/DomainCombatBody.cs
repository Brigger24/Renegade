using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
public sealed class DomainCombatBody:MonoBehaviour,IDomainCombatReceiver {
[SerializeField] private int faction;
public int Faction=>faction;
[SerializeField,Min(1)] private float maximumHealth=100;
public float Health{get;private set;}
private class Status {public float strength,end;}
private readonly Dictionary<DomainEffect,Status> statuses=new Dictionary<DomainEffect,Status>();
public bool Has(DomainEffect e)=>statuses.TryGetValue(e,out var s)&&s.end>Time.time;
private float Power(DomainEffect e)=>Has(e)?statuses[e].strength:0;
private float boundUntil,sealedUntil;
public bool IsBound=>Time.time<boundUntil;
public bool IsHostileTo(DomainCombatBody other)=>other!=null&&other!=this&&other.faction!=faction;
public void ApplyRestriction(float duration,bool bind,bool seal){if(Health<=0||duration<=0)return;if(bind)boundUntil=Mathf.Max(boundUntil,Time.time+duration);if(seal)sealedUntil=Mathf.Max(sealedUntil,Time.time+duration);}
public float MovementMultiplier=>IsBound||Has(DomainEffect.Freeze)||Has(DomainEffect.Sleep)?0:Mathf.Clamp(1+.2f*Power(DomainEffect.Haste)-.2f*Power(DomainEffect.Slow)-.1f*Power(DomainEffect.Fear),.15f,2);
public bool CanUseTechnique=>Time.time>=sealedUntil&&!Has(DomainEffect.Silence)&&!Has(DomainEffect.Suppression)&&!Has(DomainEffect.Sleep);
public float AttackMultiplier=>Mathf.Max(.1f,1+.2f*Power(DomainEffect.Resolve)+.2f*Power(DomainEffect.PainPower)-.15f*Power(DomainEffect.Pressure));
private void Awake(){Health=maximumHealth;}
public void Damage(float amount){if(amount<=0||float.IsNaN(amount)||Health<=0)return;float actual=amount/(1+.3f*(Power(DomainEffect.Armor)+Power(DomainEffect.Barrier)+Power(DomainEffect.Endurance)));actual=PlacedFormation.Absorb(GetComponent<CultivationInventory>(),transform.position,actual);if(actual<=0)return;Health=Mathf.Max(0,Health-actual);GetComponent<CultivationInjury>()?.ReceiveAttack(actual);}
public void Heal(float amount){if(Health>0&&amount>0)Health=Mathf.Min(maximumHealth,Health+amount);}
public void ReceiveDomainEffect(DomainEffect effect,float strength,float duration,GameObject caster){
if(Health<=0||caster==null||strength<=0||duration<=0)return;
var source=caster.GetComponentInParent<DomainCombatBody>();if(source==null)return;
bool ally=source.faction==faction;if(ally!=DaoInterpretationEffects.Beneficial(effect))return;
switch(effect){
case DomainEffect.Cleanse:foreach(var key in new List<DomainEffect>(statuses.Keys))if(!DaoInterpretationEffects.Beneficial(key))statuses.Remove(key);return;
case DomainEffect.Recovery:case DomainEffect.Regrowth:case DomainEffect.Repair:case DomainEffect.Renewal:Heal(strength*3);break;
case DomainEffect.Burn:case DomainEffect.Bleed:case DomainEffect.Decay:case DomainEffect.Wither:case DomainEffect.Pierce:case DomainEffect.Shock:case DomainEffect.Fracture:case DomainEffect.Radiance:case DomainEffect.Retribution:Damage(strength*2);break;
case DomainEffect.BloodDrain:Damage(strength*2);source.Heal(strength);break;
case DomainEffect.SoulDrain:GetComponent<CultivationInjury>()?.ApplyBacklash(strength*.01f);break;
case DomainEffect.Equalize:Damage(Mathf.Max(0,Health/maximumHealth-source.Health/source.maximumHealth)*strength*5);break;
case DomainEffect.Displace:var motor=GetComponent<CharacterController>();if(motor!=null)motor.Move((transform.position-caster.transform.position).normalized*strength);break;
}
statuses[effect]=new Status{strength=strength,end=Time.time+duration};
}
}}
