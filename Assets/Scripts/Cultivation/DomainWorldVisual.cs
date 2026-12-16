using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(DomainClash))]
public sealed class DomainWorldVisual:MonoBehaviour {
private DomainClash clash;
private DomainManifestation domain;
private GameObject world;
private Transform[] forms;
private Material material;
private string currentId;
private void Awake(){clash=GetComponent<DomainClash>();domain=GetComponent<DomainManifestation>();}
private void Build(string id){
if(world!=null)Destroy(world);if(material!=null)Destroy(material);
var shader=Shader.Find("HDRP/Unlit")??Shader.Find("Universal Render Pipeline/Unlit")??Shader.Find("Unlit/Color");if(shader==null)return;
material=new Material(shader);Color tint=DaoConfrontation.Tint(id);if(material.HasProperty("_UnlitColor"))material.SetColor("_UnlitColor",tint);if(material.HasProperty("_BaseColor"))material.SetColor("_BaseColor",tint);if(material.HasProperty("_Color"))material.SetColor("_Color",tint);
world=new GameObject("Manifested inner world "+id);world.transform.SetParent(transform,false);
forms=new Transform[32];for(int i=0;i<forms.Length;i++){PrimitiveType shape=PrimitiveType.Cube;switch(id){case "life_death":case "stars":case "time":case "space":shape=PrimitiveType.Sphere;break;case "fire":case "ice":case "sword":case "slaughter":shape=PrimitiveType.Cylinder;break;case "nature":case "creation":shape=PrimitiveType.Capsule;break;}
var g=GameObject.CreatePrimitive(shape);g.transform.SetParent(world.transform,false);var col=g.GetComponent<Collider>();if(col!=null){col.enabled=false;Destroy(col);}g.GetComponent<Renderer>().sharedMaterial=material;forms[i]=g.transform;}currentId=id;}
private void LateUpdate(){if(!domain.IsManifested){if(world!=null)world.SetActive(false);return;}string id=DaoConfrontation.Id(this);if(world==null||currentId!=id)Build(id);if(world==null)return;world.SetActive(true);float radius=clash.TerritoryRadius;for(int i=0;i<forms.Length;i++){float a=i*2.399963f;float r=radius*(.25f+.7f*Mathf.Sqrt((i+.5f)/forms.Length));float wave=Mathf.Sin(Time.time*1.5f+i);float h=.4f+Mathf.Abs(wave)*1.5f;var t=forms[i];t.localPosition=new Vector3(Mathf.Cos(a)*r,h*.5f,Mathf.Sin(a)*r);t.localScale=new Vector3(.18f,h,.18f)*Mathf.Lerp(.3f,1,clash.Integrity);if(id=="life_death"||id=="stars"||id=="space"||id=="time"){t.localPosition+=Vector3.up*(1+wave);t.localScale=Vector3.one*(.15f+.15f*Mathf.Abs(wave));}t.gameObject.SetActive(DomainClash.DominantAt(t.position)==clash);}}
public void Shatter(){var g=new GameObject("Domain collapse");g.transform.position=transform.position;var p=g.AddComponent<ParticleSystem>();p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var m=p.main;m.loop=false;m.duration=.3f;m.startLifetime=1.5f;m.startSpeed=7;m.startSize=.2f;m.startColor=DaoConfrontation.Tint(DaoConfrontation.Id(this));m.gravityModifier=.3f;var e=p.emission;e.rateOverTime=0;e.SetBursts(new[]{new ParticleSystem.Burst(0,100)});var shape=p.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=clash.TerritoryRadius;p.Play();Destroy(g,3);}
private void OnDestroy(){if(material!=null)Destroy(material);}
}}