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

Check("All cultivation levels and major transition guards",()=>{var g=new GameObject("Progression fixture");try{var p=g.AddComponent<CultivationProgression>();Expect(p.BeginCultivation(),"Start");for(int i=1;i<=15;i++){Expect(p.CondensationLevel==i,"Level "+i);p.AddProgress(p.RequiredProgress);if(i<15){Expect(!p.CompleteMajorTrial(CultivationRealm.FoundationEstablishment),"Early major transition");Expect(p.CompletePrototypeBreakthrough(),"Minor transition");}}for(int i=2;i<=7;i++){Expect(p.CompleteMajorTrial((CultivationRealm)i),"Major transition "+i);Expect(p.CurrentProgress==0,"Progress not reset");if(i<7)p.AddProgress(p.RequiredProgress);}Expect(!p.CanAttemptBreakthrough,"Ascendant must be terminal");}finally{Destroy(g);}});
Check("Injury and healing",()=>{var injury=root.AddComponent<CultivationInjury>();injury.ApplyBacklash(.7f);Expect(!injury.CanBreakthrough,"Injury gate");Expect(injury.AbsorptionMultiplier<1,"Absorption unaffected");injury.Heal(InjuryKind.Body,1);injury.Heal(InjuryKind.Meridian,1);Expect(injury.CanBreakthrough,"Healing did not restore eligibility");});
Check("Combat binding and health",()=>{var body=root.AddComponent<DomainCombatBody>();body.ApplyRestriction(5,true,true);Expect(body.IsBound&&body.MovementMultiplier==0&&!body.CanUseTechnique,"Binding or seal failed");body.Damage(20);Expect(Mathf.Approximately(body.Health,80),"Damage mismatch");body.Heal(100);Expect(body.Health==100,"Healing overflow");});
Check("Ambient Qi conservation",()=>{var g=new GameObject("Qi fixture");g.transform.position=root.transform.position;try{g.AddComponent<AmbientQiField>();float before=AmbientQiField.Sample(g.transform.position);float amount=AmbientQiField.Extract(g.transform.position,20000,0);Expect(Mathf.Approximately(amount,10000),"Reserve mismatch");Expect(AmbientQiField.Sample(g.transform.position)<before,"Field not depleted");Expect(AmbientQiField.Extract(g.transform.position,1,0)==0,"Exhausted field supplied Qi");}finally{g.SetActive(false);Destroy(g);}});
Check("Sect membership and mission guards",()=>{var g=new GameObject("Sect fixture");try{var sect=g.AddComponent<SectCommunity>();var profile=root.AddComponent<WorldCultivationProfile>();Expect(!sect.AcceptGatheringMission(profile),"Nonmember mission");Expect(sect.Recruit(profile),"Recruitment");Expect(!sect.Recruit(profile),"Duplicate recruitment");Expect(!sect.Promote(profile),"Premature promotion");Expect(sect.AcceptGatheringMission(profile),"Mission rejected");Expect(!sect.AcceptGatheringMission(profile),"Duplicate mission");Expect(!sect.AssignMentor(profile,profile),"Self mentor");}finally{Destroy(g);}});
Check("Restriction rank requirements",()=>{Expect(RestrictionMastery.Required(FormationKind.Binding)==2,"Binding rank");Expect(RestrictionMastery.Required(FormationKind.SoulSeal)==8,"Soul seal rank");Expect(RestrictionMastery.Of(other)==1,"Default rank");});
Check("Ancient restriction creation",()=>{var plan=ScriptableObject.CreateInstance<FormationBlueprint>();PlacedFormation f=null;try{Expect(PlacedFormation.Ancient(plan,root.transform.position,8,7,-1)==null,"Physical formation accepted");plan.pureQiRestriction=true;plan.autonomousRestriction=true;f=PlacedFormation.Ancient(plan,root.transform.position,8,7,-1);Expect(f!=null&&f.Active&&f.Owner==null,"Ancient restriction invalid");Expect(f.Complexity==8&&f.IsAutonomous,"Metadata mismatch");}finally{if(f!=null){f.gameObject.SetActive(false);Destroy(f.gameObject);}Destroy(plan);}});
Check("Recipe material conservation",()=>{var g=new GameObject("Craft fixture");var material=ScriptableObject.CreateInstance<CultivationContent>();var output=ScriptableObject.CreateInstance<CultivationContent>();var recipe=ScriptableObject.CreateInstance<CultivationContent>();try{var i=g.AddComponent<CultivationInventory>();recipe.kind=ContentKind.Recipe;recipe.recipeOutput=output;recipe.ingredients=new[]{new Ingredient{item=material,quantity=2},new Ingredient{item=material,quantity=3}};i.Add(recipe);Expect(i.Learn(recipe),"Learn recipe");i.Add(material,4);Expect(!i.Craft(recipe)&&i.Count(material)==4,"Failed craft consumed resources");i.Add(material);Expect(i.Craft(recipe)&&i.Count(material)==0&&i.Count(output)==1,"Craft mismatch");}finally{Destroy(g);Destroy(material);Destroy(output);Destroy(recipe);}});
Check("Pouch theft and recovery",()=>{var pouch=root.GetComponent<SpatialPouch>();var body=root.GetComponent<DomainCombatBody>();var thief=other.AddComponent<DomainCombatBody>();Expect(!pouch.Steal(dest),"Living owner theft");body.Damage(10000);Expect(pouch.Steal(dest)&&!pouch.Accessible,"Theft failed");Expect(!pouch.Loot(dest),"Seal bypass");Expect(!pouch.Recover(inv),"Recovery from living thief");thief.Damage(10000);Expect(pouch.Recover(inv)&&pouch.Accessible,"Recovery failed");});
}finally{Destroy(root);Destroy(other);running=false;}
string report=string.Join("\n",results)+"\nPassed: "+passed+" Failed: "+failed;
System.IO.File.WriteAllText(System.IO.Path.Combine(Application.persistentDataPath,"RenegadeSmokeTests.txt"),report);
if(failed>0)Debug.LogError(report);else Debug.Log(report);
yield return null;
}
}}