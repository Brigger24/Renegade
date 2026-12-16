using UnityEngine;
namespace Renegade.Cultivation {
public enum FormationKind {Protection,Concealment,Alarm,Binding,QiGathering,SwordArray,LightningTrap,FlameArray,SoulSeal}
[CreateAssetMenu(menuName="Renegade/Formation")]
public sealed class FormationBlueprint:ScriptableObject {
public FormationKind kind;
public bool pureQiRestriction;
public bool autonomousRestriction;
[Min(1)] public float autonomousCreationQi=80;
[Min(.01f)] public float ambientRechargeRate=2;
[Min(1)] public float creationQi=25;
[Min(.1f)] public float upkeepQiPerSecond=.5f;
[Min(1)] public float castRange=15;
public CultivationRealm minimumRealm;
public CultivationContent manual,fuel;
public Ingredient[] materials;
[Min(1)] public float radius=12,capacity=150;
[Min(1)] public float secondsPerFuel=300;
[Min(.2f)] public float pulseInterval=2;
[Min(1)] public float power=15;
[Min(.1f)] public float energyPerTarget=5;
public LayerMask targets=~0;
}}