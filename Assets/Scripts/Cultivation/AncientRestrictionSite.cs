using UnityEngine;
namespace Renegade.Cultivation {
public sealed class AncientRestrictionSite:MonoBehaviour {
[SerializeField] private string persistentId;
[SerializeField] private FormationBlueprint blueprint;
[SerializeField,Range(1,8)] private int mastery=8;
[SerializeField] private CultivationRealm creatorRealm=CultivationRealm.Ascendant;
[SerializeField] private int creatorFaction=-100;
private PlacedFormation instance;
private string Key=>"Renegade.AncientRestriction."+persistentId;
private void Start(){if(string.IsNullOrWhiteSpace(persistentId)||PlayerPrefs.GetInt(Key,0)==1)return;instance=PlacedFormation.Ancient(blueprint,transform.position,mastery,(int)creatorRealm,creatorFaction);if(instance!=null)instance.AnalysisCompleted+=SaveDisarmed;}
private void SaveDisarmed(){PlayerPrefs.SetInt(Key,1);PlayerPrefs.Save();}
private void OnDestroy(){if(instance!=null){instance.AnalysisCompleted-=SaveDisarmed;Destroy(instance.gameObject);}}
}}