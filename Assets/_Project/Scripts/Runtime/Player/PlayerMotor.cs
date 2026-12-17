using Prototype.Core;
using UnityEngine;

namespace Prototype.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [SerializeField] private PlayerMovementSettings settings;
        [SerializeField] private PlayerInputReader input;

        [Tooltip("Movement is relative to this transform's yaw. Defaults to the main camera.")]
        [SerializeField] private Transform viewTransform;

        private CharacterController controller;
        private Health health;

        private Vector3 planarVelocity;
        private Vector3 knockbackVelocity;
        private Vector3 overrideVelocity;
        private float overrideEndsAt;
        private float verticalVelocity;

        public Vector3 DesiredDirection { get; private set; }
        public bool HasOverride => Time.time < overrideEndsAt;
        public PlayerMovementSettings Settings => settings;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            health = GetComponent<Health>();
            if (viewTransform == null && Camera.main != null)
                viewTransform = Camera.main.transform;

            if (settings == null || input == null)
            {
                Debug.LogError($"{name}: PlayerMotor needs a PlayerMovementSettings asset and a PlayerInputReader.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (health != null) health.Damaged += OnDamaged;
        }

        private void OnDisable()
        {
            if (health != null) health.Damaged -= OnDamaged;
            planarVelocity = knockbackVelocity = Vector3.zero;
            DesiredDirection = Vector3.zero;
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            Vector3 move = CameraRelative.ToWorldPlanar(input.Move, viewTransform);
            DesiredDirection = Vector3.ClampMagnitude(move, 1f);
            Vector3 targetVelocity = DesiredDirection * settings.moveSpeed;

            float rate = DesiredDirection.sqrMagnitude > 0.0001f ? settings.acceleration : settings.deceleration;
            planarVelocity = Vector3.MoveTowards(planarVelocity, targetVelocity, rate * dt);

            knockbackVelocity = Vector3.MoveTowards(knockbackVelocity, Vector3.zero, settings.knockbackDecay * dt);

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            else
                verticalVelocity += settings.gravity * dt;

            Vector3 horizontal = HasOverride ? overrideVelocity : planarVelocity + knockbackVelocity;
            controller.Move((horizontal + Vector3.up * verticalVelocity) * dt);
        }

        public void SetOverrideVelocity(Vector3 velocity, float duration)
        {
            overrideVelocity = CameraRelative.Flatten(velocity);
            overrideEndsAt = Time.time + duration;
            knockbackVelocity = Vector3.zero;
            planarVelocity = overrideVelocity.normalized * Mathf.Min(settings.moveSpeed, overrideVelocity.magnitude);
        }

        private void OnDamaged(DamageInfo info) => knockbackVelocity += CameraRelative.Flatten(info.Knockback);
    }
}
