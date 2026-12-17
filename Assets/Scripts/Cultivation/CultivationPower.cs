using UnityEngine;
namespace Renegade.Cultivation {
public static class CultivationPower {
public static float Rating(Component actor)=>actor!=null?(actor.GetComponentInParent<CultivationProgression>()?.RealmPower??0):0;
public static float Ratio(float attacker,float defender)=>Mathf.Pow(5.0625f,Mathf.Clamp(attacker-defender,-4,4));
public static float Against(Component attacker,Component defender)=>Ratio(Rating(attacker),Rating(defender));
}
}