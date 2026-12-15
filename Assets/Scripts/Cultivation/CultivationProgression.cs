using System;
using UnityEngine;

namespace Renegade.Cultivation
{
    public sealed class CultivationProgression : MonoBehaviour
    {
        private static readonly float[] Requirements = {100,200,400,700,1200,2000,3500,5500,9000,14000,22000,35000,55000,90000,150000};
        private static readonly float[] Rates = {1,1.4f,2,3,4,5,7,9,12,16,21,28,38,50,65};
        [SerializeField] private CultivationRealm currentRealm = CultivationRealm.Mortal;
        [SerializeField, Range(1,15)] private int condensationLevel = 1;
        public CultivationRealm CurrentRealm => currentRealm;
        public int CondensationLevel => currentRealm == CultivationRealm.QiCondensation ? condensationLevel : 0;
        public float CurrentProgress { get; private set; }
        public float RequiredProgress => currentRealm == CultivationRealm.QiCondensation ? Requirements[condensationLevel-1] : (int)currentRealm > 1 && (int)currentRealm < 7 ? 500000f * Mathf.Pow(20f, (int)currentRealm-2) : float.PositiveInfinity;
        public float NormalizedProgress => Mathf.Clamp01(CurrentProgress / RequiredProgress);
        public bool CanAttemptBreakthrough => (GetComponent<CultivationInjury>()?.CanBreakthrough ?? true) && !float.IsInfinity(RequiredProgress) && CurrentProgress >= RequiredProgress;
        public float AbsorptionRate => currentRealm == CultivationRealm.QiCondensation ? Rates[condensationLevel-1] : (int)currentRealm >= 2 ? 200f * Mathf.Pow(10f,(int)currentRealm-2) : 0f;
        public float FocusGraceSeconds => 2f + condensationLevel;
        public event Action<float,float> ProgressChanged;
        public event Action<CultivationRealm> RealmChanged;
        public event Action<int> LevelChanged;

        private void Awake()
        {
            condensationLevel = Mathf.Clamp(condensationLevel,1,15);
            NotifyProgressChanged();
        }

        // Called by a future technique-learning interaction.
        public bool BeginCultivation()
        {
            if (currentRealm != CultivationRealm.Mortal) return false;
            currentRealm = CultivationRealm.QiCondensation;
            condensationLevel = 1;
            CurrentProgress = 0;
            RealmChanged?.Invoke(currentRealm);
            LevelChanged?.Invoke(condensationLevel);
            NotifyProgressChanged();
            return true;
        }

        public void AddProgress(float amount)
        {
            if (float.IsInfinity(RequiredProgress) || amount <= 0 || float.IsNaN(amount)) return;
            CurrentProgress = Mathf.Min(RequiredProgress, CurrentProgress + amount);
            NotifyProgressChanged();
        }

        // Only minor condensation barriers are implemented. Major trials remain locked.
        public bool CompletePrototypeBreakthrough()
        {
            if (currentRealm != CultivationRealm.QiCondensation || !CanAttemptBreakthrough || condensationLevel >= 15) return false;
            condensationLevel++;
            CurrentProgress = 0;
            LevelChanged?.Invoke(condensationLevel);
            NotifyProgressChanged();
            return true;
        }

        // Major realm transitions must be authorized by a completed trial.
        internal bool CompleteMajorTrial(CultivationRealm target)
        {
            if (!CanAttemptBreakthrough || (int)target != (int)currentRealm + 1 || (currentRealm == CultivationRealm.QiCondensation && condensationLevel != 15)) return false;
            currentRealm = target;
            CurrentProgress = 0;
            RealmChanged?.Invoke(currentRealm);
            NotifyProgressChanged();
            return true;
        }

        internal void LoseProgress(float fraction){CurrentProgress*=1-Mathf.Clamp01(fraction);NotifyProgressChanged();}
        internal void Regress(){
            CurrentProgress=0;
            if(currentRealm==CultivationRealm.QiCondensation){if(condensationLevel>1)condensationLevel--;else currentRealm=CultivationRealm.Mortal;}
            else if(currentRealm!=CultivationRealm.Mortal){currentRealm=(CultivationRealm)((int)currentRealm-1);if(currentRealm==CultivationRealm.QiCondensation)condensationLevel=15;}
            RealmChanged?.Invoke(currentRealm);LevelChanged?.Invoke(CondensationLevel);NotifyProgressChanged();
        }
        private void NotifyProgressChanged() => ProgressChanged?.Invoke(CurrentProgress, RequiredProgress);
    }
}
