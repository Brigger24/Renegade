using UnityEngine;
using System.Collections.Generic;
namespace Renegade.Cultivation {
[RequireComponent(typeof(CultivationInventory),typeof(DomainCombatBody),typeof(CharacterController))]
public sealed class CultivatorLifeAI:MonoBehaviour {
public enum Goal{Explore,Cultivate,Retreat,Rivalry}
[SerializeField] private Transform[] destinations;
[SerializeField] private float speed=2;
[SerializeField] private SectCommunity sect;
private static readonly HashSet<CultivatorLifeAI> agents=new HashSet<CultivatorLifeAI>();
private readonly Dictionary<CultivatorLifeAI,int> relations=new Dictionary<CultivatorLifeAI,int>();
private float nextDecision,nextSocial;
private Vector3 destination;
public Goal CurrentGoal{get;private set;}
private DomainCombatBody body;private CultivationProgression progression;
private void Awake(){body=GetComponent<DomainCombatBody>();progression=GetComponent<CultivationProgression>();destination=transform.position;}
private void OnEnable()=>agents.Add(this);
private void OnDisable()=>agents.Remove(this);
private void Start(){var p=GetComponent<WorldCultivationProfile>();if(sect!=null&&p!=null)sect.Recruit(p);}
private void Update(){if(body.Health<=0)return;var qi=GetComponent<QiResource>();if(Time.time>=nextDecision){nextDecision=Time.time+8;CurrentGoal=body.Health<25?Goal.Retreat:qi.NormalizedQi<.5f||AmbientQiField.Sample(transform.position)>1?Goal.Cultivate:Goal.Explore;if(destinations!=null&&destinations.Length>0){var point=destinations[Random.Range(0,destinations.Length)];if(point!=null)destination=point.position;}}
if(CurrentGoal==Goal.Cultivate){float amount=AmbientQiField.Extract(transform.position,progression.AbsorptionRate*Time.deltaTime,Time.deltaTime);progression.AddProgress(amount);qi.Restore(amount);if(progression.CanAttemptBreakthrough)progression.CompletePrototypeBreakthrough();}
else{Vector3 delta=destination-transform.position;delta.y=0;if(delta.magnitude>1){Vector3 step=delta.normalized*speed*body.MovementMultiplier*Time.deltaTime;if(!PlacedFormation.ThreatAhead(body,transform.position+step))GetComponent<CharacterController>().Move(step);}}
if(Time.time<nextSocial)return;nextSocial=Time.time+5;foreach(var other in agents){if(other==this||other.body.Health<=0||Vector3.Distance(transform.position,other.transform.position)>8)continue;relations.TryGetValue(other,out int n);bool hostile=body.IsHostileTo(other.body);relations[other]=Mathf.Clamp(n+(hostile?-5:2),-100,100);if(hostile&&n<-10&&body.Health>=25){CurrentGoal=Goal.Rivalry;GetComponent<CultivatorEnemyAI>()?.SetTarget(other.transform);break;}}}
}}
