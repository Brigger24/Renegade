using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(CultivationProgression))]
public sealed class CultivatorLifespan:MonoBehaviour {
[SerializeField] private string persistentId;
[SerializeField] private float startingAge=18;
[SerializeField] private float[] lifespan={80,120,250,500,1000,2000,4000,10000};
private double birth;
private bool initialized;
public double Age=>initialized&&WorldCultivationClock.Instance!=null?WorldCultivationClock.Instance.Year-birth:startingAge;
public float MaximumAge=>lifespan[Mathf.Clamp((int)GetComponent<CultivationProgression>().CurrentRealm,0,lifespan.Length-1)]*Mathf.Pow(1.15f,(int)GetComponent<CultivationProgression>().Stage);
public bool Expired=>Age>=MaximumAge;
public event System.Action LifeEnded;
private bool ended;
private void Update(){var clock=WorldCultivationClock.Instance;if(clock==null)return;if(!initialized){birth=clock.Year-startingAge;string key="Renegade.Birth."+persistentId;if(!string.IsNullOrEmpty(persistentId)){if(double.TryParse(PlayerPrefs.GetString(key,""),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out double saved))birth=saved;PlayerPrefs.SetString(key,birth.ToString("R",System.Globalization.CultureInfo.InvariantCulture));PlayerPrefs.Save();}initialized=true;}if(!ended&&Expired){ended=true;LifeEnded?.Invoke();}}
}}