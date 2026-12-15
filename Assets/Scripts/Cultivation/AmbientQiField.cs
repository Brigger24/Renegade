using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
public sealed class AmbientQiField:MonoBehaviour {
private static readonly HashSet<AmbientQiField> fields=new HashSet<AmbientQiField>();
[SerializeField,Min(1)] private float radius=40;
[SerializeField,Min(0)] private float concentration=3;
[SerializeField,Min(1)] private float capacity=10000;
[SerializeField,Min(0)] private float regeneration=10;
[SerializeField] private Vector3 flow=Vector3.forward;
private float reserve;
private void Awake(){reserve=capacity;}
private void OnEnable()=>fields.Add(this);
private void OnDisable()=>fields.Remove(this);
private void Update(){reserve=Mathf.Min(capacity,reserve+regeneration*Time.deltaTime);}
private float Weight(Vector3 p){float t=Mathf.Clamp01(1-Vector3.Distance(p,transform.position)/Mathf.Max(1,radius));return t*t;}
public static float Sample(Vector3 p){float value=.25f+.25f*Mathf.PerlinNoise(p.x*.015f,p.z*.015f);foreach(var f in fields)value+=f.concentration*f.Weight(p)*f.reserve/Mathf.Max(1,f.capacity);return value;}
public static Vector3 Flow(Vector3 p){Vector3 v=Vector3.zero;foreach(var f in fields)v+=f.flow*f.Weight(p)*f.reserve/Mathf.Max(1,f.capacity);return v;}
public static float Extract(Vector3 p,float requested,float seconds){if(requested<=0||float.IsNaN(requested)||float.IsInfinity(requested))return 0;float obtained=Mathf.Min(requested,Mathf.Max(0,seconds)*(.25f+.25f*Mathf.PerlinNoise(p.x*.015f,p.z*.015f)));foreach(var f in fields){float take=Mathf.Min(requested-obtained,f.reserve*f.Weight(p));f.reserve-=take;obtained+=take;if(obtained>=requested)break;}return obtained;}
}}
