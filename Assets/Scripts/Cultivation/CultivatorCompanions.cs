using UnityEngine;
using System.Collections.Generic;
namespace Renegade.Cultivation {
[RequireComponent(typeof(QiResource),typeof(CultivationProgression))]
public sealed class CultivatorCompanions:MonoBehaviour {
[SerializeField] private GameObject clonePrefab,avatarPrefab;
private readonly List<GameObject> summons=new List<GameObject>();
public bool Summon(bool avatar){summons.RemoveAll(x=>x==null);int realm=(int)GetComponent<CultivationProgression>().CurrentRealm;var prefab=avatar?avatarPrefab:clonePrefab;if(prefab==null||realm<(avatar?6:4)||summons.Count>=2||!GetComponent<QiResource>().TrySpend(avatar?40:20))return false;summons.Add(Instantiate(prefab,transform.position+transform.right*2,transform.rotation));return true;}
private void Update(){summons.RemoveAll(x=>x==null);if(summons.Count>0&&!GetComponent<QiResource>().TrySpend(summons.Count*Time.deltaTime))Dismiss();}
public void Dismiss(){foreach(var s in summons)if(s!=null)Destroy(s);summons.Clear();}
private void OnDisable()=>Dismiss();
}}