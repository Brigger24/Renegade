using System;
using System.Collections.Generic;
using UnityEngine;

namespace Renegade.Cultivation
{
    [RequireComponent(typeof(CultivationInventory),typeof(QiResource),typeof(CultivationProgression))]
    public sealed class TechniqueAndArtifactUser : MonoBehaviour
    {
        private readonly Dictionary<CultivationContent,float> readyAt=new Dictionary<CultivationContent,float>();
        public CultivationContent EquippedArtifact {get;private set;}
        public event Action<CultivationContent> TechniqueActivated;
        public bool Activate(CultivationContent technique)
        {
            if(GetComponent<DomainCombatBody>()?.CanUseTechnique==false)return false;
            if(technique==null || technique.kind!=ContentKind.CombatTechnique || !GetComponent<CultivationInventory>().Knows(technique) || (int)GetComponent<CultivationProgression>().CurrentRealm<(int)technique.minimumRealm)return false;
            if(readyAt.TryGetValue(technique,out float time) && Time.time<time)return false;
            if(TechniqueActivated==null && (!technique.IsHealing || GetComponent<CultivationInjury>()==null))return false;
            if(!GetComponent<QiResource>().TrySpend(Mathf.Max(0,technique.qiCost)))return false;
            readyAt[technique]=Time.time+Mathf.Max(0,technique.cooldown);
            technique.ApplyHealing(GetComponent<CultivationInjury>());
            TechniqueActivated?.Invoke(technique);
            return true;
        }
        public bool Equip(CultivationContent artifact)
        {
            if(artifact==null || artifact.kind!=ContentKind.Artifact || GetComponent<CultivationInventory>().Count(artifact)<1 || (int)GetComponent<CultivationProgression>().CurrentRealm<(int)artifact.minimumRealm)return false;
            EquippedArtifact=artifact; return true;
        }
        public void Unequip()=>EquippedArtifact=null;
    }
}
