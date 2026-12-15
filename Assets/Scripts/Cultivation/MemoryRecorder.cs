using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace Renegade.Cultivation {
public sealed class MemoryRecorder:MonoBehaviour {
[Serializable] public class Cue {public float time,duration;public string kind,resource,text;public Vector3 position;}
[Serializable] public class Face {public string path;public float[] weights;}
[Serializable] public class Pose {public string id,resource;public Vector3 position;public Quaternion rotation;public List<Face> faces=new List<Face>();public string equipment;public int animation;public float normalizedTime;}
[Serializable] public class Frame {public float time;public Color ambient,fog;public bool fogEnabled;public float fogDensity;public List<Pose> poses=new List<Pose>();}
[Serializable] public class Clip {public string id,tag;public float eventTime;public List<Cue> cues=new List<Cue>();public List<Frame> frames=new List<Frame>();}
private class Pending {public Clip clip;public float start,end;}
[SerializeField] private string persistentId="player";
[SerializeField] private float radius=40;
private readonly List<Frame> buffer=new List<Frame>();
private readonly List<Pending> pending=new List<Pending>();
private float next;
private readonly List<Cue> cues=new List<Cue>();
public void RecordCue(string kind,string resource,string text,Vector3 position,float duration=3){if(GetComponent<SeaOfMemories>()?.IsInside==true)return;cues.Add(new Cue{time=Time.unscaledTime,kind=kind,resource=resource,text=text,position=position,duration=Mathf.Clamp(duration,.1f,60)});}

private string PathFor(string id){return Path.Combine(Application.persistentDataPath,"MemoryClips",Hash128.Compute(persistentId+":"+id).ToString()+".json");}
private void LateUpdate(){
if(Time.unscaledTime<next)return;next=Time.unscaledTime+.1f;
if(GetComponent<SeaOfMemories>()?.IsInside==true)return;
var f=new Frame{time=Time.unscaledTime,ambient=RenderSettings.ambientLight,fog=RenderSettings.fogColor,fogEnabled=RenderSettings.fog,fogDensity=RenderSettings.fogDensity};
cues.RemoveAll(c=>c.time<f.time-20);
foreach(var a in FindObjectsByType<MemoryReplayActor>(FindObjectsSortMode.None)){
if(string.IsNullOrEmpty(a.actorId)||Vector3.Distance(transform.position,a.transform.position)>radius||f.poses.Count>=64)continue;
var p=new Pose{id=a.actorId,resource=a.visualResource,position=a.transform.position,rotation=a.transform.rotation};
if(a.animator!=null&&a.animator.layerCount>0){var st=a.animator.GetCurrentAnimatorStateInfo(0);p.animation=st.fullPathHash;p.normalizedTime=st.normalizedTime;}
p.equipment=a.equipmentResource;foreach(var mesh in a.GetComponentsInChildren<SkinnedMeshRenderer>()){if(mesh.sharedMesh==null)continue;var face=new Face{path=mesh.name,weights=new float[mesh.sharedMesh.blendShapeCount]};for(int j=0;j<face.weights.Length;j++)face.weights[j]=mesh.GetBlendShapeWeight(j);p.faces.Add(face);}f.poses.Add(p);}
buffer.Add(f);while(buffer.Count>0&&buffer[0].time<f.time-20)buffer.RemoveAt(0);
for(int i=pending.Count-1;i>=0;i--){var p=pending[i];p.clip.frames.Add(f);foreach(var cue in cues)if(cue.time>=p.start&&!p.clip.cues.Contains(cue))p.clip.cues.Add(cue);if(f.time>=p.end){Write(p);pending.RemoveAt(i);}}
}
public void Capture(string id,string tag){
if(string.IsNullOrWhiteSpace(id)||pending.Exists(p=>p.clip.id==id)||File.Exists(PathFor(id)))return;
float now=Time.unscaledTime;float start=buffer.Count>0?buffer[0].time:now;
var c=new Clip{id=id,tag=tag,eventTime=now-start,frames=new List<Frame>(buffer),cues=new List<Cue>(cues)};
pending.Add(new Pending{clip=c,start=start,end=now+10});}
private void Write(Pending p){try{var c=new Clip{id=p.clip.id,tag=p.clip.tag,eventTime=p.clip.eventTime};foreach(var f in p.clip.frames)c.frames.Add(new Frame{time=f.time-p.start,poses=f.poses,ambient=f.ambient,fog=f.fog,fogEnabled=f.fogEnabled,fogDensity=f.fogDensity});foreach(var cue in p.clip.cues)c.cues.Add(new Cue{time=cue.time-p.start,duration=cue.duration,kind=cue.kind,resource=cue.resource,text=cue.text,position=cue.position});string path=PathFor(c.id);Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,JsonUtility.ToJson(c));}catch(Exception e){Debug.LogWarning(e.Message,this);}}
public Clip Load(string id){try{string p=PathFor(id);return File.Exists(p)?JsonUtility.FromJson<Clip>(File.ReadAllText(p)):null;}catch(Exception){return null;}}
private void OnDisable(){foreach(var p in pending)Write(p);pending.Clear();}
}}
