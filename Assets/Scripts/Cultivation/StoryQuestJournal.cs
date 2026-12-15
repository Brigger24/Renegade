using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
public sealed class StoryQuestJournal:MonoBehaviour {
[System.Serializable] public class Quest{public string id,title,objective,prerequisite;public CultivationContent reward;public SignificantDaoEvent milestone;}
[SerializeField] private string persistentId="player";
[SerializeField] private Quest[] quests;
[System.Serializable] private class State{public List<string> active=new List<string>(),completed=new List<string>();}
private State state=new State();
private void Awake(){try{state=JsonUtility.FromJson<State>(PlayerPrefs.GetString("Renegade.Quests."+persistentId,""))??new State();}catch{}}
private Quest Find(string id)=>System.Array.Find(quests,q=>q!=null&&q.id==id);
public bool Accept(string id){var q=Find(id);if(q==null||state.active.Contains(id)||state.completed.Contains(id)||(!string.IsNullOrEmpty(q.prerequisite)&&!state.completed.Contains(q.prerequisite)))return false;state.active.Add(id);Save();return true;}
public bool CompleteObjective(string id,string objective){var q=Find(id);if(q==null||!state.active.Contains(id)||q.objective!=objective)return false;state.active.Remove(id);state.completed.Add(id);if(q.reward!=null)GetComponent<CultivationInventory>()?.Add(q.reward);if(q.milestone!=null)q.milestone.Complete(GetComponent<PersonalDao>());Save();return true;}
private void Save(){PlayerPrefs.SetString("Renegade.Quests."+persistentId,JsonUtility.ToJson(state));PlayerPrefs.Save();}
}}