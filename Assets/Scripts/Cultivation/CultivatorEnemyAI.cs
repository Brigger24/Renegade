using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(SwordCombat),typeof(CharacterController),typeof(DomainCombatBody))]
public sealed class CultivatorEnemyAI:MonoBehaviour {
[SerializeField] private Transform target;
[SerializeField] private float detection=20,speed=3;
public void SetTarget(Transform value)=>target=value;
private void Update(){var body=GetComponent<DomainCombatBody>();if(target==null||body.Health<=0||target.GetComponent<DomainCombatBody>()?.Health<=0)return;Vector3 d=target.position-transform.position;d.y=0;if(d.magnitude>detection||d.sqrMagnitude<.01f)return;transform.rotation=Quaternion.LookRotation(d);if(d.magnitude>2){Vector3 step=d.normalized*speed*body.MovementMultiplier*Time.deltaTime;if(!PlacedFormation.ThreatAhead(body,transform.position+step))GetComponent<CharacterController>().Move(step);}else GetComponent<SwordCombat>().Attack();}
}}