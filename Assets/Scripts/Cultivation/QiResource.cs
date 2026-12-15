using System;
using UnityEngine;

namespace Renegade.Cultivation
{
    public sealed class QiResource : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float maximumQi = 100f;
        [SerializeField, Min(0f)] private float startingQi = 20f;
        [SerializeField, Min(0f)] private float passiveRegenerationPerSecond = 0f;

        public float CurrentQi { get; private set; }
        public float MaximumQi => maximumQi;
        public float NormalizedQi => maximumQi <= 0f ? 0f : CurrentQi / maximumQi;
        public event Action<float, float> QiChanged;

        private void Awake()
        {
            maximumQi = Mathf.Max(1f, maximumQi);
            CurrentQi = Mathf.Clamp(startingQi, 0f, maximumQi);
            NotifyChanged();
        }

        private void Update()
        {
            if (passiveRegenerationPerSecond > 0f && CurrentQi < maximumQi)
                Restore(passiveRegenerationPerSecond * Time.deltaTime);
        }

        public bool TrySpend(float amount)
        {
            if (amount < 0f)
            {
                Debug.LogWarning("Cannot spend a negative amount of Qi.", this);
                return false;
            }

            if (CurrentQi < amount)
                return false;

            CurrentQi -= amount;
            NotifyChanged();
            return true;
        }

        public void Restore(float amount)
        {
            if (amount <= 0f)
                return;

            float previous = CurrentQi;
            CurrentQi = Mathf.Min(maximumQi, CurrentQi + amount);

            if (!Mathf.Approximately(previous, CurrentQi))
                NotifyChanged();
        }

        public void SetMaximum(float newMaximum, bool refill)
        {
            maximumQi = Mathf.Max(1f, newMaximum);
            CurrentQi = refill ? maximumQi : Mathf.Min(CurrentQi, maximumQi);
            NotifyChanged();
        }

        private void NotifyChanged()
        {
            QiChanged?.Invoke(CurrentQi, maximumQi);
        }
    }
}
