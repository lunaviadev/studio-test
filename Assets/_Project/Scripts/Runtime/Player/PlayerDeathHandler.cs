using Prototype.Core;
using UnityEngine;

namespace Prototype.Player
{
    [RequireComponent(typeof(Health))]
    public sealed class PlayerDeathHandler : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;

        [Tooltip("Components switched off when the player dies (motor, dash, abilities, aim).")]
        [SerializeField] private Behaviour[] disableOnDeath;

        private Health health;

        private void Awake() => health = GetComponent<Health>();
        private void OnEnable() => health.Died += OnDied;
        private void OnDisable() => health.Died -= OnDied;

        private void OnDied()
        {
            input.SetGameplayEnabled(false);
            foreach (Behaviour b in disableOnDeath)
                if (b != null) b.enabled = false;
        }
    }
}
