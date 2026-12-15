using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(CultivationProgression))]
public sealed class SpiritualDevelopment:MonoBehaviour {
private readonly Dictionary<CultivationContent,float> mastery=new Dictionary<CultivationContent,float>();
private readonly Dictionary<CultivationContent,int> refinement=new Dictionary<CultivationContent,int>();
public float AgeYears {get;private set;}=18;
public int AncientGodStars {get;private set;}
public float AncientGodEnergy {get;private set;}
public float DivineSenseRadius=>(5f+10f*(int)GetComponent<CultivationProgression>().CurrentRealm)*(GetComponent<CultivationInjury>()?.SoulMultiplier ?? 1f);
public float Mastery(CultivationContent item)=>item!=null && mastery.TryGetValue(item,out float v)?v:0;
public void RecordTechniqueUse(CultivationContent item){if(item!=null && item.kind==ContentKind.CombatTechnique)mastery[item]=Mathf.Clamp01(Mastery(item)+.01f);}
public int Refinement(CultivationContent item)=>item!=null && refinement.TryGetValue(item,out int n)?n:0;
public bool Refine(CultivationContent artifact,CultivationContent material){
var inv=GetComponent<CultivationInventory>();
if(inv==null || artifact==null || artifact.kind!=ContentKind.Artifact || inv.Count(artifact)<1 || material==null || material.kind!=ContentKind.Material || Refinement(artifact)>=10 || !inv.Remove(material))return false;
refinement[artifact]=Refinement(artifact)+1;return true;
}
public void AdvanceYears(float years){if(years>0 && !float.IsInfinity(years))AgeYears+=years;}
public void AbsorbAncientGodEnergy(float amount){if(amount>0 && !float.IsInfinity(amount))AncientGodEnergy+=amount;}
public bool FormPrototypeStar(){if(AncientGodStars>=9)return false;float cost=1000f*Mathf.Pow(10,AncientGodStars);if(AncientGodEnergy<cost)return false;AncientGodEnergy-=cost;AncientGodStars++;return true;}
private void OnEnable(){var user=GetComponent<TechniqueAndArtifactUser>();if(user!=null)user.TechniqueActivated+=RecordTechniqueUse;}
private void OnDisable(){var user=GetComponent<TechniqueAndArtifactUser>();if(user!=null)user.TechniqueActivated-=RecordTechniqueUse;}
}}
