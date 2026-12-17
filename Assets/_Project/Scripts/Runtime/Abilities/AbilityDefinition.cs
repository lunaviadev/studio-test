using Prototype.Core;
using UnityEngine;

namespace Prototype.Abilities
{
    public readonly struct AbilityContext
    {
        public readonly GameObject Caster;
        public readonly Team Team;
        public readonly Vector3 Origin;

        public readonly Vector3 Direction;

        public AbilityContext(GameObject caster, Team team, Vector3 origin, Vector3 direction)
        {
            Caster = caster;
            Team = team;
            Origin = origin;
            Direction = direction;
        }
    }

    public abstract class AbilityDefinition : ScriptableObject
    {
        [Header("Presentation")]
        [SerializeField] private string displayName = "New Ability";
        [Tooltip("Tint for this ability's HUD slot.")]
        [SerializeField] private Color uiColor = Color.white;

        [Header("Timing")]
        [Tooltip("Seconds before the ability can be used again.")]
        [SerializeField, Range(0f, 10f)] private float cooldown = 0.5f;

        public string DisplayName => displayName;
        public Color UiColor => uiColor;
        public float Cooldown => cooldown;

        public abstract void Activate(in AbilityContext context);
    }
}
