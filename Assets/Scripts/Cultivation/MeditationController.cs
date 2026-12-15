using System;
using UnityEngine;
using Renegade.Player;

namespace Renegade.Cultivation
{
    public sealed class MeditationController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private QiResource qiResource;
        [SerializeField] private CultivationProgression cultivationProgression;
        [SerializeField] private ThirdPersonMotor movementMotor;

        [Header("Meditation")]
        [SerializeField, Min(0f)] private float qiCostPerSecond = 1f;
        [SerializeField, Min(0f)] private float progressPerSecond = 0.2f;
        [SerializeField, Range(0f, 1f)] private float startingFlowControl = 0.5f;
        [SerializeField, Range(0.01f, 0.5f)] private float stableFlowRange = 0.12f;
        [SerializeField, Min(0f)] private float manualFlowSpeed = 0.45f;
        [SerializeField, Min(0f)] private float passiveFlowCorrection = 0.12f;
        [SerializeField, Min(1f)] private float maximumInstability = 100f;

        public bool IsMeditating { get; private set; }
        public float FlowControl { get; private set; }
        public float FlowQuality { get; private set; }
        public float Instability { get; private set; }
        public float SessionElapsedSeconds { get; private set; }
        public MeditationSite CurrentSite { get; private set; }

        public event Action<MeditationController> MeditationUpdated;
        public event Action<MeditationSite> MeditationStarted;
        public event Action MeditationEnded;

        private void Awake()
        {
            if (qiResource == null) qiResource = GetComponent<QiResource>();
            if (cultivationProgression == null) cultivationProgression = GetComponent<CultivationProgression>();
            if (movementMotor == null) movementMotor = GetComponent<ThirdPersonMotor>();
            FlowControl = startingFlowControl;
        }

        private void Update()
        {
            if (!IsMeditating) return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                EndMeditation();
                return;
            }

            float deltaTime = Time.deltaTime;
            SessionElapsedSeconds += deltaTime;
            UpdateFlowControl(deltaTime);
            UpdateCultivation(deltaTime);

            if (Instability >= maximumInstability)
            {
                Debug.LogWarning("Meditation ended: spiritual energy became unstable.", this);
                EndMeditation();
                return;
            }

            MeditationUpdated?.Invoke(this);
        }

        public bool BeginMeditation(MeditationSite site)
        {
            if (IsMeditating || site == null) return false;

            if (qiResource == null || cultivationProgression == null)
            {
                Debug.LogError("MeditationController requires QiResource and CultivationProgression.", this);
                return false;
            }

            CurrentSite = site;
            FlowControl = startingFlowControl;
            FlowQuality = 0f;
            Instability = 0f;
            SessionElapsedSeconds = 0f;
            IsMeditating = true;

            if (movementMotor != null) movementMotor.enabled = false;

            MeditationStarted?.Invoke(CurrentSite);
            MeditationUpdated?.Invoke(this);
            return true;
        }

        public void EndMeditation()
        {
            if (!IsMeditating) return;

            IsMeditating = false;
            if (movementMotor != null) movementMotor.enabled = true;
            CurrentSite = null;
            MeditationEnded?.Invoke();
        }

        private void UpdateFlowControl(float deltaTime)
        {
            bool manualInput = false;

            if (Input.GetKey(KeyCode.Q))
            {
                FlowControl -= manualFlowSpeed * deltaTime;
                manualInput = true;
            }

            if (Input.GetKey(KeyCode.E))
            {
                FlowControl += manualFlowSpeed * deltaTime;
                manualInput = true;
            }

            FlowControl = Mathf.Clamp01(FlowControl);

            if (!manualInput)
            {
                FlowControl = Mathf.MoveTowards(
                    FlowControl, CurrentSite.PreferredFlow, passiveFlowCorrection * deltaTime);
            }

            float distance = Mathf.Abs(FlowControl - CurrentSite.PreferredFlow);
            float normalizedDistance = stableFlowRange <= 0f
                ? 1f : Mathf.Clamp01(distance / stableFlowRange);
            FlowQuality = 1f - normalizedDistance;
        }

        private void UpdateCultivation(float deltaTime)
        {
            float environmentQuality = CurrentSite.SpiritualEnergyQuality;
            float absorption = CurrentSite.QiAbsorptionPerSecond
                * environmentQuality * (0.7f + FlowQuality * 0.3f);

            qiResource.Restore(absorption * deltaTime);

            float instabilityGain = (1f - FlowQuality) * (1f + (1f - CurrentSite.Stability) * 2f);
            float instabilityRecovery = FlowQuality * CurrentSite.Stability * 1.5f;
            Instability = Mathf.Clamp(
                Instability + (instabilityGain - instabilityRecovery) * deltaTime,
                0f, maximumInstability);

            if (qiResource.TrySpend(qiCostPerSecond * deltaTime))
            {
                float progressGain = progressPerSecond * environmentQuality
                    * (0.5f + FlowQuality * 0.5f);
                cultivationProgression.AddProgress(progressGain * deltaTime);
            }
        }

        private void OnDisable()
        {
            if (!IsMeditating) return;

            IsMeditating = false;
            if (movementMotor != null) movementMotor.enabled = true;
            CurrentSite = null;
        }
    }
}
