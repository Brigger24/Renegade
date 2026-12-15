using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(CultivationProgression))]
public sealed class QiConcealment:MonoBehaviour {
[SerializeField] private bool concealed;
[SerializeField,Range(0,7)] private int apparentRealm;
[SerializeField,Min(0)] private float concealmentSkill=2;
public int PerceivedRealm(CultivationProgression observer){int actual=(int)GetComponent<CultivationProgression>().CurrentRealm;return concealed&&observer!=null&&(int)observer.CurrentRealm<actual+concealmentSkill?Mathf.Min(actual,apparentRealm):actual;}
}}