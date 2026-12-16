using UnityEngine;
using System.Collections.Generic;
namespace Renegade.Cultivation {
public sealed class PlacedFormation:MonoBehaviour {
private static readonly HashSet<PlacedFormation> all=new HashSet<PlacedFormation>();
public FormationBlueprint Blueprint{get;private set;}
public CultivationInventory Owner{get;private set;}
public float Remaining{get;private set;}
private float fuelTime;
public bool Active=>Blueprint!=null&&Remaining>0&&fuelTime>0;
public static PlacedFormation Build(CultivationInventory owner,FormationBlueprint plan,Vector3 position){
if(owner==null||plan==null||plan.manual==null||!owner.Knows(plan.manual)||plan.fuel==null||plan.materials==null||plan.materials.Length==0||Vector3.Distance(owner.transform.position,position)>5||(int)owner.GetComponent<CultivationProgression>().CurrentRealm<(int)plan.minimumRealm)return null;
var costs=new Dictionary<CultivationContent,int>{{plan.fuel,1}};
foreach(var i in plan.materials){if(i.item==null||i.quantity<=0)return null;costs.TryGetValue(i.item,out int n);if(n>int.MaxValue-i.quantity)return null;costs[i.item]=n+i.quantity;}
foreach(var i in costs)if(owner.Count(i.Key)<i.Value)return null;
foreach(var i in costs)owner.Remove(i.Key,i.Value);
var g=new GameObject("Formation "+plan.kind);g.transform.position=position;var f=g.AddComponent<PlacedFormation>();f.Blueprint=plan;f.Owner=owner;f.Remaining=plan.capacity;f.fuelTime=plan.secondsPerFuel;return f;}
private void OnEnable()=>all.Add(this);
private void OnDisable()=>all.Remove(this);
private void Update(){fuelTime=Mathf.Max(0,fuelTime-Time.deltaTime);}
public bool Refuel(CultivationInventory owner){if(owner!=Owner||Blueprint==null||Vector3.Distance(owner.transform.position,transform.position)>5||!owner.Remove(Blueprint.fuel))return false;fuelTime+=Blueprint.secondsPerFuel;return true;}
private bool Covers(CultivationInventory owner,Vector3 p)=>Active&&Owner==owner&&Vector3.Distance(p,transform.position)<=Blueprint.radius;
public static bool Has(CultivationInventory owner,Vector3 p,FormationKind kind){foreach(var f in all)if(f.Covers(owner,p)&&f.Blueprint.kind==kind)return true;return false;}
public static float Absorb(CultivationInventory owner,Vector3 p,float damage){foreach(var f in all){if(!f.Covers(owner,p)||f.Blueprint.kind!=FormationKind.Protection)continue;float n=Mathf.Min(damage,f.Remaining);f.Remaining-=n;damage-=n;if(damage<=0)break;}return damage;}
}}