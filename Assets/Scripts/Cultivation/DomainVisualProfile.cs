using System;
using UnityEngine;
namespace Renegade.Cultivation {
public static class DomainVisualProfile {
private static readonly string[] ids={"life_death","cause_effect","time","truth_illusion","nothingness","slaughter","sovereignty","defiance","protection","solitude","fire","lightning","ice","water","wind","earth","stars","nature","sword","soul","blood","dreams","fear","destruction","creation","space","eternity","balance","freedom","destiny","forgetting","suffering","silence","reincarnation","passing"};
public static void Apply(ParticleSystem aura,string id,DomainEffect effect,float radius){
int i=Array.IndexOf(ids,id);if(i<0)i=0;
var main=aura.main;main.startColor=Color.HSVToRGB(Mathf.Repeat(i*.618034f+(int)effect*.013f,1),.65f+.3f*(i%2),1);
main.startLifetime=1.2f+(i%7)*.35f;main.startSpeed=.4f+(i%5)*.8f;main.startSize=.08f+(i%6)*.06f;main.gravityModifier=(i%3-1)*.12f;
var shape=aura.shape;shape.shapeType=i%5==0?ParticleSystemShapeType.Circle:i%5==1?ParticleSystemShapeType.Cone:i%5==2?ParticleSystemShapeType.Sphere:i%5==3?ParticleSystemShapeType.Hemisphere:ParticleSystemShapeType.Box;shape.radius=radius;shape.scale=Vector3.one*(i%5==4?radius:1);
var emission=aura.emission;emission.rateOverTime=25+i*2;
var velocity=aura.velocityOverLifetime;velocity.enabled=true;velocity.space=ParticleSystemSimulationSpace.Local;velocity.orbitalY=new ParticleSystem.MinMaxCurve((i%2==0?1:-1)*(.2f+i*.03f));
}
}}
