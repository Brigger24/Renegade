using System;
using UnityEngine;
namespace Renegade.Cultivation {
public enum DomainEffect {Decay,Retribution,Slow,Confusion,Suppression,Bleed,Pressure,Resolve,Barrier,MentalGuard,Burn,Shock,Freeze,Recovery,Haste,Armor,Radiance,Regrowth,Pierce,SoulDrain,BloodDrain,Sleep,Fear,Fracture,Repair,Displace,Endurance,Equalize,Cleanse,Foresight,Forget,PainPower,Silence,Renewal,Wither}
public interface IDomainCombatReceiver { void ReceiveDomainEffect(DomainEffect effect,float strength,float duration,GameObject caster); }
[RequireComponent(typeof(DomainManifestation),typeof(DomainClash))]
public sealed class DomainCombat:MonoBehaviour {
[SerializeField] private LayerMask targets;
[SerializeField] private bool playerInput;
private ParticleSystem aura;
private float nextPulse;
private DomainManifestation manifestation;
public static bool TryEffect(string id,out DomainEffect effect){
switch(id){case "life_death":effect=DomainEffect.Decay;return true;
case "cause_effect":effect=DomainEffect.Retribution;return true;
case "time":effect=DomainEffect.Slow;return true;
case "truth_illusion":effect=DomainEffect.Confusion;return true;
case "nothingness":effect=DomainEffect.Suppression;return true;
case "slaughter":effect=DomainEffect.Bleed;return true;
case "sovereignty":effect=DomainEffect.Pressure;return true;
case "defiance":effect=DomainEffect.Resolve;return true;
case "protection":effect=DomainEffect.Barrier;return true;
case "solitude":effect=DomainEffect.MentalGuard;return true;
case "fire":effect=DomainEffect.Burn;return true;
case "lightning":effect=DomainEffect.Shock;return true;
case "ice":effect=DomainEffect.Freeze;return true;
case "water":effect=DomainEffect.Recovery;return true;
case "wind":effect=DomainEffect.Haste;return true;
case "earth":effect=DomainEffect.Armor;return true;
case "stars":effect=DomainEffect.Radiance;return true;
case "nature":effect=DomainEffect.Regrowth;return true;
case "sword":effect=DomainEffect.Pierce;return true;
case "soul":effect=DomainEffect.SoulDrain;return true;
case "blood":effect=DomainEffect.BloodDrain;return true;
case "dreams":effect=DomainEffect.Sleep;return true;
case "fear":effect=DomainEffect.Fear;return true;
case "destruction":effect=DomainEffect.Fracture;return true;
case "creation":effect=DomainEffect.Repair;return true;
case "space":effect=DomainEffect.Displace;return true;
case "eternity":effect=DomainEffect.Endurance;return true;
case "balance":effect=DomainEffect.Equalize;return true;
case "freedom":effect=DomainEffect.Cleanse;return true;
case "destiny":effect=DomainEffect.Foresight;return true;
case "forgetting":effect=DomainEffect.Forget;return true;
case "suffering":effect=DomainEffect.PainPower;return true;
case "silence":effect=DomainEffect.Silence;return true;
case "reincarnation":effect=DomainEffect.Renewal;return true;
case "passing":effect=DomainEffect.Wither;return true;
default:effect=default;return false;}}
private void Awake(){manifestation=GetComponent<DomainManifestation>();if(GetComponent<DomainClash>()==null)gameObject.AddComponent<DomainClash>();if(GetComponent<DomainWorldVisual>()==null)gameObject.AddComponent<DomainWorldVisual>();}
private void Update(){
if(playerInput&&GameInput.GetKeyDown(KeyCode.G)){if(manifestation.IsManifested)manifestation.Deactivate();else manifestation.Activate();}
if(!manifestation.IsManifested){if(aura!=null&&aura.isPlaying)aura.Stop();return;}
var domain=GetComponent<DomainInsight>().ActiveDomain;
if(domain==null||!TryEffect(domain.id,out var effect))return;
DaoInterpretationEffects.Resolve(domain.id,GetComponent<PersonalDao>()?.Interpretation,out effect);
if(aura==null){var go=new GameObject("Domain aura");go.transform.SetParent(transform,false);aura=go.AddComponent<ParticleSystem>();}
var main=aura.main;main.startColor=Color.HSVToRGB((int)effect/35f,.8f,1f);main.startLifetime=1.5f;main.startSpeed=1;main.startSize=.2f;main.maxParticles=300;
var shape=aura.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=manifestation.Radius;
var emission=aura.emission;emission.rateOverTime=60;
DomainVisualProfile.Apply(aura,domain.id,effect,manifestation.Radius);
if(!aura.isPlaying)aura.Play();
if(Time.time<nextPulse)return;nextPulse=Time.time+1;
var seen=new System.Collections.Generic.HashSet<IDomainCombatReceiver>();
foreach(var hit in Physics.OverlapSphere(transform.position,GetComponent<DomainClash>().TerritoryRadius,targets)){
foreach(var component in hit.GetComponentsInParent<MonoBehaviour>()){
if((DomainClash.DominantAt(component.transform.position)==null||DomainClash.DominantAt(component.transform.position)==GetComponent<DomainClash>())&&component is IDomainCombatReceiver receiver&&seen.Add(receiver)&&component.transform.root!=transform.root)receiver.ReceiveDomainEffect(effect,(1+(GetComponent<SeaOfMemories>()?.SeedDepth??0)*.5f)*GetComponent<DomainClash>().Against(component),2,gameObject);
}}
}
private void OnDisable(){if(aura!=null)aura.Stop();}
}}
