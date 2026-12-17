using UnityEngine;
using System.Collections.Generic;
namespace Renegade.Cultivation {
[RequireComponent(typeof(DomainManifestation),typeof(DomainCombatBody))]
public sealed class DomainClash:MonoBehaviour {
private static readonly HashSet<DomainClash> all=new HashSet<DomainClash>();
private DomainManifestation domain;
private DomainCombatBody body;
private float nextPulse, recoveryUntil;
private LineRenderer boundary;
private Material material;
private void LateUpdate(){if(!domain.IsManifested){if(boundary!=null)boundary.enabled=false;return;}if(boundary==null){var shader=Shader.Find("Sprites/Default");if(shader==null)return;var g=new GameObject("Domain clash boundary");g.transform.SetParent(transform,false);boundary=g.AddComponent<LineRenderer>();material=new Material(shader);boundary.sharedMaterial=material;boundary.useWorldSpace=false;boundary.loop=true;boundary.positionCount=80;boundary.widthMultiplier=.08f;}boundary.enabled=true;boundary.startColor=boundary.endColor=Color.Lerp(Color.red,DaoConfrontation.Tint(DaoConfrontation.Id(this)),Integrity);for(int i=0;i<80;i++){float a=i*Mathf.PI*2/80;float r=TerritoryRadius;boundary.SetPosition(i,new Vector3(Mathf.Cos(a)*r,.2f+Mathf.Sin(a*8+Time.time*4)*Mathf.Min(.4f,Pressure*.1f),Mathf.Sin(a)*r));}}
private void OnDestroy(){if(material!=null)Destroy(material);}
public float Integrity{get;private set;}=1;
public float Pressure{get;private set;}
public float Power=>CultivationPower.Ratio(CultivationPower.Rating(this),5)*(1+Mathf.Max(0,GetComponent<SeaOfMemories>()?.SeedDepth??0))*(GetComponent<CultivationInjury>()?.SoulMultiplier??1);
public bool CanManifest=>Time.time>=recoveryUntil;
public float TerritoryRadius=>domain.Radius*Mathf.Lerp(.25f,1,Integrity)/(1+.25f*Pressure);
public static DomainClash DominantAt(Vector3 position){DomainClash best=null;float score=0;foreach(var d in all){if(!d.domain.IsManifested)continue;float distance=Vector3.Distance(position,d.transform.position);if(distance>=d.TerritoryRadius)continue;float value=d.Power*d.Integrity*(1-distance/d.TerritoryRadius);if(value>score){best=d;score=value;}}return best;}
public float EffectMultiplier=>Mathf.Clamp01(Integrity/(1+Pressure));
private void Awake(){domain=GetComponent<DomainManifestation>();body=GetComponent<DomainCombatBody>();}
private void OnEnable()=>all.Add(this);
private void OnDisable()=>all.Remove(this);
private void Update(){if(!domain.IsManifested){Pressure=0;Integrity=Mathf.MoveTowards(Integrity,1,Time.deltaTime*.1f);return;}if(Time.time<recoveryUntil){domain.Deactivate();return;}if(Time.time<nextPulse)return;nextPulse=Time.time+.25f;ResolvePulse();}
internal void ResolvePulse(){if(!domain.IsManifested)return;Pressure=0;
foreach(var other in all){if(other==this||!other.domain.IsManifested||!body.IsHostileTo(other.body))continue;float sum=domain.Radius+other.domain.Radius;float overlap=Mathf.Clamp01(1-Vector3.Distance(transform.position,other.transform.position)/sum);Pressure+=overlap*other.Power*DaoConfrontation.Advantage(other,this)/Mathf.Max(.01f,Power);}
Integrity=Mathf.Clamp01(Integrity+.25f*(.04f-.16f*Pressure));if(Integrity<=0){GetComponent<DomainWorldVisual>()?.Shatter();domain.Deactivate();recoveryUntil=Time.time+10;GetComponent<CultivationInjury>()?.ApplyBacklash(.08f);}
}
public float Against(Component target){var other=target.GetComponentInParent<DomainClash>();if(other==null||!other.domain.IsManifested||!body.IsHostileTo(other.body))return EffectMultiplier;return EffectMultiplier*Mathf.Clamp01(Power*DaoConfrontation.Advantage(this,other)/Mathf.Max(.01f,other.Power));}
}}