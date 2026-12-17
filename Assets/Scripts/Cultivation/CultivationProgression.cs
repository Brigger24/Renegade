using System;
using UnityEngine;

namespace Renegade.Cultivation
{
    public enum CultivationStage { Early, Middle, Late, Peak }
    public sealed class CultivationProgression : MonoBehaviour
    {
        private static readonly float[] Requirements = {100,200,400,700,1200,2000,3500,5500,9000,14000,22000,35000,55000,90000,150000};
        private static readonly float[] Rates = {1,1.4f,2,3,4,5,7,9,12,16,21,28,38,50,65};
        [SerializeField] private CultivationRealm currentRealm = CultivationRealm.Mortal;
        [SerializeField, Range(1,15)] private int condensationLevel = 1;
        [SerializeField] private CultivationStage stage;
        public CultivationStage Stage => (int)currentRealm>=2?stage:CultivationStage.Early;
        public float RealmPower => (int)currentRealm+(currentRealm==CultivationRealm.QiCondensation?(condensationLevel-1)/15f:(int)currentRealm>=2?(int)Stage*.25f:0);
        public string CultivationLabel => currentRealm==CultivationRealm.QiCondensation?currentRealm+" "+condensationLevel:(int)currentRealm>=2?Stage+" "+currentRealm:currentRealm.ToString();
        public event Action<CultivationStage> StageChanged;
        public CultivationRealm CurrentRealm => currentRealm;
        public int CondensationLevel => currentRealm == CultivationRealm.QiCondensation ? condensationLevel : 0;
        public float CurrentProgress { get; private set; }
        public float RequiredProgress => currentRealm == CultivationRealm.QiCondensation ? Requirements[condensationLevel-1] : (int)currentRealm > 1 && (currentRealm != CultivationRealm.Ascendant || stage != CultivationStage.Peak) ? 500000f * Mathf.Pow(20f, (int)currentRealm-2)*Mathf.Pow(1.6f,(int)stage) : float.PositiveInfinity;
        public float NormalizedProgress => Mathf.Clamp01(CurrentProgress / RequiredProgress);
        public bool CanAttemptBreakthrough => (GetComponent<CultivationInjury>()?.CanBreakthrough ?? true) && !float.IsInfinity(RequiredProgress) && CurrentProgress >= RequiredProgress;
        public float AbsorptionRate => currentRealm == CultivationRealm.QiCondensation ? Rates[condensationLevel-1] : (int)currentRealm >= 2 ? 200f * Mathf.Pow(10f,(int)currentRealm-2)*Mathf.Pow(1.4f,(int)stage) : 0f;
        public float FocusGraceSeconds => 2f + condensationLevel;
        public event Action<float,float> ProgressChanged;
        public event Action<CultivationRealm> RealmChanged;
        public event Action<int> LevelChanged;

        private void Awake()
        {
            condensationLevel = Mathf.Clamp(condensationLevel,1,15);
            stage=(CultivationStage)Mathf.Clamp((int)stage,0,3);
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
            if (!CanAttemptBreakthrough) return false;
            if((int)currentRealm>=2){if(stage==CultivationStage.Peak)return false;stage=(CultivationStage)((int)stage+1);CurrentProgress=0;StageChanged?.Invoke(stage);NotifyProgressChanged();return true;}
            if(currentRealm!=CultivationRealm.QiCondensation||condensationLevel>=15)return false;
            condensationLevel++;
            CurrentProgress = 0;
            LevelChanged?.Invoke(condensationLevel);
            NotifyProgressChanged();
            return true;
        }

        // Major realm transitions must be authorized by a completed trial.
        internal bool CompleteMajorTrial(CultivationRealm target)
        {
            if ((int)target>7 || ((int)currentRealm>=2 && stage!=CultivationStage.Peak) || !CanAttemptBreakthrough || (int)target != (int)currentRealm + 1 || (currentRealm == CultivationRealm.QiCondensation && condensationLevel != 15)) return false;
            currentRealm = target;
            stage=CultivationStage.Early;StageChanged?.Invoke(stage);
            CurrentProgress = 0;
            RealmChanged?.Invoke(currentRealm);
            NotifyProgressChanged();
            return true;
        }

        internal void LoseProgress(float fraction){CurrentProgress*=1-Mathf.Clamp01(fraction);NotifyProgressChanged();}
        internal void Regress(){
            CurrentProgress=0;
            if(currentRealm==CultivationRealm.QiCondensation){if(condensationLevel>1)condensationLevel--;else currentRealm=CultivationRealm.Mortal;}
            else if((int)currentRealm>=2&&stage!=CultivationStage.Early){stage=(CultivationStage)((int)stage-1);}
            else if(currentRealm!=CultivationRealm.Mortal){currentRealm=(CultivationRealm)((int)currentRealm-1);if(currentRealm==CultivationRealm.QiCondensation)condensationLevel=15;stage=(int)currentRealm>=2?CultivationStage.Peak:CultivationStage.Early;}
            StageChanged?.Invoke(Stage);RealmChanged?.Invoke(currentRealm);LevelChanged?.Invoke(CondensationLevel);NotifyProgressChanged();
        }
        private void NotifyProgressChanged() => ProgressChanged?.Invoke(CurrentProgress, RequiredProgress);
    }
}
