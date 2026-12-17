using UnityEngine;

namespace Prototype.Player
{
    [CreateAssetMenu(menuName = "Prototype/Player Movement Settings", fileName = "PlayerMovementSettings")]
    public sealed class PlayerMovementSettings : ScriptableObject
    {
        [Header("Run")]
        [Tooltip("Top run speed in metres per second.")]
        [Range(1f, 20f)] public float moveSpeed = 7.5f;

        [Tooltip("How fast the player reaches top speed. High values = instant, snappy starts.")]
        [Range(10f, 300f)] public float acceleration = 140f;

        [Tooltip("How fast the player stops when input is released. Higher than acceleration avoids drift.")]
        [Range(10f, 300f)] public float deceleration = 200f;

        [Tooltip("Downward acceleration in m/s^2. Keeps the controller glued to slopes and steps.")]
        [Range(-60f, -5f)] public float gravity = -40f;

        [Header("Dash")]
        [Range(1f, 15f)] public float dashDistance = 5f;

        [Tooltip("Seconds the dash lasts. Shorter = punchier.")]
        [Range(0.05f, 0.5f)] public float dashDuration = 0.14f;

        [Range(0f, 3f)] public float dashCooldown = 0.6f;

        [Tooltip("If true the player can't be damaged while dashing.")]
        public bool dashGrantsInvulnerability = true;

        [Header("Being hit")]
        [Tooltip("How quickly knockback velocity bleeds off (m/s lost per second).")]
        [Range(5f, 150f)] public float knockbackDecay = 45f;
    }
}
