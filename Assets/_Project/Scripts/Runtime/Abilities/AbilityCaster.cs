using System;
using System.Collections.Generic;
using Prototype.Core;
using Prototype.Player;
using UnityEngine;

namespace Prototype.Abilities
{
    [RequireComponent(typeof(Health))]
    public sealed class AbilityCaster : MonoBehaviour
    {
        [Tooltip("Slot 0 = Ability 1 button, slot 1 = Ability 2 button. Drop any ability asset in.")]
        [SerializeField] private AbilityDefinition[] slots = new AbilityDefinition[2];

        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerAim aim;
        [Tooltip("Where abilities originate. Usually a child at chest height.")]
        [SerializeField] private Transform castOrigin;

        [Tooltip("A press made this soon before a cooldown ends still fires when it ends, so mashing never eats inputs.")]
        [SerializeField, Range(0f, 0.3f)] private float inputBufferSeconds = 0.12f;

        private Health health;
        private Cooldown[] cooldowns;
        private float[] bufferedUntil;

        public event Action<int, float> CooldownStarted;
        public event Action<int, AbilityDefinition> AbilityCast;

        public IReadOnlyList<AbilityDefinition> Slots => slots;

        private void Awake()
        {
            health = GetComponent<Health>();
            cooldowns = new Cooldown[slots.Length];
            bufferedUntil = new float[slots.Length];
            for (int i = 0; i < slots.Length; i++)
            {
                cooldowns[i] = new Cooldown(slots[i] != null ? slots[i].Cooldown : 0f);
                bufferedUntil[i] = float.NegativeInfinity;
            }
            if (castOrigin == null) castOrigin = transform;
        }

        private void OnEnable() => input.AbilityPressed += OnAbilityPressed;
        private void OnDisable() => input.AbilityPressed -= OnAbilityPressed;

        private void Update()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (Time.time <= bufferedUntil[i] && TryCast(i))
                    bufferedUntil[i] = float.NegativeInfinity;
            }
        }

        private void OnAbilityPressed(int slot)
        {
            if (slot < 0 || slot >= slots.Length)
                return;

            if (!TryCast(slot))
                bufferedUntil[slot] = Time.time + inputBufferSeconds;
        }

        public bool TryCast(int slot)
        {
            AbilityDefinition ability = slots[slot];
            Cooldown cooldown = cooldowns[slot];
            if (ability == null || !cooldown.IsReady(Time.time))
                return false;

            Vector3 direction = aim != null ? aim.AimDirection : CameraRelative.Flatten(transform.forward).normalized;
            ability.Activate(new AbilityContext(gameObject, health.Team, castOrigin.position, direction));

            cooldown.SetDuration(ability.Cooldown);
            cooldown.Start(Time.time);

            AbilityCast?.Invoke(slot, ability);
            CooldownStarted?.Invoke(slot, cooldown.Duration);
            return true;
        }
    }
}
