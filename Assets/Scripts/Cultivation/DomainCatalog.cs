using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
public static class DomainCatalog {
public sealed class Entry {
public readonly string Id,Name;
public readonly string[] Experiences,Interpretations;
public readonly CultivationContent Content;
public Entry(string id,string name,string experiences,string interpretations){
Id=id;Name=name;Experiences=experiences.Split(',');Interpretations=interpretations.Split(',');
Content=ScriptableObject.CreateInstance<CultivationContent>();
Content.hideFlags=HideFlags.HideAndDontSave;Content.id=id;Content.displayName=name;Content.kind=ContentKind.Domain;Content.minimumRealm=CultivationRealm.NascentSoul;Content.canonStatus=CanonStatus.Unverified;
Content.description="Proposed game interpretation: "+interpretations;
}}
private static Entry[] entries;
public static IReadOnlyList<Entry> All=>entries??(entries=new Entry[]{new Entry("life_death","Life and Death","birth,death,aging","vitality,decay"),
new Entry("cause_effect","Cause and Effect","consequence,mercy,justice","causality,karma"),
new Entry("time","Time","aging,waiting,history","perception,passing"),
new Entry("truth_illusion","Truth and Illusion","deception,discovery,dream","revelation,illusion"),
new Entry("nothingness","Nothingness","loss,silence,emptiness","suppression,absence"),
new Entry("slaughter","Slaughter","battle,killing","intimidation,offense"),
new Entry("sovereignty","Sovereignty","leadership,command","pressure,authority"),
new Entry("defiance","Defiance","resistance,overcome","resolve,freedom"),
new Entry("protection","Protection","rescue,defense","barrier,guard"),
new Entry("solitude","Solitude","seclusion,loss","focus,mental defense"),
new Entry("fire","Fire","flame,alchemy","purification,destruction,warmth,rebirth,soul fire"),
new Entry("lightning","Lightning","storm,battle","speed,destruction"),
new Entry("ice","Ice","cold,stillness","freeze,control"),
new Entry("water","Water","river,adaptation","flow,adaptation"),
new Entry("wind","Wind","travel,freedom","mobility,cutting"),
new Entry("earth","Earth","mountain,defense","stability,endurance"),
new Entry("stars","Stars","astronomy,night","radiance,celestial"),
new Entry("nature","Nature","growth,healing","growth,renewal"),
new Entry("sword","Sword","swordplay,discipline","precision,cutting"),
new Entry("soul","Soul","spirit,death","soul perception,soul defense"),
new Entry("blood","Blood","injury,sacrifice","vitality,blood power"),
new Entry("dreams","Dreams","dream,sleep","dream,illusion"),
new Entry("fear","Fear","terror,overcome","terror,courage"),
new Entry("destruction","Destruction","ruin,battle","decay,break"),
new Entry("creation","Creation","craft,growth","construct,restore"),
new Entry("space","Space","travel,distance","distance,position"),
new Entry("eternity","Eternity","aging,persistence","endurance,continuity"),
new Entry("balance","Balance","harmony,conflict","harmonize,neutralize"),
new Entry("freedom","Freedom","escape,resistance","release,mobility"),
new Entry("destiny","Destiny","choice,consequence","possibility,foresight"),
new Entry("forgetting","Forgetting","memory,loss","forget,conceal"),
new Entry("suffering","Suffering","pain,hardship","resolve,endurance"),
new Entry("silence","Silence","silence,seclusion","conceal,suppress"),
new Entry("reincarnation","Reincarnation","birth,death,renewal","cycle,renewal"),
new Entry("passing","Passing","aging,loss,history","impermanence,time")});
public static Entry Find(string id){foreach(var e in All)if(e.Id==id)return e;return null;}
public static string Dao(string id){
switch(id){case "sovereignty":return "Authority";case "defiance":return "Freedom";case "passing":return "Time";case "nature":return "Creation";case "cause_effect":return "Karma";case "truth_illusion":return "True and False";default:return Find(id)?.Name;}
}
public static string Essence(string id){
switch(id){case "sovereignty":return "Will";case "defiance":return "Unyielding";default:return Dao(id);}
}
}}
