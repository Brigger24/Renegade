using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(DomainCombatBody),typeof(CharacterController))]
public sealed class SwordCombat:MonoBehaviour {
[SerializeField] private bool playerInput;
[SerializeField] private LayerMask targets;
[SerializeField] private float damage=15,reach=2.5f;
public event System.Action Attacked;
private float nextAttack,dodgeUntil,parryUntil;
public bool Dodging=>Time.time<dodgeUntil;
public bool Parrying=>Time.time<parryUntil;
public bool Attack(){var body=GetComponent<DomainCombatBody>();if(body.Health<=0||body.IsBound||Time.time<nextAttack||Dodging)return false;nextAttack=Time.time+.65f;Attacked?.Invoke();var seen=new System.Collections.Generic.HashSet<DomainCombatBody>();foreach(var hit in Physics.OverlapSphere(transform.position+transform.forward*reach*.6f,reach,targets)){var other=hit.GetComponentInParent<DomainCombatBody>();if(other==null||other==body||!seen.Add(other)||Vector3.Dot(transform.forward,(other.transform.position-transform.position).normalized)<.2f)continue;var defense=other.GetComponent<SwordCombat>();if(defense!=null&&defense.Dodging)continue;if(defense!=null&&defense.Parrying){nextAttack+=.8f;continue;}other.Damage(damage*body.AttackMultiplier*CultivationPower.Against(body,other));}return true;}
public void Dodge(Vector3 direction){if(GetComponent<DomainCombatBody>().IsBound||Dodging||Time.time<nextAttack)return;dodgeUntil=Time.time+.3f;nextAttack=Time.time+.6f;GetComponent<CharacterController>().Move(direction.normalized*2);}
public void Parry(){if(!GetComponent<DomainCombatBody>().IsBound&&Time.time>=nextAttack){parryUntil=Time.time+.25f;nextAttack=Time.time+.6f;}}
private void Update(){if(!playerInput||GetComponent<RestrictionAnalysis>()?.IsAnalyzing==true||GetComponent<MeditationController>()?.IsMeditating==true)return;if(GameInput.GetMouseButtonDown(0))Attack();if(GameInput.GetKeyDown(KeyCode.LeftAlt))Dodge(transform.forward);if(GameInput.GetMouseButtonDown(1))Parry();}
}}