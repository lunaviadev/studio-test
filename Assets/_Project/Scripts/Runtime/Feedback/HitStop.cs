using UnityEngine;

namespace Prototype.Feedback
{
    public sealed class HitStop : MonoBehaviour
    {
        [Tooltip("Time scale during the freeze. 0 is a hard stop; ~0.05 keeps a hint of motion.")]
        [SerializeField, Range(0f, 0.5f)] private float frozenTimeScale = 0.02f;

        [Tooltip("Upper limit for a single freeze, whatever is requested.")]
        [SerializeField, Range(0.02f, 0.5f)] private float maxSeconds = 0.15f;

        private float endsAt;
        private bool active;

        public void Trigger(float seconds)
        {
            if (seconds <= 0f || !isActiveAndEnabled)
                return;

            float now = Time.unscaledTime;
            endsAt = Mathf.Max(endsAt, now + Mathf.Min(seconds, maxSeconds));
            active = true;
            Time.timeScale = frozenTimeScale;
        }

        private void Update()
        {
            if (active && Time.unscaledTime >= endsAt)
                Release();
        }

        private void OnDisable() => Release();

        private void Release()
        {
            active = false;
            Time.timeScale = 1f;
        }
    }
}
