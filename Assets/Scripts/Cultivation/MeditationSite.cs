using UnityEngine;

namespace Renegade.Cultivation
{
    [DisallowMultipleComponent]
    public sealed class MeditationSite : MonoBehaviour
    {
        [SerializeField] private string siteName = "Quiet cultivation place";
        [SerializeField, Min(0f)] private float qiAbsorptionPerSecond = 3f;
        [SerializeField, Range(0.1f, 2f)] private float spiritualEnergyQuality = 1f;
        [SerializeField, Range(0.1f, 1f)] private float stability = 0.8f;
        [SerializeField, Range(0f, 1f)] private float preferredFlow = 0.5f;

        public string SiteName => siteName;
        public float QiAbsorptionPerSecond => qiAbsorptionPerSecond * AmbientQiField.Sample(transform.position);
        public float SpiritualEnergyQuality => spiritualEnergyQuality;
        public float Stability => stability;
        public float PreferredFlow => preferredFlow;
    }
}
