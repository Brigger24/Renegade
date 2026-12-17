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
        [SerializeField, Range(0.01f, 1f)] private float passiveEfficiency = 0.15f;
        [SerializeField, Min(0f)] private float focusDecayPerSecond = 0.08f;
        [SerializeField, Range(0.01f, 1f)] private float focusPerDelivery = 0.25f;
        private float lastDelivery;
        public float Concentration { get; private set; }
        public float AbsorptionEfficiency {
get {
if(GetComponent<MajorBreakthroughTrial>()?.IsRunning==true)return 0;
if(GetComponent<SeaOfMemories>()?.IsInside==true)return Mathf.Lerp(.15f,.5f,Mathf.Clamp01((int)cultivationProgression.CurrentRealm/7f));
return Mathf.Lerp(passiveEfficiency,1f,Concentration);
}}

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
            FlowControl = 0f;
        }

        private void Update()
        {
            if (!IsMeditating) return;

            if (GameInput.GetKeyDown(KeyCode.Escape) && GetComponent<SeaOfMemories>()?.IsInside != true && GetComponent<MajorBreakthroughTrial>()?.IsRunning != true)
            {
                EndMeditation();
                return;
            }

            float deltaTime = Time.deltaTime;
            SessionElapsedSeconds += deltaTime;
            UpdateConcentration(deltaTime);
            UpdateCultivation(deltaTime);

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

            if (cultivationProgression.CurrentRealm == CultivationRealm.Mortal) return false;
            CurrentSite = site;
            Concentration = 0f;
            lastDelivery = Time.time;
            FlowControl = 0f;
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

        // Called only after a stream has been delivered to the dantian.
        public void RegisterStreamDelivery()
        {
            if (!IsMeditating || GetComponent<SeaOfMemories>()?.IsInside==true || GetComponent<MajorBreakthroughTrial>()?.IsRunning==true) return;
            Concentration = Mathf.Clamp01(Concentration + focusPerDelivery);
            lastDelivery = Time.time;
        }

        private void UpdateConcentration(float deltaTime)
        {
            if (Time.time - lastDelivery > cultivationProgression.FocusGraceSeconds)
                Concentration = Mathf.MoveTowards(Concentration, 0f, focusDecayPerSecond * deltaTime);
            FlowControl = Concentration;
            FlowQuality = Concentration;
        }

        private void UpdateCultivation(float deltaTime)
        {
            if(GetComponent<CultivationInjury>()?.IsHealing==true)return;
            float absorption = CurrentSite.QiAbsorptionPerSecond
                * CurrentSite.SpiritualEnergyQuality * cultivationProgression.AbsorptionRate
                * AbsorptionEfficiency * (GetComponent<CultivationInjury>()?.AbsorptionMultiplier ?? 1f) * deltaTime;
            if(PlacedFormation.Has(GetComponent<CultivationInventory>(),transform.position,FormationKind.QiGathering))absorption*=1.5f;
            absorption = AmbientQiField.Extract(CurrentSite.transform.position, absorption, deltaTime);
            qiResource.Restore(absorption);
            cultivationProgression.AddProgress(absorption);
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
