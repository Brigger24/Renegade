using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
public sealed class RenegadeSmokeTests:MonoBehaviour {
[SerializeField] private bool runOnStart;
private readonly List<string> results=new List<string>();
private int passed,failed;
private bool running;
private IEnumerator Start(){if(runOnStart)yield return Run();}
[ContextMenu("Run smoke tests")]
public void RunFromInspector(){if(Application.isPlaying&&!running)StartCoroutine(Run());}
private void Check(string name,Action test){try{test();passed++;results.Add("PASS "+name);}catch(Exception e){failed++;results.Add("FAIL "+name+": "+e.Message);}}
private static void Expect(bool condition,string message){if(!condition)throw new Exception(message);}
public IEnumerator Run(){if(running)yield break;running=true;passed=failed=0;results.Clear();
var root=new GameObject("Isolated smoke test actor");var other=new GameObject("Isolated smoke test recipient");
root.transform.position=new Vector3(0,100000,0);other.transform.position=root.transform.position+Vector3.right;
try{
var qi=root.AddComponent<QiResource>();var progression=root.AddComponent<CultivationProgression>();var inv=root.AddComponent<CultivationInventory>();var dest=other.AddComponent<CultivationInventory>();
Check("Qi capacity",()=>{qi.SetMaximum(100,true);qi.Restore(50);Expect(qi.CurrentQi==100,"Overflow");});
Check("Qi spending",()=>{Expect(qi.TrySpend(25),"Spend rejected");Expect(qi.CurrentQi==75,"Incorrect balance");Expect(!qi.TrySpend(76),"Overspend accepted");Expect(!qi.TrySpend(-1),"Negative spend accepted");});
Check("Cultivation start",()=>{Expect(progression.BeginCultivation(),"Cannot start");Expect(progression.CurrentRealm==CultivationRealm.QiCondensation,"Wrong realm");});
Check("Breakthrough threshold",()=>{Expect(!progression.CompletePrototypeBreakthrough(),"Premature breakthrough");progression.AddProgress(progression.RequiredProgress);Expect(progression.CompletePrototypeBreakthrough(),"Breakthrough rejected");Expect(progression.CondensationLevel==2,"Wrong level");});
Check("Inventory transfer",()=>{var item=ScriptableObject.CreateInstance<CultivationContent>();try{Expect(inv.Add(item,5),"Add failed");Expect(!inv.Remove(item,6),"Overdraw");inv.TransferAllTo(dest);Expect(inv.Count(item)==0&&dest.Count(item)==5,"Transfer mismatch");}finally{Destroy(item);}});
Check("Pouch capacity",()=>{var pouch=root.AddComponent<SpatialPouch>();var item=ScriptableObject.CreateInstance<CultivationContent>();try{Expect(!inv.Add(item,pouch.Capacity+1),"Capacity exceeded");Expect(inv.Add(item,1),"Valid addition rejected");inv.Remove(item);}finally{Destroy(item);}});
Check("Domain catalog",()=>{var ids=new HashSet<string>();foreach(var entry in DomainCatalog.All){Expect(ids.Add(entry.Id),"Duplicate domain");Expect(DomainCombat.TryEffect(entry.Id,out _),"Missing combat effect: "+entry.Id);}Expect(ids.Count==35,"Unexpected catalog size");});
Check("Domain activation gate",()=>{var domain=root.AddComponent<DomainManifestation>();Expect(!domain.Activate(),"Unqualified domain activation");});
}finally{Destroy(root);Destroy(other);running=false;}
string report=string.Join("\n",results)+"\nPassed: "+passed+" Failed: "+failed;
System.IO.File.WriteAllText(System.IO.Path.Combine(Application.persistentDataPath,"RenegadeSmokeTests.txt"),report);
if(failed>0)Debug.LogError(report);else Debug.Log(report);
yield return null;
}
}}