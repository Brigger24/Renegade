using System;
using UnityEngine;

namespace Renegade.Cultivation
{
    public enum ContentKind { CultivationMethod, CombatTechnique, Pill, Herb, Artifact, Domain, Essence, Material, Recipe, SpecialPower }
    public enum CanonStatus { Unverified, NovelVerified, GameOriginal }

    [CreateAssetMenu(menuName="Renegade/Cultivation Content")]
    public sealed class CultivationContent : ScriptableObject
    {
        public string id;
        public string displayName;
        public ContentKind kind;
        public CanonStatus canonStatus;
        [TextArea] public string canonSource;
        [TextArea] public string description;
        public CultivationRealm minimumRealm;
        [Min(0)] public float qiCost;
        [Min(0)] public float cooldown;
        [Min(0)] public float qiRestore;
        [Min(0)] public float cultivationProgress;
        public Ingredient[] ingredients;
        public CultivationContent recipeOutput;
        [Min(1)] public int outputQuantity=1;
        public bool uniqueStoryItem;
    }

    [Serializable]
    public struct Ingredient
    {
        public CultivationContent item;
        [Min(1)] public int quantity;
    }
}
