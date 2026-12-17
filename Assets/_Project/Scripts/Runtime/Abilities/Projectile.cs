using Prototype.Core;
using UnityEngine;

namespace Prototype.Abilities
{
    public sealed class Projectile : MonoBehaviour
    {
        public readonly struct Settings
        {
            public readonly Team Team;
            public readonly GameObject Owner;
            public readonly float Damage, Speed, Range, Radius, Knockback;
            public readonly HitFeel Feel;

            public Settings(Team team, GameObject owner, float damage, float speed, float range,
                            float radius, float knockback, HitFeel feel)
            {
                Team = team; Owner = owner; Damage = damage; Speed = speed;
                Range = range; Radius = radius; Knockback = knockback; Feel = feel;
            }
        }

        private static readonly RaycastHit[] HitBuffer = new RaycastHit[16];

        private Settings settings;
        private float travelled;
        private bool launched;

        public void Launch(in Settings s)
        {
            settings = s;
            launched = true;
        }

        private void Update()
        {
            if (!launched)
                return;

            float step = settings.Speed * Time.deltaTime;
            Vector3 origin = transform.position;
            Vector3 direction = transform.forward;

            if (TryFindHit(origin, direction, step, out RaycastHit hit, out Health target))
            {
                if (target != null)
                {
                    var info = new DamageInfo(settings.Damage, settings.Team, settings.Owner, hit.point,
                                              direction * settings.Knockback, settings.Feel);
                    target.TryApplyDamage(info);
                }
                Destroy(gameObject);
                return;
            }

            transform.position = origin + direction * step;
            travelled += step;
            if (travelled >= settings.Range)
                Destroy(gameObject);
        }

        private bool TryFindHit(Vector3 origin, Vector3 direction, float distance, out RaycastHit nearest, out Health target)
        {
            nearest = default;
            target = null;
            float best = float.MaxValue;

            int count = Physics.SphereCastNonAlloc(origin, settings.Radius, direction, HitBuffer, distance,
                                                   ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                RaycastHit h = HitBuffer[i];
                Health health = h.collider.GetComponentInParent<Health>();
                if (health != null && (health.Team == settings.Team || health.IsDead))
                    continue;

                if (h.distance <= 0f)
                    h.point = origin;

                if (h.distance < best)
                {
                    best = h.distance;
                    nearest = h;
                    target = health;
                }
            }
            return best < float.MaxValue;
        }
    }
}
