using System;
using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(PersonalDao),typeof(DomainInsight))]
public sealed class DaoPractice:MonoBehaviour {
[SerializeField] private bool playerControlled;
[SerializeField] private string persistentId;
[SerializeField] private string[] npcExperiences;
[SerializeField,Min(10)] private float npcInterval=60;
private float nextNpc,nextMeditation;
private int selected,interpretation;
private bool open;
private Vector2 scroll;
private PersonalDao dao;
private DomainInsight insight;
[Serializable] private class SaveData {public PersonalDao.SaveData dao;public DomainInsight.SaveData insight;public int npcCount;public float daoDepth;public float essenceDepth;}
private int npcCount;
public float DaoDepth {get;private set;}
public float EssenceDepth {get;private set;}
private string Key=>"Renegade.Dao."+persistentId;
private void Awake(){dao=GetComponent<PersonalDao>();insight=GetComponent<DomainInsight>();Load();}
private void Update(){
if(playerControlled){if(GameInput.GetKeyDown(KeyCode.B))open=!open;return;}
if(Time.time<nextNpc||npcExperiences==null||npcExperiences.Length==0)return;
nextNpc=Time.time+npcInterval;
dao.Witness("npc:"+npcCount++,npcExperiences[UnityEngine.Random.Range(0,npcExperiences.Length)],.04f);
if(insight.ActiveDomain==null){foreach(var e in DomainCatalog.All)if(insight.GetInsight(e.Content)>=1&&dao.Comprehend(e.Id))break;}
Save();
}
public bool DeepenDao(float amount){
if(insight.ActiveDomain==null||GetComponent<CultivationProgression>().CurrentRealm!=CultivationRealm.Ascendant||amount<=0||float.IsNaN(amount)||float.IsInfinity(amount))return false;
DaoDepth=Mathf.Clamp01(DaoDepth+Mathf.Min(.01f,amount));Save();return true;
}
// Future higher-step progression must authorize essence development; First Step cannot unlock it.
public bool DeepenEssence(float amount){return false;}
private void OnGUI(){
if(!playerControlled||!open)return;
GUILayout.BeginArea(new Rect(Screen.width-330,40,320,Mathf.Max(100,Screen.height-80)),GUI.skin.box);
GUILayout.Label("Personal Dao");
scroll=GUILayout.BeginScrollView(scroll);
for(int i=0;i<DomainCatalog.All.Count;i++){var e=DomainCatalog.All[i];if(GUILayout.Button(e.Name+" "+insight.GetInsight(e.Content).ToString("P0"))){selected=i;interpretation=0;}}
var entry=DomainCatalog.All[selected];
GUILayout.Label(entry.Name);
interpretation=GUILayout.SelectionGrid(interpretation,entry.Interpretations,1);
if(GUILayout.Button("Contemplate")&&Time.time>=nextMeditation){if(dao.Contemplate(entry.Id,entry.Interpretations[interpretation],Guid.NewGuid().ToString())){nextMeditation=Time.time+20;Save();}}
if(GUILayout.Button("Comprehend")&&dao.Comprehend(entry.Id))Save();
GUILayout.Label("Dao: "+dao.ActiveDao+" | "+DaoDepth.ToString("P0"));
GUILayout.Label("Potential essence: "+dao.PotentialEssence);
if(GUILayout.Button("Save"))Save();
GUILayout.EndScrollView();GUILayout.EndArea();
}
public void Save(){if(string.IsNullOrWhiteSpace(persistentId))return;PlayerPrefs.SetString(Key,JsonUtility.ToJson(new SaveData{dao=dao.Capture(),insight=insight.Capture(),npcCount=npcCount,daoDepth=DaoDepth,essenceDepth=EssenceDepth}));PlayerPrefs.Save();}
public void Load(){if(string.IsNullOrWhiteSpace(persistentId)||!PlayerPrefs.HasKey(Key))return;try{var s=JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(Key));if(s==null)return;insight.Restore(s.insight);dao.Restore(s.dao);npcCount=s.npcCount;DaoDepth=Mathf.Clamp01(s.daoDepth);EssenceDepth=Mathf.Clamp01(s.essenceDepth);}catch(Exception e){Debug.LogWarning("Dao save could not be loaded: "+e.Message);}}
private void OnApplicationQuit(){Save();}
}}
