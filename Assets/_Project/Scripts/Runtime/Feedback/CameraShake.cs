using UnityEngine;

namespace Prototype.Feedback
{
    public sealed class CameraShake : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float maxOffset = 0.35f;
        [SerializeField, Range(0f, 10f)] private float maxRollDegrees = 2.5f;
        [SerializeField, Range(1f, 60f)] private float frequency = 25f;
        [Tooltip("Trauma lost per second.")]
        [SerializeField, Range(0.1f, 5f)] private float decay = 2.2f;

        private Vector3 restPosition;
        private Quaternion restRotation;
        private float trauma;
        private float seed;

        public float Trauma => trauma;

        private void Awake()
        {
            restPosition = transform.localPosition;
            restRotation = transform.localRotation;
            seed = Random.value * 100f;
        }

        public void AddTrauma(float amount) => trauma = Mathf.Clamp01(trauma + amount);

        private void LateUpdate()
        {
            if (trauma <= 0f)
                return;

            trauma = Mathf.Max(0f, trauma - decay * Time.unscaledDeltaTime);
            float shake = trauma * trauma;
            float t = Time.unscaledTime * frequency;

            var offset = new Vector3(Noise(seed, t), Noise(seed + 1f, t), 0f) * (maxOffset * shake);
            float roll = Noise(seed + 2f, t) * maxRollDegrees * shake;

            transform.localPosition = restPosition + offset;
            transform.localRotation = restRotation * Quaternion.Euler(0f, 0f, roll);
        }

        private static float Noise(float s, float t) => Mathf.PerlinNoise(s, t) * 2f - 1f;
    }
}
