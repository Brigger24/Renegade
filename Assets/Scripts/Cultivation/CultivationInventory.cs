using System.Collections.Generic;
using UnityEngine;

namespace Renegade.Cultivation
{
    [RequireComponent(typeof(CultivationProgression),typeof(QiResource))]
    public sealed class CultivationInventory : MonoBehaviour
    {
        private readonly Dictionary<CultivationContent,int> items = new Dictionary<CultivationContent,int>();
        private readonly HashSet<CultivationContent> learned = new HashSet<CultivationContent>();
        private CultivationProgression progression;
        private QiResource qi;
        private void Awake(){ progression=GetComponent<CultivationProgression>(); qi=GetComponent<QiResource>(); }
        public long TotalUnits{get{long n=0;foreach(var e in items)n+=e.Value;return n;}}
        public int Count(CultivationContent item)=>item!=null && items.TryGetValue(item,out int n)?n:0;
        public bool Add(CultivationContent item,int count=1)
        {
            if(GetComponent<SpatialPouch>() is SpatialPouch pouch&&(!pouch.Accessible||TotalUnits+count>pouch.Capacity))return false;
            if(item==null || count<=0 || item.uniqueStoryItem || Count(item)>int.MaxValue-count)return false;
            items[item]=Count(item)+count; return true;
        }
        public bool Remove(CultivationContent item,int count=1)
        {
            if(item==null || count<=0 || Count(item)<count)return false;
            items[item]=Count(item)-count; return true;
        }
        public void TransferAllTo(CultivationInventory destination){if(destination==null||destination==this)return;foreach(var entry in new Dictionary<CultivationContent,int>(items))if(entry.Value>0&&destination.Add(entry.Key,entry.Value))Remove(entry.Key,entry.Value);}
        public bool Learn(CultivationContent item)
        {
            if(item==null || Count(item)<1 || (int)progression.CurrentRealm<(int)item.minimumRealm)return false;
            if(item.kind!=ContentKind.Recipe && item.kind!=ContentKind.CultivationMethod && item.kind!=ContentKind.CombatTechnique)return false;
            if(!learned.Add(item))return false;
            if(item.kind==ContentKind.CultivationMethod && progression.CurrentRealm==CultivationRealm.Mortal)progression.BeginCultivation();
            return true;
        }
        public bool Knows(CultivationContent item)=>item!=null && learned.Contains(item);
        public bool Craft(CultivationContent recipe)
        {
            if(recipe==null || recipe.kind!=ContentKind.Recipe || !Knows(recipe) || (int)progression.CurrentRealm<(int)recipe.minimumRealm || recipe.recipeOutput==null || recipe.recipeOutput.uniqueStoryItem || recipe.outputQuantity<=0 || recipe.ingredients==null || recipe.ingredients.Length==0)return false;
            var required=new Dictionary<CultivationContent,int>();
            foreach(var ingredient in recipe.ingredients)
            {
                if(ingredient.item==null || ingredient.quantity<=0)return false;
                required.TryGetValue(ingredient.item,out int n);
                if(n>int.MaxValue-ingredient.quantity)return false;
                required[ingredient.item]=n+ingredient.quantity;
            }
            foreach(var entry in required)if(Count(entry.Key)<entry.Value)return false;
            if(Count(recipe.recipeOutput)>int.MaxValue-recipe.outputQuantity)return false;
            foreach(var entry in required)Remove(entry.Key,entry.Value);
            return Add(recipe.recipeOutput,recipe.outputQuantity);
        }
        public bool ConsumePill(CultivationContent pill)
        {
            if(pill==null || pill.kind!=ContentKind.Pill || (int)progression.CurrentRealm<(int)pill.minimumRealm || !Remove(pill))return false;
            pill.ApplyHealing(GetComponent<CultivationInjury>());
            qi.Restore(Mathf.Max(0,pill.qiRestore));
            progression.AddProgress(Mathf.Max(0,pill.cultivationProgress));
            return true;
        }
    }
}
