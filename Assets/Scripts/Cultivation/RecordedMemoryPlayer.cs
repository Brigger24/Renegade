using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
public sealed class RecordedMemoryPlayer:MonoBehaviour {
private MemoryRecorder.Clip clip;
private readonly Dictionary<string,GameObject> actors=new Dictionary<string,GameObject>();
private Vector3 origin;
private float time;
private bool playing;
private readonly Dictionary<string,GameObject> gear=new Dictionary<string,GameObject>();
private readonly Dictionary<string,string> gearIds=new Dictionary<string,string>();
private readonly Dictionary<int,GameObject> effects=new Dictionary<int,GameObject>();
private readonly HashSet<int> sounded=new HashSet<int>();
private string subtitle;
private Light memoryLight;
public float Clarity {get;set;}=1;
public float Duration=>clip==null||clip.frames.Count==0?0:clip.frames[clip.frames.Count-1].time;
public bool Inspected {get;private set;}
public bool Open(MemoryRecorder.Clip value){
if(value==null||value.frames.Count<2)return false;clip=value;foreach(var f in clip.frames)if(f.poses.Count>0){origin=f.poses[0].position;break;}playing=true;var light=new GameObject("Memory light");light.transform.SetParent(transform,false);light.transform.localPosition=Vector3.up*5;memoryLight=light.AddComponent<Light>();memoryLight.type=LightType.Point;memoryLight.range=25;Render();return true;}
private void Update(){if(clip==null||!playing)return;time=Mathf.Min(Duration,time+Time.unscaledDeltaTime);Render();if(time>=Duration)playing=false;}
private GameObject Actor(MemoryRecorder.Pose p){
if(actors.TryGetValue(p.id,out var obj))return obj;
var prefab=string.IsNullOrEmpty(p.resource)?null:Resources.Load<GameObject>(p.resource);
if(prefab!=null){var holder=new GameObject("Inactive replay staging");holder.SetActive(false);obj=Instantiate(prefab,holder.transform);foreach(var mb in obj.GetComponentsInChildren<MonoBehaviour>(true))mb.enabled=false;foreach(var c in obj.GetComponentsInChildren<Collider>(true))c.enabled=false;foreach(var rb in obj.GetComponentsInChildren<Rigidbody>(true)){rb.isKinematic=true;rb.detectCollisions=false;}foreach(var a in obj.GetComponentsInChildren<AudioSource>(true))a.enabled=false;foreach(var c in obj.GetComponentsInChildren<Camera>(true))c.enabled=false;obj.transform.SetParent(transform,false);Destroy(holder);}
else {obj=GameObject.CreatePrimitive(PrimitiveType.Capsule);obj.transform.SetParent(transform,false);Destroy(obj.GetComponent<Collider>());}
actors[p.id]=obj;return obj;}
private void Render(){if(clip==null)return;int i=0;while(i+1<clip.frames.Count&&clip.frames[i+1].time<=time)i++;var a=clip.frames[i];var b=clip.frames[Mathf.Min(i+1,clip.frames.Count-1)];float t=Mathf.InverseLerp(a.time,b.time,time);foreach(var obj in actors.Values)obj.SetActive(false);foreach(var p in a.poses){var q=b.poses.Find(x=>x.id==p.id)??p;var obj=Actor(p);obj.SetActive(true);obj.transform.localPosition=Vector3.Lerp(p.position,q.position,t)-origin;obj.transform.localRotation=Quaternion.Slerp(p.rotation,q.rotation,t);var anim=obj.GetComponentInChildren<Animator>();if(anim!=null&&anim.layerCount>0&&anim.HasState(0,p.animation)){anim.speed=0;anim.Play(p.animation,0,p.animation==q.animation?Mathf.Lerp(p.normalizedTime,q.normalizedTime,t):p.normalizedTime);anim.Update(0);}
if(p.faces!=null)foreach(var face in p.faces)foreach(var mesh in obj.GetComponentsInChildren<SkinnedMeshRenderer>())if(mesh.name==face.path&&mesh.sharedMesh!=null)for(int j=0;j<Mathf.Min(face.weights.Length,mesh.sharedMesh.blendShapeCount);j++)mesh.SetBlendShapeWeight(j,face.weights[j]);
if(!gearIds.TryGetValue(p.id,out var old)||old!=p.equipment){if(gear.TryGetValue(p.id,out var previous)&&previous!=null)Destroy(previous);gearIds[p.id]=p.equipment;var prefab=string.IsNullOrEmpty(p.equipment)?null:Resources.Load<GameObject>(p.equipment);if(prefab!=null)gear[p.id]=Instantiate(prefab,obj.transform,false);}
}if(memoryLight!=null){memoryLight.color=Color.Lerp(a.ambient,a.fog,a.fogEnabled ? .35f : 0);memoryLight.intensity=Clarity*2;}RenderCues();}
private void RenderCues(){
subtitle="";if(clip.cues==null)return;
for(int i=0;i<clip.cues.Count;i++){var c=clip.cues[i];bool active=time>=c.time&&time<c.time+c.duration;
if(!active){if(effects.TryGetValue(i,out var old)&&old!=null)Destroy(old);effects.Remove(i);sounded.Remove(i);continue;}
if(c.kind=="dialogue")subtitle=c.text;
if((c.kind=="audio"||c.kind=="dialogue")&&playing&&sounded.Add(i)&&!string.IsNullOrEmpty(c.resource)){var audio=Resources.Load<AudioClip>(c.resource);if(audio!=null){var node=new GameObject("Memory audio");node.transform.SetParent(transform,false);node.transform.localPosition=c.position-origin;var source=node.AddComponent<AudioSource>();source.clip=audio;source.volume=Clarity;source.time=Mathf.Clamp(time-c.time,0,Mathf.Max(0,audio.length-.01f));source.Play();Destroy(node,Mathf.Max(.1f,audio.length-source.time));}}
if((c.kind=="vfx"||c.kind=="environment"||c.kind=="weather")&&!effects.ContainsKey(i)&&!string.IsNullOrEmpty(c.resource)){var prefab=Resources.Load<GameObject>(c.resource);if(prefab!=null){var obj=Instantiate(prefab,transform);obj.transform.localPosition=c.position-origin;effects[i]=obj;}}
}}
public bool Controls(){if(clip==null)return false;GUILayout.Label(subtitle);GUILayout.Label($"Clarity {Clarity:P0}");GUILayout.Label($"Replay {time:F1} / {Duration:F1} s");float seek=GUILayout.HorizontalSlider(time,0,Duration);if(!Mathf.Approximately(seek,time)){time=seek;Render();}if(GUILayout.Button(playing?"Pause":"Play")){if(time>=Duration)time=0;playing=!playing;}if(Mathf.Abs(time-clip.eventTime)<=1.5f&&GUILayout.Button("Examine this moment")){Inspected=true;playing=false;}return Inspected;}
}}
