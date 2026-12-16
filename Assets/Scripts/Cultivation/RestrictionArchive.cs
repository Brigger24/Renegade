using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
namespace Renegade.Cultivation {
[RequireComponent(typeof(CultivationInventory))]
public sealed class RestrictionArchive:MonoBehaviour {
[SerializeField] private string persistentId="player";
[SerializeField] private FormationBlueprint[] catalog;
[System.Serializable] private class Entry{public int blueprint,rank,realm,faction;public Vector3 position;public float energy;public double birth;}
[System.Serializable] private class State{public List<Entry> entries=new List<Entry>();}
private readonly List<PlacedFormation> tracked=new List<PlacedFormation>();
private string Key=>"Renegade.RestrictionArchive."+persistentId+"."+SceneManager.GetActiveScene().name;
private float nextSave;
public void Track(PlacedFormation f){if(f!=null&&f.IsAutonomous&&!tracked.Contains(f))tracked.Add(f);}
private void Start(){var json=PlayerPrefs.GetString(Key,"");if(string.IsNullOrEmpty(json)||catalog==null)return;var state=JsonUtility.FromJson<State>(json);if(state?.entries==null)return;foreach(var e in state.entries){if(e.blueprint<0||e.blueprint>=catalog.Length)continue;var f=PlacedFormation.Ancient(catalog[e.blueprint],e.position,e.rank,e.realm,e.faction);if(f==null)continue;f.RestoreState(GetComponent<CultivationInventory>(),e.energy,e.birth,false);Track(f);}}
private void Update(){if(Time.unscaledTime>=nextSave){nextSave=Time.unscaledTime+15;Save();}}
private void Save(){if(catalog==null)return;var state=new State();foreach(var f in tracked){if(f==null||f.IsDisarmed||f.Owner!=GetComponent<CultivationInventory>())continue;int i=System.Array.IndexOf(catalog,f.Blueprint);if(i<0)continue;state.entries.Add(new Entry{blueprint=i,rank=f.Complexity,realm=f.CreatorRealm,faction=f.CreatorFaction,position=f.transform.position,energy=f.Remaining,birth=(WorldCultivationClock.Instance?.Year??0)-f.Age});}PlayerPrefs.SetString(Key,JsonUtility.ToJson(state));PlayerPrefs.Save();}
private void OnApplicationQuit()=>Save();
}}