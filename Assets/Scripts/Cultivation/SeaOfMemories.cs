using System;
using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(PersonalDao),typeof(CultivationProgression))]
public sealed class SeaOfMemories:MonoBehaviour {
[Serializable] public class Memory {public string id,tag,title;public bool inspected;public float distortion;}
[Serializable] public class Archive {public List<Memory> memories=new List<Memory>();public List<string> conclusions=new List<string>();public string theory,interpretation;public List<string> syntheses=new List<string>();}
[SerializeField] private string persistentId;
[SerializeField] private bool playerInput=true;
private Archive archive=new Archive();
private readonly HashSet<int> selected=new HashSet<int>();
private GameObject world;
private Camera innerCamera;
private Camera outerCamera;
private bool outerEnabled;
private Vector2 scroll;
private readonly List<Transform> orbs=new List<Transform>();
private LineRenderer links;
private GameObject replay;
private float replayUntil;
private float yaw;
private RecordedMemoryPlayer recorded;
private int replayIndex=-1;
private readonly HashSet<string> chosenConclusions=new HashSet<string>();
public void DistortMemories(float amount){if(amount<=0||float.IsNaN(amount))return;foreach(var m in archive.memories)m.distortion=Mathf.Clamp01(m.distortion+amount);Save();}
public bool RestoreMemory(int i){if(!IsInside||i<0||i>=archive.memories.Count||archive.memories[i].distortion<=0)return false;var qi=GetComponent<QiResource>();if(qi==null||!qi.TrySpend(10))return false;archive.memories[i].distortion=Mathf.Max(0,archive.memories[i].distortion-.2f);Save();return true;}
public bool HasSynthesis(string domainId)=>archive.syntheses!=null&&archive.syntheses.Contains(domainId);
[SerializeField] private MemoryReplayDefinition[] replayDefinitions;
public string Interpretation=>archive.interpretation;
public bool IsInside=>world!=null;
public bool HasTheory=>!string.IsNullOrEmpty(archive.theory)&&archive.conclusions.Count>0;
public string Theory=>archive.theory;
public void Record(string id,string tag,string title){
if(string.IsNullOrWhiteSpace(id)||archive.memories.Exists(m=>m.id==id))return;
archive.memories.Add(new Memory{id=id,tag=tag,title=title});GetComponent<MemoryRecorder>()?.Capture(id,tag);Save();}
private void Awake(){if(!string.IsNullOrWhiteSpace(persistentId)){try{archive=JsonUtility.FromJson<Archive>(PlayerPrefs.GetString("Renegade.Memories."+persistentId,"{}"))??new Archive();}catch(Exception){archive=new Archive();}if(archive.memories==null)archive.memories=new List<Memory>();if(archive.conclusions==null)archive.conclusions=new List<string>();}}
public void Save(){if(string.IsNullOrWhiteSpace(persistentId))return;PlayerPrefs.SetString("Renegade.Memories."+persistentId,JsonUtility.ToJson(archive));PlayerPrefs.Save();}
public bool Enter(){
var med=GetComponent<MeditationController>();if(IsInside||med==null||!med.IsMeditating)return false;
world=new GameObject("Inner world");world.transform.position=new Vector3(0,10000,0);
outerCamera=Camera.main;if(outerCamera!=null){outerEnabled=outerCamera.enabled;outerCamera.enabled=false;}
var cam=new GameObject("Inner camera");cam.transform.SetParent(world.transform,false);cam.transform.localPosition=new Vector3(0,3,-12);cam.transform.localRotation=Quaternion.Euler(12,0,0);innerCamera=cam.AddComponent<Camera>();innerCamera.clearFlags=CameraClearFlags.SolidColor;innerCamera.backgroundColor=new Color(.025f,.035f,.09f);innerCamera.farClipPlane=60;
for(int i=0;i<archive.memories.Count;i++){var orb=GameObject.CreatePrimitive(PrimitiveType.Sphere);orb.name=archive.memories[i].title;orb.transform.SetParent(world.transform,false);float a=i*2.39996f;float radius=3+Mathf.Sqrt(i)*1.5f;orb.transform.localPosition=new Vector3(Mathf.Cos(a)*radius,1.5f,Mathf.Sin(a)*radius);orbs.Add(orb.transform);orb.transform.localScale=Vector3.one*.45f;Destroy(orb.GetComponent<Collider>());}
var line=new GameObject("Memory connections");line.transform.SetParent(world.transform,false);links=line.AddComponent<LineRenderer>();links.startWidth=.035f;links.endWidth=.035f;links.startColor=Color.cyan;links.endColor=Color.cyan;links.positionCount=0;yaw=0;selected.Clear();return true;}
public void Exit(){if(world!=null)Destroy(world);world=null;orbs.Clear();links=null;replay=null;recorded=null;replayIndex=-1;if(outerCamera!=null)outerCamera.enabled=outerEnabled;selected.Clear();}
private void Update(){var med=GetComponent<MeditationController>();if(IsInside&&(med==null||!med.IsMeditating)){Exit();return;}if(playerInput&&Input.GetKeyDown(KeyCode.I)){if(IsInside)Exit();else Enter();}
if(!IsInside||!playerInput)return;
if(Input.GetKeyDown(KeyCode.Escape)){Exit();return;}
if(Input.GetMouseButton(1))yaw+=Input.GetAxis("Mouse X")*3;
innerCamera.transform.rotation=Quaternion.Euler(12,yaw,0);
Vector3 forward=Quaternion.Euler(0,yaw,0)*Vector3.forward;
Vector3 right=Quaternion.Euler(0,yaw,0)*Vector3.right;
Vector3 p=innerCamera.transform.localPosition+(forward*Input.GetAxisRaw("Vertical")+right*Input.GetAxisRaw("Horizontal"))*4*Time.deltaTime;
p.y=3;innerCamera.transform.localPosition=Vector3.ClampMagnitude(p,Mathf.Max(18,5+Mathf.Sqrt(orbs.Count)*2));
if(Input.GetKeyDown(KeyCode.E)){int nearest=-1;float distance=4;for(int i=0;i<orbs.Count;i++){float d=Vector3.Distance(innerCamera.transform.position,orbs[i].position);if(d<distance){distance=d;nearest=i;}}if(nearest>=0){if(!selected.Add(nearest))selected.Remove(nearest);Replay(nearest);}}
var indices=new List<int>(selected);indices.Sort();links.positionCount=indices.Count;for(int i=0;i<indices.Count;i++)if(indices[i]<orbs.Count)links.SetPosition(i,orbs[indices[i]].position);
if(replay!=null&&recorded==null&&Time.time>=replayUntil)Destroy(replay);
}
private void Replay(int i){
if(replay!=null)Destroy(replay);recorded=null;replayIndex=i;
var clip=GetComponent<MemoryRecorder>()?.Load(archive.memories[i].id);
if(clip!=null&&clip.frames.Count>=2){replay=new GameObject("Recorded memory");replay.transform.SetParent(world.transform,false);replay.transform.position=orbs[i].position+Vector3.up*2;recorded=replay.AddComponent<RecordedMemoryPlayer>();recorded.Clarity=1-archive.memories[i].distortion;recorded.Open(clip);return;}
if(replayDefinitions==null)return;
foreach(var def in replayDefinitions){if(def==null||def.prefab==null||def.experienceTag!=archive.memories[i].tag)continue;replay=Instantiate(def.prefab,orbs[i].position+Vector3.up*2,Quaternion.identity,world.transform);replayUntil=Time.time+Mathf.Max(1,def.duration);break;}
}
public bool Supports(string domainId){var e=DomainCatalog.Find(domainId);if(e==null||selected.Count<2)return false;var tags=new HashSet<string>();foreach(int i in selected){if(i<0||i>=archive.memories.Count||archive.memories[i].distortion>=.6f||!archive.memories[i].inspected)return false;var t=archive.memories[i].tag;if(Array.IndexOf(e.Experiences,t)>=0)tags.Add(t);}return tags.Count>=2;}
public bool Deduce(string domainId,string interpretation){
if(!IsInside||!Supports(domainId))return false;var e=DomainCatalog.Find(domainId);if(Array.IndexOf(e.Interpretations,interpretation)<0)return false;
var ids=new List<string>();foreach(int i in selected)if(Array.IndexOf(e.Experiences,archive.memories[i].tag)>=0)ids.Add(archive.memories[i].id);ids.Sort(StringComparer.Ordinal);string key=domainId+":"+string.Join("|",ids);if(archive.conclusions.Contains(key))return false;
archive.conclusions.Add(key);archive.theory=domainId;archive.interpretation=interpretation;GetComponent<DomainInsight>().Observe(e.Content,"deduction:"+key,.2f);GetComponent<PersonalDao>().RecordDeduction(domainId,interpretation);Save();GetComponent<DaoPractice>()?.Save();return true;}
public bool Synthesize(string domainId){
if(!IsInside||HasSynthesis(domainId))return false;
int count=0;var evidence=new HashSet<string>();foreach(var c in archive.conclusions)if(chosenConclusions.Contains(c)&&c.StartsWith(domainId+":",StringComparison.Ordinal)){count++;foreach(var id in c.Substring(domainId.Length+1).Split('|'))evidence.Add(id);}
if(count<2||evidence.Count<3)return false;if(archive.syntheses==null)archive.syntheses=new List<string>();archive.syntheses.Add(domainId);Save();return true;}
private void OnGUI(){if(!IsInside||!playerInput)return;GUILayout.BeginArea(new Rect(15,15,350,Mathf.Max(100,Screen.height-30)),GUI.skin.box);GUILayout.Label("Sea of Memories | WASD move, RMB look, E inspect, I return");if(recorded!=null&&recorded.Controls()&&replayIndex>=0&&!archive.memories[replayIndex].inspected){archive.memories[replayIndex].inspected=true;Save();}
scroll=GUILayout.BeginScrollView(scroll);for(int i=0;i<archive.memories.Count;i++){if(GUILayout.Button("Replay: "+archive.memories[i].title))Replay(i);
if(archive.memories[i].distortion>0&&GUILayout.Button($"Restore memory ({archive.memories[i].distortion:P0} distorted, 10 Qi)"))RestoreMemory(i);
bool old=selected.Contains(i);bool now=GUILayout.Toggle(old,archive.memories[i].title+" ("+archive.memories[i].tag+")");if(now)selected.Add(i);else selected.Remove(i);}
foreach(var e in DomainCatalog.All)if(Supports(e.Id)){GUILayout.Label(e.Name);foreach(var interpretation in e.Interpretations)if(GUILayout.Button(interpretation))Deduce(e.Id,interpretation);}
GUILayout.Label("Deduction tree: select conclusions");
foreach(var c in archive.conclusions){bool old=chosenConclusions.Contains(c);bool now=GUILayout.Toggle(old,c);if(now)chosenConclusions.Add(c);else chosenConclusions.Remove(c);}
foreach(var e in DomainCatalog.All)if(!HasSynthesis(e.Id)&&archive.conclusions.Exists(c=>c.StartsWith(e.Id+":",StringComparison.Ordinal))&&GUILayout.Button("Synthesize "+e.Name))Synthesize(e.Id);
GUILayout.Label("Current theory: "+Theory);GUILayout.EndScrollView();if(GUILayout.Button("Return to body"))Exit();GUILayout.EndArea();}
private void OnDisable()=>Exit();
}}
