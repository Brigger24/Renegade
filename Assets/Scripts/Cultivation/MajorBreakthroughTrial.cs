using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(CultivationProgression))]
public sealed class MajorBreakthroughTrial:MonoBehaviour {
[SerializeField] private bool coldCoreMethod;
[SerializeField] private CultivationContent celestialEnergy;
private CultivationProgression progression;
private string[] stages;
private int index;
private float stability;
private float energy;
private bool running;
public bool IsRunning=>running;
public void Interrupt(){running=false;}
private CultivationRealm source;
private void Awake(){progression=GetComponent<CultivationProgression>();}
private string[] Stages(CultivationRealm realm){
switch(realm){
case CultivationRealm.FoundationEstablishment:return coldCoreMethod?new[]{"Condense cold core one","Condense cold core two","Condense cold core three","Fuse first pair","Fuse final core","Stabilize core"}:new[]{"Compress Qi","Condense core","Stabilize core"};
case CultivationRealm.CoreFormation:return new[]{"Prepare core","Break core","Contain released energy","Shape Nascent Soul","Stabilize soul"};
case CultivationRealm.NascentSoul:return new[]{"Contemplate domain","Integrate spiritual sense","Unite domain and soul"};
case CultivationRealm.SoulFormation:return new[]{"Absorb celestial energy","Transform body","Materialize Origin Soul"};
case CultivationRealm.SoulTransformation:return new[]{"Integrate domain","Stabilize transformed soul","Complete Ascendant trial"};
default:return null;
}}
public bool Begin(){
if(running || GetComponent<CultivationInjury>()?.IsHealing==true || !progression.CanAttemptBreakthrough)return false;
if((int)progression.CurrentRealm>=2&&progression.Stage!=CultivationStage.Peak)return progression.CompletePrototypeBreakthrough();
source=progression.CurrentRealm; stages=Stages(source); if(stages==null)return false;
var sea=GetComponent<SeaOfMemories>();
if(source==CultivationRealm.CoreFormation && (sea==null || !sea.HasTheory))return false;
if(sea!=null && sea.IsInside)sea.Exit();
var domain=GetComponent<DomainInsight>();
if((int)source>=4 && (domain==null || domain.ActiveDomain==null))return false;
if(source==CultivationRealm.SoulFormation){
var inv=GetComponent<CultivationInventory>();
if(inv==null || celestialEnergy==null || !inv.Remove(celestialEnergy))return false;
}
index=0;energy=0;stability=.75f;running=true;return true;
}
private void Update(){
if(!running)return;
if(GameInput.GetKeyDown(KeyCode.Escape)){running=false;return;}
if(progression.CurrentRealm!=source){running=false;return;}
stability=Mathf.Clamp01(stability-Time.deltaTime*.035f);
if(stability<=0){running=false;GetComponent<CultivationInjury>()?.ApplyBacklash(.35f);}
}
private void OnGUI(){
var med=GetComponent<MeditationController>();
if(!running){
if((int)progression.CurrentRealm>=2 && progression.CanAttemptBreakthrough && (med==null || !med.IsMeditating || GetComponent<SeaOfMemories>()?.IsInside==true))
if(GUI.Button(new Rect(20,140,260,35),progression.Stage==CultivationStage.Peak?"Attempt major breakthrough":"Advance cultivation stage"))Begin();
return;
}
float x=Screen.width/2f-180,y=Screen.height/2f-100;
GUI.Box(new Rect(x,y,360,200),stages[index]);
GUI.Label(new Rect(x+15,y+35,330,25),$"Energy {energy:P0} | Stability {stability:P0}");
if(GUI.Button(new Rect(x+15,y+70,155,35),"Channel energy")){energy=Mathf.Clamp01(energy+.2f);stability=Mathf.Clamp01(stability-.12f);}
if(GUI.Button(new Rect(x+190,y+70,155,35),"Stabilize"))stability=Mathf.Clamp01(stability+.2f);
if(energy>=1 && stability>=.65f && GUI.Button(new Rect(x+15,y+120,330,35),"Complete stage")){
index++;energy=0;
if(index>=stages.Length){running=false;if(progression.CompleteMajorTrial((CultivationRealm)((int)source+1)) && source==CultivationRealm.CoreFormation){var sea=GetComponent<SeaOfMemories>();if(sea!=null)GetComponent<NascentSoulProfile>()?.Form(sea.Theory,sea.Interpretation);}}
}
}
}}
