using System.Collections.Generic;
using UnityEngine;

namespace Renegade.Cultivation
{
    [RequireComponent(typeof(CultivationProgression))]
    public sealed class DomainInsight : MonoBehaviour
    {
        private readonly Dictionary<CultivationContent,float> insight=new Dictionary<CultivationContent,float>();
        private readonly HashSet<string> witnessed=new HashSet<string>();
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
        public bool Comprehend(CultivationContent domain)
        {
            if(domain==null || domain.kind!=ContentKind.Domain || GetInsight(domain)<1 || ActiveDomain!=null || (int)GetComponent<CultivationProgression>().CurrentRealm<(int)domain.minimumRealm)return false;
            ActiveDomain=domain; return true;
        }
    }
}
