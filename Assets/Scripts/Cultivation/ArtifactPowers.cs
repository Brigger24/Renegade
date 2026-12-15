using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(CultivationInventory),typeof(QiResource),typeof(SpiritualDevelopment))]
public sealed class ArtifactPowers:MonoBehaviour {
[SerializeField] private CultivationContent artifact;
[SerializeField] private float cost=10,cooldown=8;
private float nextUse;
public bool Activate(DomainCombatBody target){var inv=GetComponent<CultivationInventory>();if(artifact==null||artifact.kind!=ContentKind.Artifact||inv.Count(artifact)<1||target==null||Time.time<nextUse||(int)GetComponent<CultivationProgression>().CurrentRealm<(int)artifact.minimumRealm||Vector3.Distance(transform.position,target.transform.position)>30||!GetComponent<QiResource>().TrySpend(cost))return false;nextUse=Time.time+cooldown;target.Damage(10+5*GetComponent<SpiritualDevelopment>().Refinement(artifact));return true;}
}}