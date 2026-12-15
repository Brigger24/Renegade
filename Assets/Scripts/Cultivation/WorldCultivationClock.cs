using System;
using UnityEngine;
namespace Renegade.Cultivation {
public sealed class WorldCultivationClock:MonoBehaviour {
[SerializeField] private string worldId="world";
[SerializeField,Min(0)] private float yearsPerRealSecond=.0001f;
public static WorldCultivationClock Instance{get;private set;}
public double Year{get;private set;}
public event Action<double,double> Advanced;
private float nextSave;
private void Awake(){if(Instance!=null&&Instance!=this){Destroy(this);return;}Instance=this;double.TryParse(PlayerPrefs.GetString("Renegade.Year."+worldId,"0"),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out double year);Year=Math.Max(0,year);}
private void Update(){Advance(yearsPerRealSecond*Time.deltaTime);if(Time.unscaledTime>=nextSave){nextSave=Time.unscaledTime+30;Save();}}
public void Advance(double years){if(years<=0||double.IsNaN(years)||double.IsInfinity(years))return;double old=Year;Year+=years;Advanced?.Invoke(old,Year);}
public void Save(){PlayerPrefs.SetString("Renegade.Year."+worldId,Year.ToString("R",System.Globalization.CultureInfo.InvariantCulture));PlayerPrefs.Save();}
private void OnApplicationQuit()=>Save();
private void OnDestroy(){if(Instance==this){Save();Instance=null;}}
}}