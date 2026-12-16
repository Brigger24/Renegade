using UnityEngine;
namespace Renegade.Cultivation {
public enum FormationKind {Protection,Concealment,Alarm,Binding,QiGathering}
[CreateAssetMenu(menuName="Renegade/Formation")]
public sealed class FormationBlueprint:ScriptableObject {
public FormationKind kind;
public CultivationRealm minimumRealm;
public CultivationContent manual,fuel;
public Ingredient[] materials;
[Min(1)] public float radius=12,capacity=150;
[Min(1)] public float secondsPerFuel=300;
}}