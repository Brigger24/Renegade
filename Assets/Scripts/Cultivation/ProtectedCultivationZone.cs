using UnityEngine;
namespace Renegade.Cultivation {
public sealed class ProtectedCultivationZone:MonoBehaviour {
[SerializeField,Min(1)] private float radius=50;
public static bool Contains(Vector3 p){foreach(var z in FindObjectsByType<ProtectedCultivationZone>(FindObjectsSortMode.None))if(Vector3.Distance(z.transform.position,p)<=z.radius)return true;return false;}
}}