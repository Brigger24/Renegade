using System;
using UnityEngine;

namespace Renegade.Cultivation
{
    public sealed class CultivationProgression : MonoBehaviour
    {
        [SerializeField] private CultivationRealm currentRealm = CultivationRealm.Mortal;
        [SerializeField, Min(1f)] private float progressRequiredForBreakthrough = 100f;

        public CultivationRealm CurrentRealm => currentRealm;
        public float CurrentProgress { get; private set; }
        public float RequiredProgress => progressRequiredForBreakthrough;
        public float NormalizedProgress => progressRequiredForBreakthrough <= 0f
            ? 0f : Mathf.Clamp01(CurrentProgress / progressRequiredForBreakthrough);
        public bool CanAttemptBreakthrough => CurrentProgress >= progressRequiredForBreakthrough;

        public event Action<float, float> ProgressChanged;
        public event Action<CultivationRealm> RealmChanged;

        private void Awake()
        {
            progressRequiredForBreakthrough = Mathf.Max(1f, progressRequiredForBreakthrough);
            NotifyProgressChanged();
        }

        public void AddProgress(float amount)
        {
            if (amount <= 0f || CanAttemptBreakthrough)
                return;

            CurrentProgress = Mathf.Min(progressRequiredForBreakthrough, CurrentProgress + amount);
            NotifyProgressChanged();
        }

        // Temporary prototype transition; a proper breakthrough trial will replace this.
        public bool CompletePrototypeBreakthrough()
        {
            if (!CanAttemptBreakthrough)
                return false;

            int nextRealm = (int)currentRealm + 1;
            if (!Enum.IsDefined(typeof(CultivationRealm), nextRealm))
                return false;

            currentRealm = (CultivationRealm)nextRealm;
            CurrentProgress = 0f;
            NotifyProgressChanged();
            RealmChanged?.Invoke(currentRealm);
            return true;
        }

        private void NotifyProgressChanged()
        {
            ProgressChanged?.Invoke(CurrentProgress, progressRequiredForBreakthrough);
        }
    }
}
