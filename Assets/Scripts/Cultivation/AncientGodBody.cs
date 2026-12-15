using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(SpiritualDevelopment))]
public sealed class AncientGodBody:MonoBehaviour {
public float StrengthMultiplier=>1+GetComponent<SpiritualDevelopment>().AncientGodStars*.5f;
public bool Absorb(CultivationContent essence,float amount){var inv=GetComponent<CultivationInventory>();if(inv==null||essence==null||essence.kind!=ContentKind.Essence||amount<=0||float.IsNaN(amount)||float.IsInfinity(amount)||!inv.Remove(essence))return false;GetComponent<SpiritualDevelopment>().AbsorbAncientGodEnergy(amount);return true;}
public bool FormStar()=>GetComponent<SpiritualDevelopment>().FormPrototypeStar();
}}