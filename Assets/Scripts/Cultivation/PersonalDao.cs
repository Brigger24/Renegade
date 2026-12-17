using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(DomainInsight),typeof(CultivationProgression))]
public sealed class PersonalDao:MonoBehaviour {
private readonly HashSet<string> events=new HashSet<string>();
private readonly Dictionary<string,float> affinity=new Dictionary<string,float>();
[System.Serializable] public class SaveData {public string interpretation;public List<string> events=new List<string>();public List<string> keys=new List<string>();public List<float> values=new List<float>();}
public SaveData Capture(){var s=new SaveData();s.interpretation=Interpretation;s.events.AddRange(events);foreach(var a in affinity){s.keys.Add(a.Key);s.values.Add(a.Value);}return s;}
public void Restore(SaveData s){if(s==null)return;Interpretation=s.interpretation;events.Clear();affinity.Clear();foreach(var id in s.events)events.Add(id);for(int i=0;i<System.Math.Min(s.keys.Count,s.values.Count);i++)affinity[s.keys[i]]=s.values[i];}
public string Interpretation {get;private set;}
public string ActiveDao=>DomainCatalog.Dao(GetComponent<DomainInsight>().ActiveDomain?.id);
public string PotentialEssence=>DomainCatalog.Essence(GetComponent<DomainInsight>().ActiveDomain?.id);
public bool Witness(string eventId,string experience,float weight){return WitnessInternal(eventId,experience,weight,null);}
internal bool WitnessSignificant(string eventId,string experience,float weight,string stableSource){return WitnessInternal(eventId,experience,weight,stableSource);}
private bool WitnessInternal(string eventId,string experience,float weight,string stableSource){
if(string.IsNullOrWhiteSpace(eventId)||string.IsNullOrWhiteSpace(experience)||weight<=0||float.IsNaN(weight)||float.IsInfinity(weight)||!events.Add(eventId))return false;
weight=Mathf.Min(weight,.2f);
var sea=GetComponent<SeaOfMemories>();if(sea!=null&&!sea.RecordExperience(eventId,experience,experience,stableSource,weight))return false;
foreach(var e in DomainCatalog.All){
if(System.Array.IndexOf(e.Experiences,experience)<0)continue;
GetComponent<DomainInsight>().Observe(e.Content,eventId,weight);
foreach(var interpretation in e.Interpretations){
if(interpretation!=experience)continue;
string key=e.Id+":"+interpretation;
affinity.TryGetValue(key,out float old);affinity[key]=old+weight;
}}
return true;
}
public bool Contemplate(string domainId,string interpretation,string sessionId){
var e=DomainCatalog.Find(domainId);
var med=GetComponent<MeditationController>();
if(e==null||med==null||!med.IsMeditating||med.Concentration<.5f||System.Array.IndexOf(e.Interpretations,interpretation)<0||string.IsNullOrWhiteSpace(sessionId))return false;
var insight=GetComponent<DomainInsight>();
var sea=GetComponent<SeaOfMemories>();if(sea!=null&&!sea.SpendContemplation(domainId))return false;
if(insight.GetInsight(e.Content)<=0||!insight.Observe(e.Content,"meditation:"+sessionId,.025f))return false;
string key=domainId+":"+interpretation;affinity.TryGetValue(key,out float old);affinity[key]=old+.025f;return true;
}
internal void RecordDeduction(string domainId,string interpretation){string key=domainId+":"+interpretation;affinity.TryGetValue(key,out float old);affinity[key]=old+.2f;}
internal void ApplyReinterpretation(string domainId,string interpretation){var e=DomainCatalog.Find(domainId);if(e!=null&&GetComponent<DomainInsight>().ActiveDomain?.id==domainId&&System.Array.IndexOf(e.Interpretations,interpretation)>=0)Interpretation=interpretation;}
public bool Comprehend(string domainId){
var e=DomainCatalog.Find(domainId);
if(e==null||!GetComponent<DomainInsight>().Comprehend(e.Content))return false;
var sea=GetComponent<SeaOfMemories>();if(sea!=null&&sea.SeedDomain==domainId&&!string.IsNullOrEmpty(sea.SeedInterpretation)){Interpretation=sea.SeedInterpretation;return true;}
float best=-1;
foreach(var i in e.Interpretations){affinity.TryGetValue(domainId+":"+i,out float score);if(score>best){best=score;Interpretation=i;}}
return true;
}
}
}
