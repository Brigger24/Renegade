using UnityEngine;
using System.Collections.Generic;
namespace Renegade.Cultivation {
[RequireComponent(typeof(DomainManifestation),typeof(DomainCombatBody))]
public sealed class DomainClash:MonoBehaviour {
private static readonly HashSet<DomainClash> all=new HashSet<DomainClash>();
private DomainManifestation domain;
private DomainCombatBody body;
private float nextPulse, recoveryUntil;
public float Integrity{get;private set;}=1;
public float Pressure{get;private set;}
public float Power=>Mathf.Pow(1.7f,(int)GetComponent<CultivationProgression>().CurrentRealm-5)*(1+Mathf.Max(0,GetComponent<SeaOfMemories>()?.SeedDepth??0))*(GetComponent<CultivationInjury>()?.SoulMultiplier??1);
public float EffectMultiplier=>Mathf.Clamp01(Integrity/(1+Pressure));
private void Awake(){domain=GetComponent<DomainManifestation>();body=GetComponent<DomainCombatBody>();}
private void OnEnable()=>all.Add(this);
private void OnDisable()=>all.Remove(this);
private void Update(){if(!domain.IsManifested){Pressure=0;Integrity=Mathf.MoveTowards(Integrity,1,Time.deltaTime*.1f);return;}if(Time.time<recoveryUntil){domain.Deactivate();return;}if(Time.time<nextPulse)return;nextPulse=Time.time+.25f;Pressure=0;
foreach(var other in all){if(other==this||!other.domain.IsManifested||!body.IsHostileTo(other.body))continue;float sum=domain.Radius+other.domain.Radius;float overlap=Mathf.Clamp01(1-Vector3.Distance(transform.position,other.transform.position)/sum);Pressure+=overlap*other.Power/Mathf.Max(.01f,Power);}
Integrity=Mathf.Clamp01(Integrity+.25f*(.04f-.16f*Pressure));if(Integrity<=0){domain.Deactivate();recoveryUntil=Time.time+10;GetComponent<CultivationInjury>()?.ApplyBacklash(.08f);}
}
public float Against(Component target){var other=target.GetComponentInParent<DomainClash>();if(other==null||!other.domain.IsManifested||!body.IsHostileTo(other.body))return EffectMultiplier;return EffectMultiplier*Mathf.Clamp01(Power/Mathf.Max(.01f,other.Power));}
}}