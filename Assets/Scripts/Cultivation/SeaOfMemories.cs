using System;
using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(PersonalDao),typeof(CultivationProgression))]
public sealed class SeaOfMemories:MonoBehaviour {
[Serializable] public class Memory {public string id,tag,title;}
[Serializable] public class Archive {public List<Memory> memories=new List<Memory>();public List<string> conclusions=new List<string>();public string theory;}
[SerializeField] private string persistentId;
[SerializeField] private bool playerInput=true;
private Archive archive=new Archive();
private readonly HashSet<int> selected=new HashSet<int>();
private GameObject world;
private Camera innerCamera;
private Camera outerCamera;
private bool outerEnabled;
private Vector2 scroll;
public bool IsInside=>world!=null;
public bool HasTheory=>!string.IsNullOrEmpty(archive.theory);
public string Theory=>archive.theory;
public void Record(string id,string tag,string title){
if(string.IsNullOrWhiteSpace(id)||archive.memories.Exists(m=>m.id==id))return;
archive.memories.Add(new Memory{id=id,tag=tag,title=title});Save();}
private void Awake(){if(!string.IsNullOrWhiteSpace(persistentId)){try{archive=JsonUtility.FromJson<Archive>(PlayerPrefs.GetString("Renegade.Memories."+persistentId,"{}"))??new Archive();}catch(Exception){archive=new Archive();}if(archive.memories==null)archive.memories=new List<Memory>();if(archive.conclusions==null)archive.conclusions=new List<string>();}}
public void Save(){if(string.IsNullOrWhiteSpace(persistentId))return;PlayerPrefs.SetString("Renegade.Memories."+persistentId,JsonUtility.ToJson(archive));PlayerPrefs.Save();}
public bool Enter(){
var med=GetComponent<MeditationController>();if(IsInside||med==null||!med.IsMeditating)return false;
world=new GameObject("Inner world");world.transform.position=new Vector3(0,10000,0);
outerCamera=Camera.main;if(outerCamera!=null){outerEnabled=outerCamera.enabled;outerCamera.enabled=false;}
var cam=new GameObject("Inner camera");cam.transform.SetParent(world.transform,false);cam.transform.localPosition=new Vector3(0,3,-12);cam.transform.localRotation=Quaternion.Euler(12,0,0);innerCamera=cam.AddComponent<Camera>();innerCamera.clearFlags=CameraClearFlags.SolidColor;innerCamera.backgroundColor=new Color(.025f,.035f,.09f);innerCamera.farClipPlane=60;
for(int i=0;i<Mathf.Min(archive.memories.Count,24);i++){var orb=GameObject.CreatePrimitive(PrimitiveType.Sphere);orb.name=archive.memories[i].title;orb.transform.SetParent(world.transform,false);float a=i*2.39996f;orb.transform.localPosition=new Vector3(Mathf.Cos(a)*4,1+i%3,Mathf.Sin(a)*4);orb.transform.localScale=Vector3.one*.45f;Destroy(orb.GetComponent<Collider>());}
selected.Clear();return true;}
public void Exit(){if(world!=null)Destroy(world);world=null;if(outerCamera!=null)outerCamera.enabled=outerEnabled;selected.Clear();}
private void Update(){var med=GetComponent<MeditationController>();if(IsInside&&(med==null||!med.IsMeditating)){Exit();return;}if(playerInput&&Input.GetKeyDown(KeyCode.I)){if(IsInside)Exit();else Enter();}}
public bool Supports(string domainId){var e=DomainCatalog.Find(domainId);if(e==null||selected.Count<2)return false;var tags=new HashSet<string>();foreach(int i in selected){if(i<0||i>=archive.memories.Count)return false;var t=archive.memories[i].tag;if(Array.IndexOf(e.Experiences,t)>=0)tags.Add(t);}return tags.Count>=2;}
public bool Deduce(string domainId,string interpretation){
if(!IsInside||!Supports(domainId))return false;var e=DomainCatalog.Find(domainId);if(Array.IndexOf(e.Interpretations,interpretation)<0)return false;
var ids=new List<string>();foreach(int i in selected)ids.Add(archive.memories[i].id);ids.Sort(StringComparer.Ordinal);string key=domainId+":"+string.Join("|",ids);if(archive.conclusions.Contains(key))return false;
archive.conclusions.Add(key);archive.theory=domainId;GetComponent<DomainInsight>().Observe(e.Content,"deduction:"+key,.2f);GetComponent<PersonalDao>().RecordDeduction(domainId,interpretation);Save();GetComponent<DaoPractice>()?.Save();return true;}
private void OnGUI(){if(!IsInside||!playerInput)return;GUILayout.BeginArea(new Rect(15,15,350,Mathf.Max(100,Screen.height-30)),GUI.skin.box);GUILayout.Label("Sea of Memories");scroll=GUILayout.BeginScrollView(scroll);for(int i=0;i<archive.memories.Count;i++){bool old=selected.Contains(i);bool now=GUILayout.Toggle(old,archive.memories[i].title+" ("+archive.memories[i].tag+")");if(now)selected.Add(i);else selected.Remove(i);}
foreach(var e in DomainCatalog.All)if(Supports(e.Id)){GUILayout.Label(e.Name);foreach(var interpretation in e.Interpretations)if(GUILayout.Button(interpretation))Deduce(e.Id,interpretation);}
GUILayout.Label("Current theory: "+Theory);GUILayout.EndScrollView();if(GUILayout.Button("Return to body"))Exit();GUILayout.EndArea();}
private void OnDisable()=>Exit();
}}
