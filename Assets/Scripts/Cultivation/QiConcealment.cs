using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(CultivationProgression))]
public sealed class QiConcealment:MonoBehaviour {
[SerializeField] private bool concealed;
[SerializeField,Range(0,7)] private int apparentRealm;
[SerializeField,Min(0)] private float concealmentSkill=2;
public static int NaturalReading(int actual,CultivationProgression observer){return observer==null||actual-(int)observer.CurrentRealm>=2?-1:actual;}
public int PerceivedRealm(CultivationProgression observer){int actual=(int)GetComponent<CultivationProgression>().CurrentRealm;if(concealed&&observer!=null&&(int)observer.CurrentRealm<actual+concealmentSkill)return NaturalReading(Mathf.Min(actual,apparentRealm),observer);return NaturalReading(actual,observer);}
}}