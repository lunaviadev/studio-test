using Prototype.Core;
using UnityEngine;

namespace Prototype.Feedback
{
    public sealed class GameFeelDirector : MonoBehaviour
    {
        [SerializeField] private HitStop hitStop;
        [SerializeField] private CameraShake cameraShake;

        private void OnEnable() => Health.AnyDamaged += OnAnyDamaged;
        private void OnDisable() => Health.AnyDamaged -= OnAnyDamaged;

        private void OnAnyDamaged(Health victim, DamageInfo info)
        {
            if (hitStop != null) hitStop.Trigger(info.Feel.hitStopSeconds);
            if (cameraShake != null) cameraShake.AddTrauma(info.Feel.cameraShake);
        }
    }
}
