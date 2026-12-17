using UnityEngine;

namespace Renegade.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class ThirdPersonMotor : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] private float walkSpeed = 3.5f;
        [SerializeField, Min(0f)] private float sprintSpeed = 6f;
        [SerializeField, Min(0f)] private float rotationSpeed = 12f;
        [SerializeField, Min(0f)] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -20f;

        [Header("References")]
        [SerializeField] private Transform cameraTransform;

        private CharacterController controller;
        private Vector3 verticalVelocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();

            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            if (cameraTransform != null)
                MoveRelativeToCamera();

            ApplyGravity();
            TryJump();
        }

        private void MoveRelativeToCamera()
        {
            float horizontal = GameInput.GetAxisRaw("Horizontal");
            float vertical = GameInput.GetAxisRaw("Vertical");
            Vector3 input = Vector3.ClampMagnitude(new Vector3(horizontal, 0f, vertical), 1f);

            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 direction = forward * input.z + right * input.x;

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }

            float speed = GameInput.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
            controller.Move(direction * speed * (GetComponent<Renegade.Cultivation.DomainCombatBody>()?.MovementMultiplier ?? 1f) * Time.deltaTime);
        }

        private void ApplyGravity()
        {
            if (controller.isGrounded && verticalVelocity.y < 0f)
                verticalVelocity.y = -2f;

            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move(verticalVelocity * Time.deltaTime);
        }

        private void TryJump()
        {
            if (GetComponent<Renegade.Cultivation.DomainCombatBody>()?.IsBound != true && controller.isGrounded && GameInput.GetButtonDown("Jump"))
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }
}
