using UnityEngine;
namespace Renegade.Cultivation {
public enum InjuryKind { Body, Meridian, Core, Soul }
[RequireComponent(typeof(CultivationProgression))]
public sealed class CultivationInjury:MonoBehaviour {
[SerializeField,Min(1)] private float injuryScale=100;
[SerializeField] private string persistentId;
[SerializeField] private bool playerInput;
[System.Serializable] private class State {public float body,meridian,core,soul;}
private State state=new State();
public float InternalInjury=>state.body;
public float MeridianDamage=>state.meridian;
public float CoreDamage=>state.core;
public float SoulDamage=>state.soul;
public float AbsorptionMultiplier=>(1-.8f*state.body)*(1-.7f*state.meridian)*(1-.5f*state.core);
public float SoulMultiplier=>1-.75f*state.soul;
public bool CanBreakthrough=>Mathf.Max(Mathf.Max(state.body,state.meridian),Mathf.Max(state.core,state.soul))<.5f;
public bool IsHealing {get;private set;}
private InjuryKind selected;
private float nextSave;
private string Key=>"Renegade.Injury.v2."+persistentId;
private void Awake(){if(string.IsNullOrWhiteSpace(persistentId))return;try{state=JsonUtility.FromJson<State>(PlayerPrefs.GetString(Key,"{}"))??new State();if(!PlayerPrefs.HasKey(Key))state.body=Mathf.Clamp01(PlayerPrefs.GetFloat("Renegade.Injury."+persistentId));}catch(System.Exception){state=new State();}}
private void Save(){if(!string.IsNullOrWhiteSpace(persistentId)){PlayerPrefs.SetString(Key,JsonUtility.ToJson(state));PlayerPrefs.Save();}}
public void ReceiveAttack(float damage){
if(damage<=0||float.IsNaN(damage)||float.IsInfinity(damage))return;
foreach(var ward in FindObjectsByType<MeditationWard>(FindObjectsSortMode.None)){damage=ward.Absorb(transform.position,damage);if(damage<=0)return;}
var trial=GetComponent<MajorBreakthroughTrial>();var med=GetComponent<MeditationController>();
if(trial!=null&&trial.IsRunning){trial.Interrupt();ApplyBacklash(damage/Mathf.Max(1,injuryScale));}
else if(med!=null&&med.IsMeditating){state.body=Mathf.Clamp01(state.body+damage/injuryScale*.2f);Save();}
IsHealing=false;
if(med!=null&&med.IsMeditating){GetComponent<SeaOfMemories>()?.Exit();med.EndMeditation();}
}
public void ApplyBacklash(float severity){
if(severity<=0||float.IsNaN(severity)||float.IsInfinity(severity))return;
var p=GetComponent<CultivationProgression>();var realm=p.CurrentRealm;
state.body=Mathf.Clamp01(state.body+severity*.5f);
state.meridian=Mathf.Clamp01(state.meridian+severity*.8f);
if((int)realm>=3)state.core=Mathf.Clamp01(state.core+severity);
if((int)realm>=4){state.soul=Mathf.Clamp01(state.soul+severity*.8f);GetComponent<SeaOfMemories>()?.DistortMemories(severity*.4f);}
p.LoseProgress(Mathf.Min(.75f,severity*.5f));
if(state.core>=1||state.soul>=1||state.meridian>=1){p.Regress();state.core=Mathf.Min(.8f,state.core);state.soul=Mathf.Min(.8f,state.soul);state.meridian=Mathf.Min(.8f,state.meridian);}
Save();}
public void Recover(float amount)=>Heal(InjuryKind.Body,amount);
public void Heal(InjuryKind kind,float amount){
if(amount<=0||float.IsNaN(amount)||float.IsInfinity(amount))return;
ApplyHealing(kind,amount);Save();}
private void ApplyHealing(InjuryKind kind,float amount){switch(kind){case InjuryKind.Body:state.body=Mathf.Max(0,state.body-amount);break;case InjuryKind.Meridian:state.meridian=Mathf.Max(0,state.meridian-amount);break;case InjuryKind.Core:state.core=Mathf.Max(0,state.core-amount);break;case InjuryKind.Soul:state.soul=Mathf.Max(0,state.soul-amount);break;}}
public bool BeginHealing(InjuryKind kind){var med=GetComponent<MeditationController>();if(med==null||!med.IsMeditating||GetComponent<MajorBreakthroughTrial>()?.IsRunning==true||GetComponent<SeaOfMemories>()?.IsInside==true)return false;selected=kind;IsHealing=true;return true;}
public void EndHealing(){IsHealing=false;Save();}
private void Update(){if(!IsHealing)return;var med=GetComponent<MeditationController>();if(med==null||!med.IsMeditating||GetComponent<SeaOfMemories>()?.IsInside==true||GetComponent<MajorBreakthroughTrial>()?.IsRunning==true){EndHealing();return;}var qi=GetComponent<QiResource>();if(qi==null||!qi.TrySpend(Time.deltaTime*1.5f)){EndHealing();return;}ApplyHealing(selected,Time.deltaTime*(.002f+.008f*med.Concentration)*((selected==InjuryKind.Soul||selected==InjuryKind.Core) ? .5f : 1f));if(Time.time>=nextSave){nextSave=Time.time+10;Save();}}
private void OnGUI(){if(!playerInput)return;var med=GetComponent<MeditationController>();if(med==null||!med.IsMeditating||GetComponent<SeaOfMemories>()?.IsInside==true)return;GUILayout.BeginArea(new Rect(Screen.width-270,Screen.height-210,260,200),GUI.skin.box);GUILayout.Label($"Body {state.body:P0} | Meridians {state.meridian:P0}");GUILayout.Label($"Core {state.core:P0} | Soul {state.soul:P0}");foreach(InjuryKind kind in System.Enum.GetValues(typeof(InjuryKind)))if(GUILayout.Button("Heal "+kind))BeginHealing(kind);if(IsHealing&&GUILayout.Button("Stop healing"))EndHealing();GUILayout.EndArea();}
private void OnDisable(){EndHealing();}
}}
