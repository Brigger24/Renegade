using UnityEngine;
using System.Collections.Generic;
namespace Renegade.Cultivation {
public sealed class RestrictionMastery:MonoBehaviour {
[SerializeField] private string persistentId="player";
[SerializeField] private bool persist=true;
[SerializeField,Min(0)] private int initialExperience;
private static readonly int[] thresholds={0,100,250,500,900,1500,2400,3600};
private readonly HashSet<string> studied=new HashSet<string>();
private readonly Dictionary<FormationKind,float> nextPractice=new Dictionary<FormationKind,float>();
public int Experience{get;private set;}
public int Rank{get{int rank=1;for(int i=1;i<thresholds.Length;i++)if(Experience>=thresholds[i])rank=i+1;return rank;}}
private string Key=>"Renegade.Restrictions."+persistentId;
[System.Serializable] private class Data{public int xp;public string[] studied;}
private void Awake(){Experience=initialExperience;if(!persist)return;var json=PlayerPrefs.GetString(Key,"");if(string.IsNullOrEmpty(json))return;var d=JsonUtility.FromJson<Data>(json);if(d==null)return;Experience=Mathf.Max(0,d.xp);if(d.studied!=null)foreach(var id in d.studied)studied.Add(id);}
private void Save(){if(!persist)return;PlayerPrefs.SetString(Key,JsonUtility.ToJson(new Data{xp=Experience,studied=new List<string>(studied).ToArray()}));PlayerPrefs.Save();}
public bool Study(CultivationContent manual){var inv=GetComponent<CultivationInventory>();if(manual==null||string.IsNullOrWhiteSpace(manual.id)||inv==null||!inv.Knows(manual)||!studied.Add(manual.id))return false;Award(50);return true;}
internal void Practice(FormationKind kind,int amount){if(nextPractice.TryGetValue(kind,out float time)&&Time.time<time)return;nextPractice[kind]=Time.time+120;Award(amount);}
internal void RewardAnalysis(FormationKind kind,int complexity){string key="analysis:"+kind+":"+complexity;if(studied.Add(key))Award(25+complexity*20);else Practice(kind,10);}
private void Award(int amount){Experience=Mathf.Min(3600,Experience+amount);Save();}
public static int Required(FormationKind kind){switch(kind){case FormationKind.Binding:return 2;case FormationKind.SwordArray:case FormationKind.LightningTrap:case FormationKind.FlameArray:return 3;case FormationKind.SoulSeal:return 8;default:return 1;}}
public static int Of(Component c)=>c==null?1:c.GetComponent<RestrictionMastery>()?.Rank??1;
}}