using System.Collections.Generic;
using UnityEngine;

namespace Renegade.Cultivation
{
    [RequireComponent(typeof(CultivationProgression))]
    public sealed class DomainInsight : MonoBehaviour
    {
        private readonly Dictionary<CultivationContent,float> insight=new Dictionary<CultivationContent,float>();
        private readonly HashSet<string> witnessed=new HashSet<string>();
        [System.Serializable] public class SaveData { public string active; public List<string> ids=new List<string>(); public List<float> values=new List<float>(); public List<string> witnessed=new List<string>(); }
        public SaveData Capture(){var s=new SaveData();s.active=ActiveDomain?.id;foreach(var e in insight){s.ids.Add(e.Key.id);s.values.Add(e.Value);}s.witnessed.AddRange(witnessed);return s;}
        public void Restore(SaveData s){if(s==null)return;insight.Clear();witnessed.Clear();ActiveDomain=null;for(int i=0;i<System.Math.Min(s.ids.Count,s.values.Count);i++){var e=DomainCatalog.Find(s.ids[i]);if(e!=null)insight[e.Content]=Mathf.Clamp01(s.values[i]);}foreach(var id in s.witnessed)witnessed.Add(id);var a=DomainCatalog.Find(s.active);if(a!=null&&GetInsight(a.Content)>=1)ActiveDomain=a.Content;}
        public CultivationContent ActiveDomain {get;private set;}
        public float GetInsight(CultivationContent domain)=>domain!=null && insight.TryGetValue(domain,out float value)?value:0;
        // World events supply stable, unique IDs; repeated events do not grant insight.
        public bool Observe(CultivationContent domain,string eventId,float amount)
        {
            if(domain==null || domain.kind!=ContentKind.Domain || string.IsNullOrWhiteSpace(eventId) || amount<=0 || float.IsNaN(amount))return false;
            if(!witnessed.Add(domain.id+":"+eventId))return false;
            insight[domain]=Mathf.Clamp01(GetInsight(domain)+amount);
            return true;
        }
        internal void ApplyReconstruction(string id){var entry=DomainCatalog.Find(id);if(entry!=null&&GetComponent<CultivationProgression>().CurrentRealm==CultivationRealm.Ascendant&&GetInsight(entry.Content)>=1)ActiveDomain=entry.Content;}
        public bool Comprehend(CultivationContent domain)
        {
            if(domain==null || domain.kind!=ContentKind.Domain || GetInsight(domain)<1 || ActiveDomain!=null || (int)GetComponent<CultivationProgression>().CurrentRealm<(int)domain.minimumRealm)return false;
            var sea=GetComponent<SeaOfMemories>();if(sea!=null&&!sea.HasSynthesis(domain.id))return false;
            ActiveDomain=domain; return true;
        }
    }
}
