using UnityEngine;
namespace Renegade.Cultivation {
public sealed class MeditationWard:MonoBehaviour {
[SerializeField,Min(0)] private float radius=8;
[SerializeField,Min(0)] private float capacity=100;
public float Remaining {get;private set;}
private void Awake(){Remaining=capacity;}
public float Absorb(Vector3 position,float damage){if(!isActiveAndEnabled||Vector3.Distance(position,transform.position)>radius)return damage;float absorbed=Mathf.Min(Remaining,damage);Remaining-=absorbed;return damage-absorbed;}
private void OnDrawGizmosSelected(){Gizmos.color=Color.yellow;Gizmos.DrawWireSphere(transform.position,radius);}
}}
