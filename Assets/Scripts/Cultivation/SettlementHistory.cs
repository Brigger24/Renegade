using System;
using UnityEngine;
namespace Renegade.Cultivation {
public sealed class SettlementHistory:MonoBehaviour {
[SerializeField] private string settlementId;
[SerializeField] private int initialPopulation=80;
[SerializeField] private GameObject village,town,city,ruins;
public int Population{get;private set;}
public int Generation{get;private set;}
private int lastGeneration=-1;
private void Update(){var clock=WorldCultivationClock.Instance;if(clock==null)return;int generation=(int)Math.Min(int.MaxValue,Math.Floor(clock.Year/25));if(generation==lastGeneration)return;lastGeneration=generation;Generation=generation;Population=Mathf.Max(0,Mathf.RoundToInt(initialPopulation*(1+generation*.15f)*(1+.7f*Mathf.Sin(generation*.31f))));if(village!=null)village.SetActive(Population>0&&Population<150);if(town!=null)town.SetActive(Population>=150&&Population<500);if(city!=null)city.SetActive(Population>=500);if(ruins!=null)ruins.SetActive(Population==0);}
public bool Observe(PersonalDao observer,string tag){
if(observer==null||string.IsNullOrWhiteSpace(settlementId)||WorldCultivationClock.Instance==null)return false;
if(tag!="birth"&&tag!="death"&&tag!="aging")return false;
var sense=observer.GetComponent<SpiritualDevelopment>();var view=observer.GetComponent<DivineSenseView>();var progress=observer.GetComponent<CultivationProgression>();
float distance=Vector3.Distance(observer.transform.position,transform.position);
if(distance>15&&(sense==null||view==null||!view.Active||progress==null||(int)progress.CurrentRealm<4||distance>sense.DivineSenseRadius))return false;
string id="settlement:"+settlementId+":"+tag;
// One spiritual reward per settlement and event category, not per generation.
return observer.WitnessSignificant(id,tag,.15f,id);}
}}
