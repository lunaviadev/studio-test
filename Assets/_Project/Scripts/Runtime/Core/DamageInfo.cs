using System;
using UnityEngine;

namespace Prototype.Core
{
    public enum Team
    {
        Player,
        Enemy
    }

    [Serializable]
    public struct HitFeel
    {
        [Tooltip("Real-time seconds the game freezes on impact. 0.03-0.08 reads as a crisp hit.")]
        [Range(0f, 0.25f)] public float hitStopSeconds;

        [Tooltip("Camera trauma added on impact (0 = none, 1 = maximum shake).")]
        [Range(0f, 1f)] public float cameraShake;

        public HitFeel(float hitStopSeconds, float cameraShake)
        {
            this.hitStopSeconds = hitStopSeconds;
            this.cameraShake = cameraShake;
        }
    }

    public readonly struct DamageInfo
    {
        public readonly float Amount;
        public readonly Team SourceTeam;
        public readonly GameObject Source;
        public readonly Vector3 HitPoint;

        public readonly Vector3 Knockback;

        public readonly HitFeel Feel;

        public DamageInfo(float amount, Team sourceTeam, GameObject source, Vector3 hitPoint,
                          Vector3 knockback, HitFeel feel)
        {
            Amount = amount;
            SourceTeam = sourceTeam;
            Source = source;
            HitPoint = hitPoint;
            Knockback = knockback;
            Feel = feel;
        }
    }
}
