using UnityEngine;
namespace Renegade.Cultivation {
[CreateAssetMenu(menuName="Renegade/Memory Replay")]
public sealed class MemoryReplayDefinition:ScriptableObject {
public string experienceTag;
public GameObject prefab;
[Min(1)] public float duration=10;
}}
