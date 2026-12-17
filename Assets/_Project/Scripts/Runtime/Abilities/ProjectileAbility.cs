using Prototype.Core;
using UnityEngine;

namespace Prototype.Abilities
{
    [CreateAssetMenu(menuName = "Prototype/Abilities/Projectile", fileName = "Projectile_New")]
    public sealed class ProjectileAbility : AbilityDefinition
    {
        [Header("Projectile")]
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField, Range(0f, 200f)] private float damage = 15f;
        [SerializeField, Range(1f, 80f)] private float speed = 28f;
        [Tooltip("Distance travelled before the projectile disappears.")]
        [SerializeField, Range(1f, 60f)] private float range = 18f;
        [Tooltip("Collision radius. Bigger = more forgiving aim.")]
        [SerializeField, Range(0.05f, 1.5f)] private float radius = 0.25f;
        [SerializeField, Range(0f, 40f)] private float knockback = 6f;

        [Header("Pattern")]
        [SerializeField, Range(1, 12)] private int count = 1;
        [Tooltip("Total fan angle when count is above 1.")]
        [SerializeField, Range(0f, 180f)] private float spreadDegrees = 30f;
        [Tooltip("How far in front of the caster projectiles spawn.")]
        [SerializeField, Range(0f, 2f)] private float spawnOffset = 0.7f;

        [Header("Feel")]
        [SerializeField] private HitFeel hitFeel = new HitFeel(0.03f, 0.12f);

        public override void Activate(in AbilityContext context)
        {
            if (projectilePrefab == null)
            {
                Debug.LogWarning($"{name}: no projectile prefab assigned.", this);
                return;
            }

            for (int i = 0; i < count; i++)
            {
                float angle = count > 1 ? Mathf.Lerp(-spreadDegrees * 0.5f, spreadDegrees * 0.5f, i / (float)(count - 1)) : 0f;
                Vector3 direction = Quaternion.AngleAxis(angle, Vector3.up) * context.Direction;
                Vector3 position = context.Origin + direction * spawnOffset;

                Projectile p = Instantiate(projectilePrefab, position, Quaternion.LookRotation(direction));
                p.Launch(new Projectile.Settings(context.Team, context.Caster, damage, speed, range, radius,
                                                 knockback, hitFeel));
            }
        }
    }
}
