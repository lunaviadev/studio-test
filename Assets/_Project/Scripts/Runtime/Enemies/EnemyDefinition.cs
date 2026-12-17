using Prototype.Core;
using UnityEngine;

namespace Prototype.Enemies
{
    [CreateAssetMenu(menuName = "Prototype/Enemy Definition", fileName = "Enemy_New")]
    public sealed class EnemyDefinition : ScriptableObject
    {
        [Header("Look (so variants read differently at a glance)")]
        [Tooltip("Optional. Replaces the body material when spawned.")]
        [SerializeField] private Material bodyMaterial;
        [SerializeField, Range(0.5f, 2.5f)] private float visualScale = 1f;

        [Header("Health")]
        [SerializeField, Range(1f, 1000f)] private float maxHealth = 60f;
        [Tooltip("Multiplies incoming knockback. 0 = immovable, 1 = full push.")]
        [SerializeField, Range(0f, 2f)] private float knockbackTaken = 1f;
        [Tooltip("Seconds the enemy is staggered after being hit. Interrupts its attack wind-up.")]
        [SerializeField, Range(0f, 1.5f)] private float staggerSeconds = 0.3f;

        [Header("Movement")]
        [SerializeField, Range(0.5f, 15f)] private float moveSpeed = 3.5f;
        [SerializeField, Range(1f, 100f)] private float acceleration = 30f;

        [Header("Attack (telegraphed slam around the enemy)")]
        [SerializeField, Range(0.5f, 6f)] private float attackRadius = 1.8f;
        [Tooltip("Distance at which the enemy stops chasing and starts its wind-up.")]
        [SerializeField, Range(0.5f, 6f)] private float attackTriggerDistance = 1.5f;
        [Tooltip("Warning time before the slam lands. This is the player's window to dash out.")]
        [SerializeField, Range(0.1f, 2f)] private float windUpSeconds = 0.55f;
        [Tooltip("Pause after attacking before chasing again.")]
        [SerializeField, Range(0f, 3f)] private float recoverSeconds = 0.7f;
        [SerializeField, Range(0f, 100f)] private float damage = 15f;
        [SerializeField, Range(0f, 40f)] private float knockback = 14f;
        [SerializeField] private HitFeel hitFeel = new HitFeel(0.08f, 0.45f);

        public Material BodyMaterial => bodyMaterial;
        public float VisualScale => visualScale;
        public float MaxHealth => maxHealth;
        public float KnockbackTaken => knockbackTaken;
        public float StaggerSeconds => staggerSeconds;
        public float MoveSpeed => moveSpeed;
        public float Acceleration => acceleration;
        public float AttackRadius => attackRadius;
        public float AttackTriggerDistance => attackTriggerDistance;
        public float WindUpSeconds => windUpSeconds;
        public float RecoverSeconds => recoverSeconds;
        public float Damage => damage;
        public float Knockback => knockback;
        public HitFeel HitFeel => hitFeel;
    }
}
