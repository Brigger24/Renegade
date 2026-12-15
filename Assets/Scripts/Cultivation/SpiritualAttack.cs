using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(SpiritualDevelopment),typeof(QiResource),typeof(CultivationProgression))]
public sealed class SpiritualAttack:MonoBehaviour {
private float nextAttack;
public bool Strike(CultivationProgression target){var self=GetComponent<CultivationProgression>();if(target==null||target==self||(int)self.CurrentRealm<4||Time.time<nextAttack||Vector3.Distance(transform.position,target.transform.position)>GetComponent<SpiritualDevelopment>().DivineSenseRadius)return false;var injury=target.GetComponent<CultivationInjury>();if(injury==null||GetComponent<DomainCombatBody>()?.CanUseTechnique==false||!GetComponent<QiResource>().TrySpend(15))return false;nextAttack=Time.time+5;float ratio=Mathf.Pow(2,Mathf.Clamp((int)self.CurrentRealm-(int)target.CurrentRealm,-4,4));injury.ReceiveAttack(5*ratio);injury.ApplyBacklash(.03f*ratio);return true;}
}}