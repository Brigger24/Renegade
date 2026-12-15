using System;
using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
public sealed class WorldHistorySimulation:MonoBehaviour {
[Serializable] public class Person {public string id,parent;public int birth,death;}
[Serializable] public class Sect {public string name;public int population=100,power=20;public bool fallen;}
[Serializable] public class Chronicle {public int year;public string kind,subject;}
[Serializable] public class State {public int year;public List<Person> people=new List<Person>();public List<Sect> sects=new List<Sect>();public List<Chronicle> history=new List<Chronicle>();}
[SerializeField] private string worldId="world";
[SerializeField] private string[] foundingSects={"Mountain Sect","River Sect","Cloud Sect"};
public State Data{get;private set;}=new State();
public event Action<Chronicle> EventOccurred;
private void Awake(){try{Data=JsonUtility.FromJson<State>(PlayerPrefs.GetString("Renegade.History."+worldId,""))??new State();}catch{Data=new State();}if(Data.sects.Count==0)foreach(string n in foundingSects)Data.sects.Add(new Sect{name=n});}
private void Update(){var clock=WorldCultivationClock.Instance;if(clock==null)return;int target=(int)Math.Min(int.MaxValue,clock.Year);for(int i=0;i<20&&Data.year<target;i++)Step(); }
private void Record(string kind,string subject){var e=new Chronicle{year=Data.year,kind=kind,subject=subject};Data.history.Add(e);EventOccurred?.Invoke(e);}
private void Step(){int y=++Data.year;var rng=new System.Random(y);foreach(var p in Data.people)if(p.death==y)Record("death",p.id);foreach(var s in Data.sects){if(s.fallen)continue;int births=rng.Next(1,4);for(int i=0;i<births;i++){var parents=Data.people.FindAll(p=>p.birth<=y-18&&p.death>y);string id=s.name+":"+y+":"+i;Data.people.Add(new Person{id=id,parent=parents.Count>0?parents[rng.Next(parents.Count)].id:"",birth=y,death=y+rng.Next(55,90)});Record("birth",id);}s.population=Math.Max(0,s.population+births-rng.Next(0,5));s.power=Math.Max(0,s.power+rng.Next(-3,5));}
if(y%15==0){var alive=Data.sects.FindAll(s=>!s.fallen);if(alive.Count>=2){var a=alive[0];var b=alive[1];Record("war",a.name+" / "+b.name);var loser=a.power>=b.power?b:a;loser.population=Math.Max(0,loser.population-25);loser.power=Math.Max(0,loser.power-10);}}
foreach(var s in Data.sects)if(!s.fallen&&s.population==0){s.fallen=true;Record("collapse",s.name);}Save();}
public void Save(){PlayerPrefs.SetString("Renegade.History."+worldId,JsonUtility.ToJson(Data));}
private void OnApplicationQuit(){Save();PlayerPrefs.Save();}
}}