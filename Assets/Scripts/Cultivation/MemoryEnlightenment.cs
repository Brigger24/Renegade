using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
public sealed class MemoryEnlightenment:MonoBehaviour {
public bool Busy {get;private set;}
private readonly List<Material> materials=new List<Material>();
public static Transform Orb(Transform parent,Vector3 position,Color color,float size){
var g=GameObject.CreatePrimitive(PrimitiveType.Sphere);g.transform.SetParent(parent,false);g.transform.localPosition=position;g.transform.localScale=Vector3.one*size;Destroy(g.GetComponent<Collider>());
var renderer=g.GetComponent<Renderer>();var block=new MaterialPropertyBlock();block.SetColor("_Color",color);block.SetColor("_BaseColor",color);block.SetColor("_EmissionColor",color*2);renderer.SetPropertyBlock(block);return g.transform;}
public void Begin(List<Transform> participants,List<Transform> all,bool synthesis,string domain,Action complete){if(!Busy&&participants.Count>0)StartCoroutine(Sequence(participants,all,synthesis,domain,complete));}
private IEnumerator Sequence(List<Transform> nodes,List<Transform> all,bool synthesis,string domain,Action complete){
Busy=true;var positions=new List<Vector3>();var scales=new List<Vector3>();Vector3 center=Vector3.zero;foreach(var n in nodes){positions.Add(n.localPosition);scales.Add(n.localScale);center+=n.localPosition;}center/=nodes.Count;
if(synthesis)foreach(var n in all)if(!nodes.Contains(n))n.gameObject.SetActive(false);
var lightObject=new GameObject("Enlightenment light");lightObject.transform.SetParent(transform,false);lightObject.transform.localPosition=center;var light=lightObject.AddComponent<Light>();light.type=LightType.Point;light.color=new Color(1,.78f,.3f);light.range=30;
float duration=synthesis?6:3;float elapsed=0;
while(elapsed<duration){elapsed+=Time.unscaledDeltaTime;float t=Mathf.Clamp01(elapsed/duration);for(int i=0;i<nodes.Count;i++){nodes[i].localPosition=Vector3.Lerp(positions[i],center,Mathf.SmoothStep(0,1,t));nodes[i].localScale=scales[i]*(1+.4f*Mathf.Sin(t*24));}light.intensity=(synthesis?15:5)*Mathf.Sin(t*Mathf.PI);yield return null;}
var wave=Orb(transform,center,new Color(1,.85f,.4f),.2f);elapsed=0;while(elapsed<1){elapsed+=Time.unscaledDeltaTime;wave.localScale=Vector3.one*Mathf.Lerp(.2f,synthesis?12:2,elapsed);light.intensity=Mathf.Lerp(10,0,elapsed);yield return null;}Destroy(wave.gameObject);Destroy(lightObject);
for(int i=0;i<nodes.Count;i++){nodes[i].localPosition=positions[i];nodes[i].localScale=scales[i];}foreach(var n in all)n.gameObject.SetActive(true);
if(synthesis)Manifest(domain);complete?.Invoke();Busy=false;}
public void Manifest(string domain){
var existing=transform.Find("Dao seed "+domain);if(existing!=null)return;
var root=new GameObject("Dao seed "+domain);root.transform.SetParent(transform,false);root.transform.localPosition=new Vector3(0,5,0);
Color c=domain=="fire"?new Color(1,.25f,.05f):domain=="slaughter"?Color.red:domain=="time"?new Color(.5f,.8f,1):domain=="life_death"?new Color(.4f,1,.5f):new Color(.8f,.6f,1);
Orb(root.transform,Vector3.zero,c,1.3f);
for(int i=0;i<12;i++){float a=i*Mathf.PI/6;Orb(root.transform,new Vector3(Mathf.Cos(a)*2,Mathf.Sin(a)*2,0),c,.18f);}
var ps=root.AddComponent<ParticleSystem>();var main=ps.main;main.startColor=c;main.startSize=.12f;main.startSpeed=.6f;main.startLifetime=3;var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=1.5f;ps.Play();}
}}
