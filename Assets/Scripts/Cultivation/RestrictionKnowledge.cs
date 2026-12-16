using UnityEngine;
using System.Collections.Generic;
namespace Renegade.Cultivation {
[RequireComponent(typeof(CultivationInventory))]
public sealed class RestrictionKnowledge:MonoBehaviour {
[SerializeField] private string persistentId="player";
[SerializeField] private FormationBlueprint[] catalog;
[System.Serializable] private class Data{public List<int> known=new List<int>();}
private Data data=new Data();
private string Key=>"Renegade.RestrictionKnowledge."+persistentId;
private void Awake(){data=JsonUtility.FromJson<Data>(PlayerPrefs.GetString(Key,"{}"))??new Data();if(data.known==null)data.known=new List<int>();}
public bool Knows(FormationBlueprint plan){return catalog!=null&&plan!=null&&data.known.Contains(System.Array.IndexOf(catalog,plan));}
internal bool Memorize(RestrictionAnalysis session,PlacedFormation formation){if(session==null||session.gameObject!=gameObject||formation==null||!formation.Blueprint.pureQiRestriction||!session.IsSolved(formation)||!formation.CanAnalyze(GetComponent<CultivationInventory>())||catalog==null)return false;int i=System.Array.IndexOf(catalog,formation.Blueprint);if(i<0)return false;if(!data.known.Contains(i)){data.known.Add(i);PlayerPrefs.SetString(Key,JsonUtility.ToJson(data));PlayerPrefs.Save();}return true;}
public PlacedFormation Recreate(FormationBlueprint plan,Vector3 position)=>Knows(plan)?PlacedFormation.Build(GetComponent<CultivationInventory>(),plan,position):null;
}}