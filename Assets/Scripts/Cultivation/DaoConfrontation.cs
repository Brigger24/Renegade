using UnityEngine;
namespace Renegade.Cultivation {
public static class DaoConfrontation {
public static string Id(Component c)=>c.GetComponent<DomainInsight>()?.ActiveDomain?.id??"";
public static float Advantage(Component attacker,Component defender){
string a=Id(attacker),b=Id(defender);
if(a==b)return 1;
float factor=1;
switch(a+":"+b){
case "water:fire":case "fire:ice":case "ice:water":case "earth:lightning":case "wind:blood":case "life_death:slaughter":case "creation:destruction":case "freedom:sovereignty":case "truth_illusion:dreams":case "eternity:time":case "space:sword":case "silence:soul":case "cause_effect:destiny":case "reincarnation:passing":factor=1.25f;break;
case "fire:water":case "ice:fire":case "water:ice":case "lightning:earth":case "blood:wind":case "slaughter:life_death":case "destruction:creation":case "sovereignty:freedom":case "dreams:truth_illusion":case "time:eternity":case "sword:space":case "soul:silence":case "destiny:cause_effect":case "passing:reincarnation":factor=.8f;break;
case "time:space":case "space:time":factor=1.1f;break;
}
string interpretation=attacker.GetComponent<PersonalDao>()?.Interpretation??"";
if(interpretation=="purification"&&(b=="blood"||b=="slaughter"||b=="fear"))factor*=1.15f;
if(interpretation=="destruction"&&(b=="protection"||b=="earth"))factor*=1.15f;
if(interpretation=="rebirth"&&(b=="passing"||b=="destruction"))factor*=1.15f;
return factor;}
public static Color Tint(string id){switch(id){case "life_death":return new Color(.8f,.85f,.85f);case "slaughter":case "blood":return new Color(.8f,.08f,.13f);case "fire":return new Color(1,.3f,.04f);case "ice":case "water":return new Color(.15f,.7f,1);case "time":return new Color(.9f,.72f,.25f);case "space":case "stars":return new Color(.25f,.2f,.9f);case "nature":case "creation":return new Color(.2f,.8f,.35f);default:var e=DomainCatalog.Find(id);int index=0;foreach(var item in DomainCatalog.All){if(item.Id==id)break;index++;}return Color.HSVToRGB(Mathf.Repeat(index*.618034f,.999f),.65f,.85f);}}
}}