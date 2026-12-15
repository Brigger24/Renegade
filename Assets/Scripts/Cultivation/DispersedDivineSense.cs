using System.Collections.Generic;
using UnityEngine;
namespace Renegade.Cultivation {
[RequireComponent(typeof(SpiritualDevelopment),typeof(QiResource),typeof(PersonalDao))]
public sealed class DispersedDivineSense:MonoBehaviour {
private readonly List<SettlementHistory> anchors=new List<SettlementHistory>();
public IReadOnlyList<SettlementHistory> Anchors=>anchors;
public bool Attach(SettlementHistory site){int realm=(int)GetComponent<CultivationProgression>().CurrentRealm;if(site==null||realm<4||anchors.Count>=realm-3||anchors.Contains(site)||Vector3.Distance(transform.position,site.transform.position)>GetComponent<SpiritualDevelopment>().DivineSenseRadius*realm)return false;anchors.Add(site);return true;}
public void Detach(SettlementHistory site)=>anchors.Remove(site);
private void Update(){anchors.RemoveAll(a=>a==null);if(anchors.Count>0&&!GetComponent<QiResource>().TrySpend(anchors.Count*.2f*Time.deltaTime))anchors.Clear();}
public bool Observe(SettlementHistory site,string tag){return anchors.Contains(site)&&site.Observe(GetComponent<PersonalDao>(),tag);}
}}