using System;
using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(PersonalDao),typeof(CultivationProgression))]
public sealed class SeaOfMemories:MonoBehaviour {
[Serializable] public class Memory {public string id,tag,title;public bool inspected;public bool significant;public float distortion;}
[Serializable] public class Archive {public List<Memory> memories=new List<Memory>();public List<string> conclusions=new List<string>();public string theory,interpretation;public string seedDomain,seedInterpretation;public int seedMemoryCount,revision;public float depth;public int depthCredits;public List<string> rewardedSources=new List<string>();public List<string> recoveryTags=new List<string>();public List<string> depthTags=new List<string>();public List<string> contemplatedDomains=new List<string>();public List<string> creditedTags=new List<string>();public List<string> revisionInterpretations=new List<string>();public List<string> revisionConclusions=new List<string>();public int attempts=3;public int freshExperiences;public bool budgetInitialized;public List<string> tried=new List<string>();public List<string> syntheses=new List<string>();}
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
private readonly List<Transform> insights=new List<Transform>();
private readonly HashSet<int> selectedInsights=new HashSet<int>();
private MemoryEnlightenment cinematic;
private bool revising;
private float nextDepth;
public bool HasSeed=>!string.IsNullOrEmpty(archive.seedDomain);
public string SeedDomain=>archive.seedDomain;
public string SeedInterpretation=>archive.seedInterpretation;
public bool IsReinterpreting=>revising;
private bool AdvancedRevision=>revising&&GetComponent<CultivationProgression>().CurrentRealm==CultivationRealm.Ascendant;
private bool DaoOnly=>HasSeed&&!revising;
public float SeedDepth=>archive.depth;
private bool CanRevise=>HasSeed&&(int)GetComponent<CultivationProgression>().CurrentRealm>=(int)CultivationRealm.SoulTransformation&&GetComponent<DomainInsight>().ActiveDomain?.id==SeedDomain&&FreshSignificantCount()>=3;
private LineRenderer links;
private GameObject replay;
private float replayUntil;
private float yaw;
private RecordedMemoryPlayer recorded;
private int replayIndex=-1;
private string verdict="Connect two or three memories and confirm.";
private string proposedDomain,proposedInterpretation;
private int domainChoice,interpretationChoice;
private readonly List<LineRenderer> edges=new List<LineRenderer>();
[SerializeField] private Material connectionMaterial;
private readonly HashSet<string> chosenConclusions=new HashSet<string>();
public void DistortMemories(float amount){if(amount<=0||float.IsNaN(amount))return;foreach(var m in archive.memories)m.distortion=Mathf.Clamp01(m.distortion+amount);Save();}
public bool RestoreMemory(int i){if(!IsInside||i<0||i>=archive.memories.Count||archive.memories[i].distortion<=0)return false;var qi=GetComponent<QiResource>();if(qi==null||!qi.TrySpend(10))return false;archive.memories[i].distortion=Mathf.Max(0,archive.memories[i].distortion-.2f);Save();return true;}
public bool HasSynthesis(string domainId)=>archive.syntheses!=null&&archive.syntheses.Contains(domainId);
[SerializeField] private MemoryReplayDefinition[] replayDefinitions;
public string Interpretation=>archive.interpretation;
public bool IsInside=>world!=null;
public bool HasTheory=>!string.IsNullOrEmpty(archive.theory)&&archive.conclusions.Count>0;
public string Theory=>archive.theory;
public void Record(string id,string tag,string title){RecordExperience(id,tag,title,null,0);}
internal bool RecordExperience(string id,string tag,string title,string source,float weight){
if(string.IsNullOrWhiteSpace(id)||string.IsNullOrWhiteSpace(tag)||archive.memories.Exists(m=>m.id==id))return false;
bool known=false;foreach(var e in DomainCatalog.All)if(Array.IndexOf(e.Experiences,tag)>=0){known=true;break;}
bool significant=!IsInside&&known&&weight>=.12f&&!string.IsNullOrWhiteSpace(source)&&!archive.rewardedSources.Contains(source);
archive.memories.Add(new Memory{id=id,tag=tag,title=title,significant=significant});
if(significant){archive.rewardedSources.Add(source);
if(HasSeed&&Array.IndexOf(DomainCatalog.Find(SeedDomain).Experiences,tag)>=0&&!archive.depthTags.Contains(source)){archive.depthTags.Add(source);archive.depthCredits=Mathf.Min(10,archive.depthCredits+1);}
if(archive.attempts<3&&!archive.recoveryTags.Contains(tag)){archive.recoveryTags.Add(tag);archive.freshExperiences++;if(archive.freshExperiences>=3){archive.attempts++;archive.freshExperiences=0;archive.recoveryTags.Clear();}}
}
GetComponent<MemoryRecorder>()?.Capture(id,tag);Save();return significant;}
private int FreshSignificantCount(){int count=0;for(int i=archive.seedMemoryCount;i<archive.memories.Count;i++)if(archive.memories[i].significant)count++;return count;}
internal bool SpendContemplation(string domain){if(!IsInside||HasSeed||archive.contemplatedDomains.Contains(domain))return false;archive.contemplatedDomains.Add(domain);Save();return true;}
private void Awake(){if(!string.IsNullOrWhiteSpace(persistentId)){try{archive=JsonUtility.FromJson<Archive>(PlayerPrefs.GetString("Renegade.Memories."+persistentId,"{}"))??new Archive();}catch(Exception){archive=new Archive();}if(archive.memories==null)archive.memories=new List<Memory>();if(archive.conclusions==null)archive.conclusions=new List<string>();}if(!archive.budgetInitialized){archive.attempts=3;archive.budgetInitialized=true;}if(archive.tried==null)archive.tried=new List<string>();if(archive.rewardedSources==null)archive.rewardedSources=new List<string>();if(archive.recoveryTags==null)archive.recoveryTags=new List<string>();if(archive.depthTags==null)archive.depthTags=new List<string>();if(archive.contemplatedDomains==null)archive.contemplatedDomains=new List<string>();if(archive.creditedTags==null)archive.creditedTags=new List<string>();if(archive.revisionInterpretations==null)archive.revisionInterpretations=new List<string>();if(archive.revisionConclusions==null)archive.revisionConclusions=new List<string>();if(!HasSeed&&archive.syntheses!=null&&archive.syntheses.Count>0){archive.seedDomain=archive.syntheses[0];archive.seedInterpretation=archive.interpretation;archive.seedMemoryCount=archive.memories.Count;}}
public void Save(){if(string.IsNullOrWhiteSpace(persistentId))return;PlayerPrefs.SetString("Renegade.Memories."+persistentId,JsonUtility.ToJson(archive));PlayerPrefs.Save();}
public bool Enter(){
var med=GetComponent<MeditationController>();if(IsInside||med==null||!med.IsMeditating)return false;
world=new GameObject("Inner world");world.transform.position=new Vector3(0,10000,0);
outerCamera=Camera.main;if(outerCamera!=null){outerEnabled=outerCamera.enabled;outerCamera.enabled=false;}
var cam=new GameObject("Inner camera");cam.transform.SetParent(world.transform,false);cam.transform.localPosition=new Vector3(0,3,-12);cam.transform.localRotation=Quaternion.Euler(12,0,0);innerCamera=cam.AddComponent<Camera>();innerCamera.clearFlags=CameraClearFlags.SolidColor;innerCamera.backgroundColor=new Color(.025f,.035f,.09f);innerCamera.farClipPlane=60;
for(int i=0;i<archive.memories.Count;i++){var orb=GameObject.CreatePrimitive(PrimitiveType.Sphere);orb.name=archive.memories[i].title;orb.transform.SetParent(world.transform,false);float a=i*2.39996f;float radius=3+Mathf.Sqrt(i)*1.5f;orb.transform.localPosition=new Vector3(Mathf.Cos(a)*radius,1.5f,Mathf.Sin(a)*radius);orbs.Add(orb.transform);orb.transform.localScale=Vector3.one*.45f;Destroy(orb.GetComponent<Collider>());}
var line=new GameObject("Memory connections");line.transform.SetParent(world.transform,false);links=line.AddComponent<LineRenderer>();links.startWidth=.035f;links.endWidth=.035f;links.startColor=Color.cyan;links.endColor=Color.cyan;links.positionCount=0;yaw=0;selected.Clear();selectedInsights.Clear();cinematic=world.AddComponent<MemoryEnlightenment>();BuildInsights();if(HasSeed)cinematic.Manifest(SeedDomain);ApplySpace();return true;}
public void Exit(){revising=false;if(world!=null)Destroy(world);world=null;edges.Clear();orbs.Clear();insights.Clear();selectedInsights.Clear();cinematic=null;links=null;replay=null;recorded=null;replayIndex=-1;if(outerCamera!=null)outerCamera.enabled=outerEnabled;selected.Clear();}
private void Update(){var med=GetComponent<MeditationController>();if(IsInside&&(med==null||!med.IsMeditating)){Exit();return;}if(playerInput&&GameInput.GetKeyDown(KeyCode.I)){if(IsInside)Exit();else Enter();}
if(!IsInside||!playerInput)return;
if(GameInput.GetKeyDown(KeyCode.Escape)){Exit();return;}
if(cinematic!=null&&cinematic.Busy)return;
if(GameInput.GetMouseButton(1))yaw+=GameInput.GetAxis("Mouse X")*3;
innerCamera.transform.rotation=Quaternion.Euler(12,yaw,0);
Vector3 forward=Quaternion.Euler(0,yaw,0)*Vector3.forward;
Vector3 right=Quaternion.Euler(0,yaw,0)*Vector3.right;
Vector3 p=innerCamera.transform.localPosition+(forward*GameInput.GetAxisRaw("Vertical")+right*GameInput.GetAxisRaw("Horizontal"))*4*Time.deltaTime;
p.y=3;innerCamera.transform.localPosition=Vector3.ClampMagnitude(p,Mathf.Max(18,5+Mathf.Sqrt(orbs.Count)*2));
if(DaoOnly)return;
if(GameInput.GetKeyDown(KeyCode.E)){int nearest=-1;float distance=4;for(int i=0;i<orbs.Count;i++){float d=Vector3.Distance(innerCamera.transform.position,orbs[i].position);if(d<distance){distance=d;nearest=i;}}if(nearest>=0){Replay(nearest);}}
if(GameInput.GetKeyDown(KeyCode.F)){int nearest=-1;float distance=4;for(int i=0;i<orbs.Count;i++){float d=Vector3.Distance(innerCamera.transform.position,orbs[i].position);if(d<distance){distance=d;nearest=i;}}int insight=-1;for(int j=0;j<insights.Count;j++){float d=Vector3.Distance(innerCamera.transform.position,insights[j].position);if(d<distance){distance=d;insight=j;}}if(insight>=0)ToggleInsight(insight);else if(nearest>=0)ToggleMemory(nearest);}
DrawConnections();
if(replay!=null&&recorded==null&&Time.time>=replayUntil)Destroy(replay);
}
private void Replay(int i){
if(replay!=null)Destroy(replay);recorded=null;replayIndex=i;
var clip=GetComponent<MemoryRecorder>()?.Load(archive.memories[i].id);
if(clip!=null&&clip.frames.Count>=2){replay=new GameObject("Recorded memory");replay.transform.SetParent(world.transform,false);replay.transform.position=orbs[i].position+Vector3.up*2;recorded=replay.AddComponent<RecordedMemoryPlayer>();recorded.Clarity=1-archive.memories[i].distortion;recorded.Open(clip);return;}
if(replayDefinitions==null)return;
foreach(var def in replayDefinitions){if(def==null||def.prefab==null||def.experienceTag!=archive.memories[i].tag)continue;replay=Instantiate(def.prefab,orbs[i].position+Vector3.up*2,Quaternion.identity,world.transform);replayUntil=Time.time+Mathf.Max(1,def.duration);break;}
}
private bool Supports(string domainId){var e=DomainCatalog.Find(domainId);if(e==null||selected.Count<2)return false;var tags=new HashSet<string>();foreach(int i in selected){if(i<0||i>=archive.memories.Count||archive.memories[i].distortion>=.6f||!archive.memories[i].inspected||!archive.memories[i].significant)return false;var t=archive.memories[i].tag;if(Array.IndexOf(e.Experiences,t)>=0)tags.Add(t);}return tags.Count>=2;}
private bool Deduce(string domainId,string interpretation){
if(!IsInside||!Supports(domainId))return false;var e=DomainCatalog.Find(domainId);if(Array.IndexOf(e.Interpretations,interpretation)<0)return false;
var ids=new List<string>();foreach(int i in selected)if(Array.IndexOf(e.Experiences,archive.memories[i].tag)>=0)ids.Add(archive.memories[i].id);ids.Sort(StringComparer.Ordinal);string key=domainId+":"+string.Join("|",ids);if(revising&&(!ids.Exists(id=>archive.memories.FindIndex(m=>m.id==id)>=archive.seedMemoryCount)||(!AdvancedRevision&&domainId!=SeedDomain)||(domainId==SeedDomain&&interpretation==SeedInterpretation)))return false;if(archive.conclusions.Contains(key))return false;
archive.conclusions.Add(key);if(revising){archive.revisionConclusions.Add(key);archive.revisionInterpretations.Add(interpretation);}else{archive.theory=domainId;archive.interpretation=interpretation;}GetComponent<DomainInsight>().Observe(e.Content,"deduction:"+key,.2f);GetComponent<PersonalDao>().RecordDeduction(domainId,interpretation);Save();GetComponent<DaoPractice>()?.Save();return true;}
private bool Synthesize(string domainId){
if(!IsInside||(!revising&&HasSynthesis(domainId)))return false;
int count=0;var evidence=new HashSet<string>();foreach(var c in archive.conclusions)if(chosenConclusions.Contains(c)&&c.StartsWith(domainId+":",StringComparison.Ordinal)){count++;foreach(var id in c.Substring(domainId.Length+1).Split('|'))evidence.Add(id);}
if(count<2||evidence.Count<3)return false;
if(revising){if((!AdvancedRevision&&domainId!=SeedDomain)||(domainId==SeedDomain&&proposedInterpretation==SeedInterpretation))return false;if(domainId!=SeedDomain&&GetComponent<DomainInsight>().GetInsight(DomainCatalog.Find(domainId).Content)<1)return false;int fresh=0;for(int i=archive.seedMemoryCount;i<archive.memories.Count;i++)if(archive.memories[i].significant&&evidence.Contains(archive.memories[i].id))fresh++;if(fresh<(GetComponent<CultivationProgression>().CurrentRealm==CultivationRealm.Ascendant?3:2))return false;return true;}if(archive.syntheses==null)archive.syntheses=new List<string>();archive.syntheses.Add(domainId);Save();return true;}
private void ToggleMemory(int i){if(selected.Contains(i))selected.Remove(i);else if(selected.Count+selectedInsights.Count<3)selected.Add(i);}
private void DrawConnections(){
var nodes=new List<Transform>();foreach(int i in selected)nodes.Add(orbs[i]);foreach(int i in selectedInsights)nodes.Add(insights[i]);int n=0;
for(int a=0;a<nodes.Count;a++)for(int b=a+1;b<nodes.Count;b++){
if(n>=edges.Count){var node=new GameObject("Proposed connection");node.transform.SetParent(world.transform,false);var line=node.AddComponent<LineRenderer>();line.positionCount=2;line.startWidth=line.endWidth=.035f;line.startColor=line.endColor=Color.cyan;if(connectionMaterial!=null)line.sharedMaterial=connectionMaterial;edges.Add(line);}
var edge=edges[n++];edge.enabled=true;edge.SetPosition(0,nodes[a].position);edge.SetPosition(1,nodes[b].position);}
for(int i=n;i<edges.Count;i++)edges[i].enabled=false;}
private void ToggleInsight(int i){if(!selectedInsights.Add(i))selectedInsights.Remove(i);else if(selected.Count+selectedInsights.Count>3)selectedInsights.Remove(i);}
private void BuildInsights(){for(int i=insights.Count;i<archive.conclusions.Count;i++){var orb=MemoryEnlightenment.Orb(world.transform,new Vector3(Mathf.Cos(i*2.4f)*5,3,Mathf.Sin(i*2.4f)*5),new Color(1,.65f,.12f),.65f);orb.name=archive.conclusions[i];insights.Add(orb);} }
private void Confirm(){
if(!IsInside||DaoOnly||selected.Count+selectedInsights.Count<2||archive.attempts<=0||cinematic.Busy)return;
var ids=new List<string>();foreach(int i in selected)ids.Add(archive.memories[i].id);ids.Sort(StringComparer.Ordinal);
foreach(int i in selectedInsights)ids.Add("conclusion:"+archive.conclusions[i]);ids.Sort(StringComparer.Ordinal);
string key=string.Join("|",ids)+":"+proposedDomain+":"+proposedInterpretation;
if(archive.tried.Contains(key)){verdict="This hypothesis has already been examined.";return;}
archive.tried.Add(key);archive.attempts--;Save();
var participants=new List<Transform>();foreach(int i in selected)participants.Add(orbs[i]);foreach(int i in selectedInsights)participants.Add(insights[i]);
bool synthesis=false,success=false;
if(selectedInsights.Count>=2&&selected.Count==0){chosenConclusions.Clear();foreach(int i in selectedInsights)if(!revising||(archive.revisionConclusions.Contains(archive.conclusions[i])&&archive.revisionInterpretations[archive.revisionConclusions.IndexOf(archive.conclusions[i])]==proposedInterpretation))chosenConclusions.Add(archive.conclusions[i]);synthesis=Synthesize(proposedDomain);success=synthesis;}
else if(selectedInsights.Count==0)success=Deduce(proposedDomain,proposedInterpretation);
if(success){foreach(var edge in edges)edge.enabled=false;verdict=synthesis?"Seed of Dao awakened.":"A new understanding was born.";if(synthesis){archive.theory=proposedDomain;archive.interpretation=proposedInterpretation;archive.seedDomain=proposedDomain;archive.seedInterpretation=proposedInterpretation;archive.seedMemoryCount=archive.memories.Count;archive.depthTags.Clear();archive.recoveryTags.Clear();archive.freshExperiences=0;if(revising){GetComponent<DomainInsight>().ApplyReconstruction(proposedDomain);if(!archive.syntheses.Contains(proposedDomain))archive.syntheses.Add(proposedDomain);archive.revision++;archive.depth*=.75f;GetComponent<PersonalDao>().ApplyReinterpretation(proposedDomain,proposedInterpretation);GetComponent<DaoPractice>()?.Save();}revising=false;archive.revisionConclusions.Clear();archive.revisionInterpretations.Clear();}var all=new List<Transform>(orbs);all.AddRange(insights);if(replay!=null)Destroy(replay);recorded=null;cinematic.Begin(participants,all,synthesis,proposedDomain,()=>{BuildInsights();ApplySpace();});}
else {verdict="No coherent new understanding emerged.";if(revising)GetComponent<CultivationInjury>()?.ApplyBacklash(.08f);}
selected.Clear();selectedInsights.Clear();Save();}
private void ApplySpace(){if(DaoOnly&&cinematic!=null){foreach(Transform child in world.transform)if(child.name.StartsWith("Dao seed ")&&child.name!="Dao seed "+SeedDomain)Destroy(child.gameObject);cinematic.Manifest(SeedDomain);}foreach(var o in orbs)o.gameObject.SetActive(!DaoOnly);foreach(var o in insights)o.gameObject.SetActive(!DaoOnly);foreach(var edge in edges)edge.enabled=false;selected.Clear();selectedInsights.Clear();}
private void BeginRevision(){if(!CanRevise||archive.attempts<=0)return;revising=true;archive.revisionConclusions.Clear();archive.revisionInterpretations.Clear();ApplySpace();Save();}
private void CancelRevision(){revising=false;archive.revisionConclusions.Clear();if(replay!=null)Destroy(replay);recorded=null;ApplySpace();Save();}
private void OnGUI(){if(!IsInside||!playerInput||cinematic==null||cinematic.Busy)return;GUILayout.BeginArea(new Rect(15,15,350,Mathf.Max(100,Screen.height-30)),GUI.skin.box);GUILayout.Label("Sea of Memories | WASD move, RMB look, E replay, F connect, I return");if(DaoOnly){GUILayout.Label("Dao space: "+SeedDomain+" / "+SeedInterpretation);GUILayout.Label($"Depth: {archive.depth:P0}");if(GUILayout.Button("Contemplate Dao (credits: "+archive.depthCredits+")")&&archive.depthCredits>0&&archive.depth<1&&Time.unscaledTime>=nextDepth){archive.depthCredits--;archive.depth=Mathf.Clamp01(archive.depth+.025f);nextDepth=Time.unscaledTime+60;Save();}if(CanRevise&&GUILayout.Button("Reinterpret Dao"))BeginRevision();if(GUILayout.Button("Return to body"))Exit();GUILayout.EndArea();return;}
if(revising&&GUILayout.Button("Abandon reinterpretation")){CancelRevision();GUILayout.EndArea();return;}
if(recorded!=null&&recorded.Controls()&&replayIndex>=0&&!archive.memories[replayIndex].inspected){archive.memories[replayIndex].inspected=true;Save();}
scroll=GUILayout.BeginScrollView(scroll);for(int i=0;i<archive.memories.Count;i++){if(GUILayout.Button("Replay: "+archive.memories[i].title))Replay(i);
if(archive.memories[i].distortion>0&&GUILayout.Button($"Restore memory ({archive.memories[i].distortion:P0} distorted, 10 Qi)"))RestoreMemory(i);
}
GUILayout.Label("Spiritual focus: "+archive.attempts+"/3");
GUILayout.Label("New experiences toward recovery: "+archive.freshExperiences+"/3");
var domains=DomainCatalog.All;var names=new string[domains.Count];for(int j=0;j<names.Length;j++)names[j]=domains[j].Name;
int oldChoice=domainChoice;domainChoice=GUILayout.SelectionGrid(domainChoice,names,3);if(oldChoice!=domainChoice)interpretationChoice=0;
var hypothesis=revising&&!AdvancedRevision?DomainCatalog.Find(SeedDomain):domains[domainChoice];interpretationChoice=Mathf.Clamp(interpretationChoice,0,hypothesis.Interpretations.Length-1);interpretationChoice=GUILayout.SelectionGrid(interpretationChoice,hypothesis.Interpretations,2);
proposedDomain=hypothesis.Id;proposedInterpretation=hypothesis.Interpretations[interpretationChoice];
GUI.enabled=archive.attempts>0&&selected.Count+selectedInsights.Count>=2;if(GUILayout.Button("Confirm connection"))Confirm();GUI.enabled=true;
if(GUILayout.Button("Clear connections")){selected.Clear();selectedInsights.Clear();}
for(int j=0;j<insights.Count;j++)if(GUILayout.Button((selectedInsights.Contains(j)?"Connected: ":"Understanding: ")+archive.conclusions[j]))ToggleInsight(j);
GUILayout.Label(verdict);
GUILayout.Label("Current theory: "+Theory);GUILayout.EndScrollView();if(GUILayout.Button("Return to body"))Exit();GUILayout.EndArea();}
private void OnDisable()=>Exit();
}}
