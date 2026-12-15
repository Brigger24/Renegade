using UnityEngine;
namespace Renegade.Cultivation {
public sealed class NascentSoulProfile:MonoBehaviour {
[SerializeField] private string persistentId;
[System.Serializable] public class Profile {public string domain,interpretation;public float resilience,control,perception;}
public Profile Soul {get;private set;}
private void Awake(){if(!string.IsNullOrWhiteSpace(persistentId)&&PlayerPrefs.HasKey("Renegade.Soul."+persistentId))Soul=JsonUtility.FromJson<Profile>(PlayerPrefs.GetString("Renegade.Soul."+persistentId));}
public void Form(string domain,string interpretation){
if(Soul!=null||DomainCatalog.Find(domain)==null)return;
Soul=new Profile{domain=domain,interpretation=interpretation,resilience=1,control=1,perception=1};
switch(domain){case "protection":case "earth":case "eternity":case "defiance":Soul.resilience=1.25f;break;case "time":case "space":case "truth_illusion":case "soul":Soul.perception=1.25f;break;default:Soul.control=1.25f;break;}
if(interpretation=="purification"||interpretation=="precision")Soul.control+=.1f;
if(interpretation=="guard"||interpretation=="endurance")Soul.resilience+=.1f;
if(!string.IsNullOrWhiteSpace(persistentId)){PlayerPrefs.SetString("Renegade.Soul."+persistentId,JsonUtility.ToJson(Soul));PlayerPrefs.Save();}
}
}}
