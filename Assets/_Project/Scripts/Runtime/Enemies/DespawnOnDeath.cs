using Prototype.Core;
using UnityEngine;

namespace Prototype.Enemies
{
    [RequireComponent(typeof(Health))]
    public sealed class DespawnOnDeath : MonoBehaviour
    {
        [SerializeField, Range(0.05f, 2f)] private float shrinkSeconds = 0.25f;

        private Health health;
        private Vector3 startScale;
        private float elapsed = -1f;

        private void Awake() => health = GetComponent<Health>();
        private void OnEnable() => health.Died += OnDied;
        private void OnDisable() => health.Died -= OnDied;

        private void OnDied()
        {
            foreach (Collider c in GetComponentsInChildren<Collider>())
                c.enabled = false;
            startScale = transform.localScale;
            elapsed = 0f;
        }

        private void Update()
        {
            if (elapsed < 0f) return;

            elapsed += Time.deltaTime;
            float t = elapsed / shrinkSeconds;
            float s = t < 0.25f ? Mathf.Lerp(1f, 1.25f, t / 0.25f) : Mathf.Lerp(1.25f, 0f, (t - 0.25f) / 0.75f);
            transform.localScale = startScale * Mathf.Max(0f, s);

            if (t >= 1f) Destroy(gameObject);
        }
    }
}
