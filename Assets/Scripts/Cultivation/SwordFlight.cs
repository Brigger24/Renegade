using UnityEngine;
using Renegade.Player;
namespace Renegade.Cultivation {
[RequireComponent(typeof(CharacterController),typeof(QiResource),typeof(CultivationProgression))]
public sealed class SwordFlight:MonoBehaviour {
[SerializeField] private bool playerInput;
[SerializeField] private float speed=15;
[SerializeField] private GameObject swordVisual;
private bool flying,motorWasEnabled;
public void Toggle(){if(flying){Stop();return;}if((int)GetComponent<CultivationProgression>().CurrentRealm<2||GetComponent<MeditationController>()?.IsMeditating==true)return;flying=true;var motor=GetComponent<ThirdPersonMotor>();if(motor!=null){motorWasEnabled=motor.enabled;motor.enabled=false;}if(swordVisual!=null)swordVisual.SetActive(true);}
private void Stop(){if(!flying)return;flying=false;var motor=GetComponent<ThirdPersonMotor>();if(motor!=null)motor.enabled=motorWasEnabled;if(swordVisual!=null)swordVisual.SetActive(false);}
private void Update(){if(playerInput&&GameInput.GetKeyDown(KeyCode.J))Toggle();if(!flying)return;if(GetComponent<DomainCombatBody>()?.IsBound==true||GetComponent<DomainCombatBody>()?.CanUseTechnique==false){Stop();return;}if(!GetComponent<QiResource>().TrySpend(Time.deltaTime*2)){Stop();return;}if(playerInput){Vector3 d=transform.forward*GameInput.GetAxisRaw("Vertical")+transform.right*GameInput.GetAxisRaw("Horizontal")+Vector3.up*((GameInput.GetKey(KeyCode.Space)?1:0)-(GameInput.GetKey(KeyCode.LeftControl)?1:0));GetComponent<CharacterController>().Move(d.normalized*speed*Time.deltaTime);}}
private void OnDisable()=>Stop();
}}