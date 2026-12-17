using System;
using UnityEngine;

namespace Prototype.Core
{
    [DisallowMultipleComponent]
    public sealed class Health : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [SerializeField] private Team team = Team.Enemy;

        public event Action<float, float> Changed;
        public event Action<DamageInfo> Damaged;
        public event Action Died;

        public static event Action<Health, DamageInfo> AnyDamaged;

        public float Current { get; private set; }
        public float Max => maxHealth;
        public Team Team => team;
        public bool IsDead => Current <= 0f;
        public float Normalised => maxHealth > 0f ? Current / maxHealth : 0f;

        public bool IsInvulnerable { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => AnyDamaged = null;

        private void Awake() => ResetToFull();

        public void Initialise(float max, Team newTeam)
        {
            maxHealth = Mathf.Max(1f, max);
            team = newTeam;
            ResetToFull();
        }

        public void ResetToFull()
        {
            Current = maxHealth;
            Changed?.Invoke(Current, maxHealth);
        }

        public bool TryApplyDamage(in DamageInfo info)
        {
            if (IsDead || IsInvulnerable || info.Amount <= 0f || info.SourceTeam == team)
                return false;

            Current = Mathf.Max(0f, Current - info.Amount);

            Changed?.Invoke(Current, maxHealth);
            Damaged?.Invoke(info);
            AnyDamaged?.Invoke(this, info);

            if (IsDead)
                Died?.Invoke();

            return true;
        }

        public void Heal(float amount)
        {
            if (IsDead || amount <= 0f)
                return;

            Current = Mathf.Min(maxHealth, Current + amount);
            Changed?.Invoke(Current, maxHealth);
        }
    }
}
