using System.Collections.Generic;
using Prototype.Core;
using UnityEngine;

namespace Prototype.Abilities
{
    [CreateAssetMenu(menuName = "Prototype/Abilities/Melee", fileName = "Melee_New")]
    public sealed class MeleeAbility : AbilityDefinition
    {
        [Header("Hit")]
        [SerializeField, Range(0f, 200f)] private float damage = 25f;
        [Tooltip("Reach in metres from the caster's centre.")]
        [SerializeField, Range(0.5f, 8f)] private float range = 2.2f;
        [Tooltip("Width of the swing. 360 = hits all around.")]
        [SerializeField, Range(10f, 360f)] private float arcDegrees = 120f;
        [Tooltip("Speed (m/s) the victim is pushed away at.")]
        [SerializeField, Range(0f, 40f)] private float knockback = 12f;

        [Header("Feel")]
        [SerializeField] private HitFeel hitFeel = new HitFeel(0.06f, 0.25f);
        [Tooltip("Optional swing visual spawned at the caster. Scaled to match range and arc.")]
        [SerializeField] private MeleeSwingVisual swingVisual;

        private static readonly Collider[] OverlapBuffer = new Collider[32];
        private static readonly HashSet<Health> HitThisSwing = new HashSet<Health>();

        public float Range => range;
        public float ArcDegrees => arcDegrees;

        public override void Activate(in AbilityContext context)
        {
            if (swingVisual != null)
            {
                MeleeSwingVisual visual = Instantiate(swingVisual, context.Origin, Quaternion.LookRotation(context.Direction));
                visual.Play(range, arcDegrees);
            }

            int count = Physics.OverlapSphereNonAlloc(context.Origin, range, OverlapBuffer, ~0, QueryTriggerInteraction.Ignore);
            HitThisSwing.Clear();

            for (int i = 0; i < count; i++)
            {
                Health target = OverlapBuffer[i].GetComponentInParent<Health>();
                if (target == null || target.Team == context.Team || !HitThisSwing.Add(target))
                    continue;

                Vector3 toTarget = CameraRelative.Flatten(target.transform.position - context.Origin);
                if (!IsInsideArc(toTarget, context.Direction))
                    continue;

                Vector3 push = (toTarget.sqrMagnitude > 0.0001f ? toTarget.normalized : context.Direction) * knockback;
                var info = new DamageInfo(damage, context.Team, context.Caster,
                                          OverlapBuffer[i].ClosestPoint(context.Origin), push, hitFeel);
                target.TryApplyDamage(info);
            }
        }

        private bool IsInsideArc(Vector3 toTarget, Vector3 forward)
        {
            if (arcDegrees >= 359f || toTarget.sqrMagnitude < 0.0001f)
                return true;
            return Vector3.Angle(forward, toTarget) <= arcDegrees * 0.5f;
        }
    }
}
