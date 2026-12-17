using UnityEngine;

namespace Renegade.Cultivation
{
    public sealed class MeditationInteractor : MonoBehaviour
    {
        [SerializeField] private MeditationController meditationController;
        [SerializeField] private Camera playerCamera;
        [SerializeField, Min(0.5f)] private float interactionDistance = 3f;
        [SerializeField] private KeyCode interactKey = KeyCode.F;

        private void Awake()
        {
            if (meditationController == null)
                meditationController = GetComponent<MeditationController>();

            if (playerCamera == null)
                playerCamera = Camera.main;
        }

        private void Update()
        {
            if (meditationController == null || meditationController.IsMeditating)
                return;

            if (GameInput.GetKeyDown(interactKey))
                TryBeginMeditation();
        }

        private void TryBeginMeditation()
        {
            Transform rayOrigin = playerCamera != null ? playerCamera.transform : transform;
            Ray ray = new Ray(rayOrigin.position, rayOrigin.forward);

            if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
                return;

            MeditationSite site = hit.collider.GetComponentInParent<MeditationSite>();
            if (site == null)
                return;

            meditationController.BeginMeditation(site);
        }
    }
}
