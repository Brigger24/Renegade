using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
public sealed class WorldCultivationProfile:MonoBehaviour {
public string SectId {get;private set;}
private readonly HashSet<string> inheritances=new HashSet<string>();
private readonly Dictionary<string,int> reputation=new Dictionary<string,int>();
public bool JoinSect(string id){if(string.IsNullOrWhiteSpace(id)||SectId!=null)return false;SectId=id;return true;}
public void LeaveSect(){SectId=null;}
public bool ClaimInheritance(string id)=>!string.IsNullOrWhiteSpace(id)&&inheritances.Add(id);
public int Reputation(string id)=>id!=null&&reputation.TryGetValue(id,out int n)?n:0;
public void ChangeReputation(string id,int amount){if(!string.IsNullOrWhiteSpace(id))reputation[id]=(int)System.Math.Max(-10000,System.Math.Min(10000,(long)Reputation(id)+amount));}
}}
