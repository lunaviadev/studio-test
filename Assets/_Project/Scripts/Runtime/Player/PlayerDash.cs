using System;
using Prototype.Core;
using UnityEngine;

namespace Prototype.Player
{
    [RequireComponent(typeof(PlayerMotor))]
    public sealed class PlayerDash : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;

        private PlayerMotor motor;
        private Health health;
        private readonly Cooldown cooldown = new Cooldown(0f);
        private float invulnerableUntil = float.NegativeInfinity;

        public event Action<float> CooldownStarted;
        public event Action Dashed;

        private void Awake()
        {
            motor = GetComponent<PlayerMotor>();
            health = GetComponent<Health>();
        }

        private void OnEnable() => input.DashPressed += TryDash;

        private void OnDisable()
        {
            input.DashPressed -= TryDash;
            EndInvulnerability();
        }

        private void Update()
        {
            if (Time.time >= invulnerableUntil)
                EndInvulnerability();
        }

        private void TryDash()
        {
            if (!cooldown.IsReady(Time.time) || motor.HasOverride)
                return;

            PlayerMovementSettings s = motor.Settings;

            Vector3 direction = motor.DesiredDirection.sqrMagnitude > 0.01f
                ? motor.DesiredDirection.normalized
                : CameraRelative.Flatten(transform.forward).normalized;

            motor.SetOverrideVelocity(direction * (s.dashDistance / s.dashDuration), s.dashDuration);

            if (s.dashGrantsInvulnerability && health != null)
            {
                health.IsInvulnerable = true;
                invulnerableUntil = Time.time + s.dashDuration;
            }

            cooldown.SetDuration(s.dashCooldown);
            cooldown.Start(Time.time);
            CooldownStarted?.Invoke(cooldown.Duration);
            Dashed?.Invoke();
        }

        private void EndInvulnerability()
        {
            if (health != null && invulnerableUntil > float.NegativeInfinity)
            {
                health.IsInvulnerable = false;
                invulnerableUntil = float.NegativeInfinity;
            }
        }
    }
}
