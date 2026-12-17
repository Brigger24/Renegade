using UnityEngine;
using System.Collections.Generic;
namespace Renegade.Cultivation {
public sealed class PlacedFormation:MonoBehaviour {
private static readonly HashSet<PlacedFormation> all=new HashSet<PlacedFormation>();
public FormationBlueprint Blueprint{get;private set;}
public CultivationInventory Owner{get;private set;}
public float Remaining{get;private set;}
private float fuelTime;
private int creatorRank=1;
private int creatorRealm,creatorFaction;
private double bornYear;
public double Age=>System.Math.Max(0,(WorldCultivationClock.Instance?.Year??bornYear)-bornYear);
public float Stability=>Mathf.Max(.25f,1f-(float)(Age/(10000d*creatorRank)));
public bool IsAutonomous=>Autonomous;
public bool IsDisarmed=>disabledByAnalysis;
public int CreatorRealm=>creatorRealm;
public int CreatorFaction=>creatorFaction;
public event System.Action OwnershipChanged;
public void RestoreState(CultivationInventory owner,float energy,double birth,bool disabled){Owner=owner;Remaining=Mathf.Clamp(energy,0,MaxEnergy);bornYear=birth;disabledByAnalysis=disabled;}
internal bool TakeControl(RestrictionAnalysis session,CultivationInventory actor){if(!Autonomous||session==null||actor==null||session.gameObject!=actor.gameObject||!session.IsSolved(this)||!CanAnalyze(actor))return false;Owner=actor;creatorFaction=actor.GetComponent<DomainCombatBody>()?.Faction??0;actor.GetComponent<RestrictionMastery>()?.RewardAnalysis(Blueprint.kind,creatorRank);OwnershipChanged?.Invoke();return true;}

private bool disabledByAnalysis;
public event System.Action AnalysisCompleted;
private bool Autonomous=>Blueprint!=null&&Blueprint.pureQiRestriction&&Blueprint.autonomousRestriction;
private float MaxEnergy=>Blueprint.capacity*(1+.1f*(creatorRank-1));
public static PlacedFormation Ancient(FormationBlueprint plan,Vector3 position,int rank,int realm,int faction){
if(plan==null||!plan.pureQiRestriction||!plan.autonomousRestriction)return null;
var g=new GameObject("Ancient restriction "+plan.kind);g.transform.position=position;var f=g.AddComponent<PlacedFormation>();g.AddComponent<RestrictionVisual>();f.Blueprint=plan;f.bornYear=WorldCultivationClock.Instance?.Year??0;f.creatorRank=Mathf.Clamp(rank,1,8);f.creatorRealm=Mathf.Clamp(realm,0,7);f.creatorFaction=faction;f.Remaining=f.MaxEnergy;f.fuelTime=float.PositiveInfinity;return f;}
private readonly Dictionary<EntityId,float> safeUntil=new Dictionary<EntityId,float>();
internal bool OpenPassage(RestrictionAnalysis session,CultivationInventory actor){if(actor==null||session==null||session.gameObject!=actor.gameObject||!session.IsSolved(this)||!CanAnalyze(actor))return false;safeUntil[actor.gameObject.GetEntityId()]=Time.time+30;return true;}
private bool Hostile(DomainCombatBody target)=>target!=null&&(!safeUntil.TryGetValue(target.gameObject.GetEntityId(),out float until)||Time.time>=until)&&(Owner!=null?Owner.GetComponent<DomainCombatBody>()?.IsHostileTo(target)==true:Autonomous&&target.Faction!=creatorFaction);

private bool triggered;
private readonly HashSet<EntityId> discovered=new HashSet<EntityId>();
public bool Hidden=>Blueprint!=null&&Blueprint.kind!=FormationKind.Concealment&&Has(Owner,transform.position,FormationKind.Concealment)&&!triggered;
public bool CanDetect(Component observer,bool divineSense){
if(observer==null||!Active)return false;
if(Owner!=null&&observer.GetComponent<CultivationInventory>()==Owner)return true;
float distance=Vector3.Distance(observer.transform.position,transform.position);
if(distance>(divineSense?(observer.GetComponent<SpiritualDevelopment>()?.DivineSenseRadius??12):Blueprint.radius+3))return false;
if(Owner==null&&!Autonomous)return false;
if(!Hidden||discovered.Contains(observer.gameObject.GetEntityId()))return true;
if(!divineSense)return false;
int realm=(int)(observer.GetComponent<CultivationProgression>()?.CurrentRealm??CultivationRealm.Mortal);
int ownerRealm=Autonomous?creatorRealm:(int)(Owner.GetComponent<CultivationProgression>()?.CurrentRealm??CultivationRealm.Mortal);
return RestrictionMastery.Of(observer)+realm>=creatorRank+ownerRealm+2;
}
public static IEnumerable<PlacedFormation> Detected(Component observer,bool divineSense){foreach(var f in all)if(f.CanDetect(observer,divineSense))yield return f;}
public static bool ThreatAhead(DomainCombatBody observer,Vector3 position){foreach(var f in all){if(!f.Active||!f.Hostile(observer)||!f.Offensive||!f.CanDetect(observer,true))continue;if(Vector3.Distance(position,f.transform.position)<=f.Blueprint.radius+.5f)return true;}return false;}
private bool Offensive=>Blueprint!=null&&(Blueprint.kind==FormationKind.Binding||Blueprint.kind==FormationKind.SwordArray||Blueprint.kind==FormationKind.LightningTrap||Blueprint.kind==FormationKind.FlameArray||Blueprint.kind==FormationKind.SoulSeal);
public int Complexity=>creatorRank;
internal bool FinishAnalysis(RestrictionAnalysis session,CultivationInventory actor){if(session==null||session.gameObject!=actor.gameObject||!session.IsSolved(this)||!CanAnalyze(actor))return false;Remaining=0;disabledByAnalysis=true;AnalysisCompleted?.Invoke();actor.GetComponent<RestrictionMastery>()?.RewardAnalysis(Blueprint.kind,creatorRank);return true;}
public bool CanAnalyze(CultivationInventory actor)=>actor!=null&&actor!=Owner&&Active&&Vector3.Distance(actor.transform.position,transform.position)<=Blueprint.radius+3&&CanDetect(actor,true);
public bool Disarm(CultivationInventory actor)=>actor!=null&&actor.GetComponent<RestrictionAnalysis>()?.Begin(this)==true;

public bool Active=>Blueprint!=null&&!disabledByAnalysis&&Remaining>0&&fuelTime>0;
public static PlacedFormation Build(CultivationInventory owner,FormationBlueprint plan,Vector3 position){
if(owner==null||plan==null||(!(plan.manual!=null&&owner.Knows(plan.manual))&&!(plan.pureQiRestriction&&owner.GetComponent<RestrictionKnowledge>()?.Knows(plan)==true))||Vector3.Distance(owner.transform.position,position)>(plan.pureQiRestriction?plan.castRange:5)||(int)owner.GetComponent<CultivationProgression>().CurrentRealm<(int)plan.minimumRealm)return null;
int rank=RestrictionMastery.Of(owner);
if(plan.pureQiRestriction&&plan.autonomousRestriction&&rank<4)return null;
if(rank<RestrictionMastery.Required(plan.kind))return null;
int overlapping=0;foreach(var existing in all)if(existing.Active&&existing.Owner==owner&&Vector3.Distance(existing.transform.position,position)<existing.Blueprint.radius+plan.radius)overlapping++;
if(overlapping>=(rank>=7?8:rank>=4?4:1))return null;
if(plan.pureQiRestriction){var qi=owner.GetComponent<QiResource>();if(qi==null||!qi.TrySpend(Mathf.Max(1,plan.autonomousRestriction?plan.autonomousCreationQi:plan.creationQi)))return null;}else{
if(plan.fuel==null||plan.materials==null||plan.materials.Length==0)return null;
var costs=new Dictionary<CultivationContent,int>{{plan.fuel,1}};
foreach(var i in plan.materials){if(i.item==null||i.quantity<=0)return null;costs.TryGetValue(i.item,out int n);if(n>int.MaxValue-i.quantity)return null;costs[i.item]=n+i.quantity;}
foreach(var i in costs)if(owner.Count(i.Key)<i.Value)return null;
foreach(var i in costs)owner.Remove(i.Key,i.Value);}
var g=new GameObject((plan.pureQiRestriction?"Restriction ":"Formation ")+plan.kind);g.transform.position=position;var f=g.AddComponent<PlacedFormation>();g.AddComponent<RestrictionVisual>();f.Blueprint=plan;f.Owner=owner;f.creatorRank=rank;f.creatorRealm=(int)owner.GetComponent<CultivationProgression>().CurrentRealm;f.creatorFaction=owner.GetComponent<DomainCombatBody>()?.Faction??0;f.Remaining=plan.capacity*(1+.1f*(rank-1));f.fuelTime=plan.pureQiRestriction?float.PositiveInfinity:plan.secondsPerFuel;owner.GetComponent<RestrictionMastery>()?.Practice(plan.kind,20);if(f.Autonomous)owner.GetComponent<RestrictionArchive>()?.Track(f);return f;}
private void OnEnable()=>all.Add(this);
private void OnDisable()=>all.Remove(this);
private float nextPulse;
private void Update(){if(Autonomous&&!disabledByAnalysis){float demand=Mathf.Min(Mathf.Max(0,MaxEnergy-Remaining),Blueprint.ambientRechargeRate*Stability*Time.deltaTime);if(demand>0)Remaining+=AmbientQiField.Extract(transform.position,demand,Time.deltaTime);}if(Active&&Blueprint.pureQiRestriction&&!Autonomous){var qi=Owner==null?null:Owner.GetComponent<QiResource>();if(qi==null||!qi.TrySpend(Mathf.Max(.1f,Blueprint.upkeepQiPerSecond)*Time.deltaTime)){Remaining=0;Destroy(gameObject);return;}}fuelTime=Mathf.Max(0,fuelTime-Time.deltaTime);if(!Active||(!Autonomous&&Owner==null)||Time.time<nextPulse)return;
var kind=Blueprint.kind;if(kind!=FormationKind.Binding&&kind!=FormationKind.SwordArray&&kind!=FormationKind.LightningTrap&&kind!=FormationKind.FlameArray&&kind!=FormationKind.SoulSeal)return;
var source=Owner==null?null:Owner.GetComponent<DomainCombatBody>();if(source==null&&!Autonomous)return;
nextPulse=Time.time+Mathf.Max(.2f,Blueprint.pulseInterval);
var seen=new HashSet<DomainCombatBody>();
foreach(var hit in Physics.OverlapSphere(transform.position,Blueprint.radius,Blueprint.targets)){
var target=hit.GetComponentInParent<DomainCombatBody>();if(target==null||target.Health<=0||!Hostile(target)||!seen.Add(target))continue;
float cost=Mathf.Max(.1f,Blueprint.energyPerTarget);if(Remaining<cost)break;
Remaining-=cost;triggered=true;discovered.Add(target.gameObject.GetEntityId());if(Owner!=null)Owner.GetComponent<RestrictionMastery>()?.Practice(kind,25);
int ownerRealm=Autonomous?creatorRealm:(int)Owner.GetComponent<CultivationProgression>().CurrentRealm;
var targetProgress=target.GetComponent<CultivationProgression>();int targetRealm=targetProgress==null?0:(int)targetProgress.CurrentRealm;
float resistance=Mathf.Pow(.5f,Mathf.Max(0,targetRealm-ownerRealm));
float strength=Mathf.Max(1,Blueprint.power)*resistance*(1+.1f*(creatorRank-1))*Stability;
float duration=Mathf.Max(.2f,Blueprint.pulseInterval)*1.1f*resistance;
switch(kind){
case FormationKind.Binding:target.ApplyRestriction(duration,resistance>=.5f,true);break;
case FormationKind.SoulSeal:target.ApplyRestriction(duration,false,true);target.GetComponent<CultivationInjury>()?.ApplyBacklash(.015f*resistance);break;
case FormationKind.SwordArray:target.Damage(strength);break;
case FormationKind.LightningTrap:target.Damage(strength);target.ApplyRestriction(duration*.4f,resistance>=.5f,false);break;
case FormationKind.FlameArray:target.Damage(strength*.75f);if(source!=null)target.ReceiveDomainEffect(DomainEffect.Burn,strength*.1f,duration,source.gameObject);else target.Damage(strength*.2f);break;
}
}}
public bool Refuel(CultivationInventory owner){if(owner==null||owner!=Owner||Blueprint==null||Blueprint.pureQiRestriction||Vector3.Distance(owner.transform.position,transform.position)>5||!owner.Remove(Blueprint.fuel))return false;fuelTime+=Blueprint.secondsPerFuel;return true;}
private bool Covers(CultivationInventory owner,Vector3 p)=>Active&&owner!=null&&Owner==owner&&Vector3.Distance(p,transform.position)<=Blueprint.radius;
public static bool Has(CultivationInventory owner,Vector3 p,FormationKind kind){foreach(var f in all)if(f.Covers(owner,p)&&f.Blueprint.kind==kind)return true;return false;}
public static float Absorb(CultivationInventory owner,Vector3 p,float damage){foreach(var f in all){if(!f.Covers(owner,p)||f.Blueprint.kind!=FormationKind.Protection)continue;float n=Mathf.Min(damage,f.Remaining);f.Remaining-=n;damage-=n;if(damage<=0)break;}return damage;}
}}