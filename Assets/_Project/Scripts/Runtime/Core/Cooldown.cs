using UnityEngine;

namespace Prototype.Core
{
    public sealed class Cooldown
    {
        private float readyAt = float.NegativeInfinity;

        public float Duration { get; private set; }

        public Cooldown(float duration) => SetDuration(duration);

        public void SetDuration(float duration) => Duration = Mathf.Max(0f, duration);

        public bool IsReady(float now) => now >= readyAt;

        public float Remaining(float now) => Mathf.Max(0f, readyAt - now);

        public float NormalisedRemaining(float now) => Duration > 0f ? Remaining(now) / Duration : 0f;

        public void Start(float now) => readyAt = now + Duration;

        public void Reset() => readyAt = float.NegativeInfinity;
    }
}
