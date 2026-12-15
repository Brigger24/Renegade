using UnityEngine;
namespace Renegade.Cultivation {
public sealed class CultivationInjury:MonoBehaviour {
[SerializeField,Min(1)] private float injuryScale=100;
[SerializeField] private string persistentId;
public float InternalInjury {get;private set;}
public float AbsorptionMultiplier=>1-.8f*InternalInjury;
private void Awake(){if(!string.IsNullOrWhiteSpace(persistentId))InternalInjury=Mathf.Clamp01(PlayerPrefs.GetFloat("Renegade.Injury."+persistentId));}
private void Save(){if(!string.IsNullOrWhiteSpace(persistentId)){PlayerPrefs.SetFloat("Renegade.Injury."+persistentId,InternalInjury);PlayerPrefs.Save();}}
public void ReceiveAttack(float damage){
if(damage<=0||float.IsNaN(damage)||float.IsInfinity(damage))return;
foreach(var ward in FindObjectsByType<MeditationWard>(FindObjectsSortMode.None)){damage=ward.Absorb(transform.position,damage);if(damage<=0)return;}
var trial=GetComponent<MajorBreakthroughTrial>();var med=GetComponent<MeditationController>();
if(trial!=null&&trial.IsRunning){InternalInjury=Mathf.Clamp01(InternalInjury+damage/injuryScale);trial.Interrupt();Save();}
if(med!=null&&med.IsMeditating){GetComponent<SeaOfMemories>()?.Exit();med.EndMeditation();}
}
public void Recover(float amount){if(amount>0&&!float.IsInfinity(amount)){InternalInjury=Mathf.Max(0,InternalInjury-amount);Save();}}
}}
