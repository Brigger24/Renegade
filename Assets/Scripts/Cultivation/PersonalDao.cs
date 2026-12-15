using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(DomainInsight),typeof(CultivationProgression))]
public sealed class PersonalDao:MonoBehaviour {
private readonly HashSet<string> events=new HashSet<string>();
private readonly Dictionary<string,float> affinity=new Dictionary<string,float>();
public string Interpretation {get;private set;}
public string ActiveDao=>DomainCatalog.Dao(GetComponent<DomainInsight>().ActiveDomain?.id);
public string PotentialEssence=>DomainCatalog.Essence(GetComponent<DomainInsight>().ActiveDomain?.id);
public bool Witness(string eventId,string experience,float weight){
if(string.IsNullOrWhiteSpace(eventId)||string.IsNullOrWhiteSpace(experience)||weight<=0||float.IsNaN(weight)||float.IsInfinity(weight)||!events.Add(eventId))return false;
weight=Mathf.Min(weight,.2f);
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
if(insight.GetInsight(e.Content)<=0||!insight.Observe(e.Content,"meditation:"+sessionId,.025f))return false;
string key=domainId+":"+interpretation;affinity.TryGetValue(key,out float old);affinity[key]=old+.025f;return true;
}
public bool Comprehend(string domainId){
var e=DomainCatalog.Find(domainId);
if(e==null||!GetComponent<DomainInsight>().Comprehend(e.Content))return false;
float best=-1;
foreach(var i in e.Interpretations){affinity.TryGetValue(domainId+":"+i,out float score);if(score>best){best=score;Interpretation=i;}}
return true;
}
}
