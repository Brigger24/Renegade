using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
public sealed class AmbientQiField:MonoBehaviour {
private static readonly HashSet<AmbientQiField> fields=new HashSet<AmbientQiField>();
[SerializeField,Min(1)] private float radius=40;
[SerializeField,Min(0)] private float concentration=3;
private void OnEnable()=>fields.Add(this);
private void OnDisable()=>fields.Remove(this);
public static float Sample(Vector3 p){float value=.25f+.25f*Mathf.PerlinNoise(p.x*.015f,p.z*.015f);foreach(var f in fields){float t=Mathf.Clamp01(1-Vector3.Distance(p,f.transform.position)/f.radius);value+=f.concentration*t*t;}return value;}
}}