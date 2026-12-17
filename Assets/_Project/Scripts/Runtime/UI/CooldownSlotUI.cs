using UnityEngine;
using UnityEngine.UI;

namespace Prototype.UI
{
    public sealed class CooldownSlotUI : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private Image cooldownOverlay;
        [SerializeField] private Text label;
        [Tooltip("Scale punch when the ability becomes ready again.")]
        [SerializeField, Range(1f, 1.5f)] private float readyPunch = 1.15f;

        private float startedAt;
        private float duration;
        private float punch;

        private void Awake() => enabled = false;

        public void Setup(string text, Color color)
        {
            if (label != null) label.text = text;
            if (background != null) background.color = color;
            SetFill(0f);
            enabled = false;
        }

        public void BeginCooldown(float seconds)
        {
            if (seconds <= 0f) return;
            startedAt = Time.time;
            duration = seconds;
            punch = 0f;
            SetFill(1f);
            enabled = true;
        }

        private void Update()
        {
            float remaining = 1f - (Time.time - startedAt) / duration;
            if (remaining > 0f)
            {
                SetFill(remaining);
                return;
            }

            SetFill(0f);
            punch += Time.unscaledDeltaTime * 8f;
            float s = Mathf.Lerp(readyPunch, 1f, Mathf.Clamp01(punch));
            transform.localScale = Vector3.one * s;
            if (punch >= 1f)
            {
                transform.localScale = Vector3.one;
                enabled = false;
            }
        }

        private void SetFill(float amount)
        {
            if (cooldownOverlay != null) cooldownOverlay.fillAmount = amount;
        }
    }
}
