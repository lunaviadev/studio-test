using Prototype.Abilities;
using Prototype.Core;
using Prototype.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Prototype.UI
{
    public sealed class HudController : MonoBehaviour
    {
        [Header("Sources")]
        [SerializeField] private Health playerHealth;
        [SerializeField] private AbilityCaster abilityCaster;
        [SerializeField] private PlayerDash playerDash;

        [Header("Widgets")]
        [SerializeField] private Image healthFill;
        [SerializeField] private CooldownSlotUI[] abilitySlots;
        [SerializeField] private string[] abilityBindingHints = { "LMB / X", "RMB / RT" };
        [SerializeField] private CooldownSlotUI dashSlot;
        [SerializeField] private GameObject deathPanel;

        private void Start()
        {
            for (int i = 0; i < abilitySlots.Length; i++)
            {
                AbilityDefinition a = i < abilityCaster.Slots.Count ? abilityCaster.Slots[i] : null;
                string hint = i < abilityBindingHints.Length ? abilityBindingHints[i] : "";
                abilitySlots[i].Setup(a != null ? $"{a.DisplayName}\n{hint}" : "-", a != null ? a.UiColor : Color.gray);
            }
            if (dashSlot != null) dashSlot.Setup("Dash\nSpace / A", new Color(0.55f, 0.8f, 1f));

            OnHealthChanged(playerHealth.Current, playerHealth.Max);
            if (deathPanel != null) deathPanel.SetActive(false);
        }

        private void OnEnable()
        {
            playerHealth.Changed += OnHealthChanged;
            playerHealth.Died += OnPlayerDied;
            abilityCaster.CooldownStarted += OnAbilityCooldown;
            if (playerDash != null) playerDash.CooldownStarted += OnDashCooldown;
        }

        private void OnDisable()
        {
            playerHealth.Changed -= OnHealthChanged;
            playerHealth.Died -= OnPlayerDied;
            abilityCaster.CooldownStarted -= OnAbilityCooldown;
            if (playerDash != null) playerDash.CooldownStarted -= OnDashCooldown;
        }

        private void OnHealthChanged(float current, float max)
        {
            if (healthFill != null) healthFill.fillAmount = max > 0f ? current / max : 0f;
        }

        private void OnAbilityCooldown(int slot, float duration)
        {
            if (slot >= 0 && slot < abilitySlots.Length)
                abilitySlots[slot].BeginCooldown(duration);
        }

        private void OnDashCooldown(float duration)
        {
            if (dashSlot != null) dashSlot.BeginCooldown(duration);
        }

        private void OnPlayerDied()
        {
            if (deathPanel != null) deathPanel.SetActive(true);
        }
    }
}
