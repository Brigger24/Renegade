using UnityEngine;
using System.Collections.Generic;
namespace Renegade.Cultivation {
public enum SectRank {OuterDisciple,InnerDisciple,CoreDisciple,Elder,Master}
public sealed class SectCommunity:MonoBehaviour {
[SerializeField] private string sectId="mountain";
[SerializeField] private CultivationContent resource;
[SerializeField,Min(0)] private int treasury=100;
private readonly Dictionary<WorldCultivationProfile,SectRank> members=new Dictionary<WorldCultivationProfile,SectRank>();
private readonly Dictionary<WorldCultivationProfile,WorldCultivationProfile> mentors=new Dictionary<WorldCultivationProfile,WorldCultivationProfile>();
private readonly HashSet<WorldCultivationProfile> missions=new HashSet<WorldCultivationProfile>();
public bool Recruit(WorldCultivationProfile p){if(p==null||!p.JoinSect(sectId))return false;members.Add(p,SectRank.OuterDisciple);return true;}
public bool Promote(WorldCultivationProfile p){if(p==null||!members.TryGetValue(p,out var rank)||rank>=SectRank.Elder||p.Reputation(sectId)<100*((int)rank+1)||(int)(p.GetComponent<CultivationProgression>()?.CurrentRealm??CultivationRealm.Mortal)<(int)rank+2)return false;members[p]=(SectRank)((int)rank+1);return true;}
public bool AssignMentor(WorldCultivationProfile pupil,WorldCultivationProfile mentor){if(pupil==null||mentor==null||pupil==mentor||!members.TryGetValue(pupil,out var a)||!members.TryGetValue(mentor,out var b)||b<SectRank.Elder||a>=b)return false;mentors[pupil]=mentor;return true;}
public bool AcceptGatheringMission(WorldCultivationProfile p)=>p!=null&&members.ContainsKey(p)&&missions.Add(p);
public bool Deliver(WorldCultivationProfile p){if(p==null||!missions.Contains(p)||resource==null||treasury>int.MaxValue-5)return false;var inv=p.GetComponent<CultivationInventory>();if(inv==null||!inv.Remove(resource,5))return false;treasury+=5;missions.Remove(p);p.ChangeReputation(sectId,25);return true;}
public bool RequestSupply(WorldCultivationProfile p){if(p==null||!members.ContainsKey(p)||p.Reputation(sectId)<10||treasury<1||resource==null||p.GetComponent<CultivationInventory>()?.Add(resource)!=true)return false;treasury--;p.ChangeReputation(sectId,-10);return true;}
}}
