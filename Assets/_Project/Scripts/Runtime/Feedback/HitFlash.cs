using Prototype.Core;
using UnityEngine;

namespace Prototype.Feedback
{
    [RequireComponent(typeof(Health))]
    public sealed class HitFlash : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Renderer[] renderers;
        [SerializeField] private Color flashColor = Color.white;
        [SerializeField, Range(0.02f, 0.3f)] private float duration = 0.08f;

        private Health health;
        private MaterialPropertyBlock block;
        private float endsAt;
        private bool flashing;

        private void Awake()
        {
            health = GetComponent<Health>();
            block = new MaterialPropertyBlock();
            if (renderers == null || renderers.Length == 0)
                renderers = GetComponentsInChildren<Renderer>();
        }

        private void OnEnable() => health.Damaged += OnDamaged;

        private void OnDisable()
        {
            health.Damaged -= OnDamaged;
            Clear();
        }

        private void OnDamaged(DamageInfo _)
        {
            block.SetColor(BaseColorId, flashColor);
            foreach (Renderer r in renderers)
                if (r != null) r.SetPropertyBlock(block);

            endsAt = Time.unscaledTime + duration;
            flashing = true;
        }

        private void Update()
        {
            if (flashing && Time.unscaledTime >= endsAt)
                Clear();
        }

        private void Clear()
        {
            flashing = false;
            foreach (Renderer r in renderers)
                if (r != null) r.SetPropertyBlock(null);
        }
    }
}
