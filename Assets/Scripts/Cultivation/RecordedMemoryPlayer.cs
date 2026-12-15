using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
public sealed class RecordedMemoryPlayer:MonoBehaviour {
private MemoryRecorder.Clip clip;
private readonly Dictionary<string,GameObject> actors=new Dictionary<string,GameObject>();
private Vector3 origin;
private float time;
private bool playing;
public float Duration=>clip==null||clip.frames.Count==0?0:clip.frames[clip.frames.Count-1].time;
public bool Inspected {get;private set;}
public bool Open(MemoryRecorder.Clip value){
if(value==null||value.frames.Count<2)return false;clip=value;foreach(var f in clip.frames)if(f.poses.Count>0){origin=f.poses[0].position;break;}playing=true;Render();return true;}
private void Update(){if(clip==null||!playing)return;time=Mathf.Min(Duration,time+Time.unscaledDeltaTime);Render();if(time>=Duration)playing=false;}
private GameObject Actor(MemoryRecorder.Pose p){
if(actors.TryGetValue(p.id,out var obj))return obj;
var prefab=string.IsNullOrEmpty(p.resource)?null:Resources.Load<GameObject>(p.resource);
if(prefab!=null){var holder=new GameObject("Inactive replay staging");holder.SetActive(false);obj=Instantiate(prefab,holder.transform);foreach(var mb in obj.GetComponentsInChildren<MonoBehaviour>(true))mb.enabled=false;foreach(var c in obj.GetComponentsInChildren<Collider>(true))c.enabled=false;foreach(var rb in obj.GetComponentsInChildren<Rigidbody>(true)){rb.isKinematic=true;rb.detectCollisions=false;}foreach(var a in obj.GetComponentsInChildren<AudioSource>(true))a.enabled=false;foreach(var c in obj.GetComponentsInChildren<Camera>(true))c.enabled=false;obj.transform.SetParent(transform,false);Destroy(holder);}
else {obj=GameObject.CreatePrimitive(PrimitiveType.Capsule);obj.transform.SetParent(transform,false);Destroy(obj.GetComponent<Collider>());}
actors[p.id]=obj;return obj;}
private void Render(){if(clip==null)return;int i=0;while(i+1<clip.frames.Count&&clip.frames[i+1].time<=time)i++;var a=clip.frames[i];var b=clip.frames[Mathf.Min(i+1,clip.frames.Count-1)];float t=Mathf.InverseLerp(a.time,b.time,time);foreach(var obj in actors.Values)obj.SetActive(false);foreach(var p in a.poses){var q=b.poses.Find(x=>x.id==p.id)??p;var obj=Actor(p);obj.SetActive(true);obj.transform.localPosition=Vector3.Lerp(p.position,q.position,t)-origin;obj.transform.localRotation=Quaternion.Slerp(p.rotation,q.rotation,t);var anim=obj.GetComponentInChildren<Animator>();if(anim!=null&&anim.layerCount>0&&anim.HasState(0,p.animation)){anim.speed=0;anim.Play(p.animation,0,p.animation==q.animation?Mathf.Lerp(p.normalizedTime,q.normalizedTime,t):p.normalizedTime);anim.Update(0);}}}
public bool Controls(){if(clip==null)return false;GUILayout.Label($"Replay {time:F1} / {Duration:F1} s");float seek=GUILayout.HorizontalSlider(time,0,Duration);if(!Mathf.Approximately(seek,time)){time=seek;Render();}if(GUILayout.Button(playing?"Pause":"Play")){if(time>=Duration)time=0;playing=!playing;}if(Mathf.Abs(time-clip.eventTime)<=1.5f&&GUILayout.Button("Examine this moment")){Inspected=true;playing=false;}return Inspected;}
}}
