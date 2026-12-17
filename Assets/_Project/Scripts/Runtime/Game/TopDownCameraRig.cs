using UnityEngine;

namespace Prototype.Game
{
    public sealed class TopDownCameraRig : MonoBehaviour
    {
        [SerializeField] private Transform target;

        [Tooltip("Very short smoothing keeps the camera tight to the player (no floaty lag).")]
        [SerializeField, Range(0f, 0.5f)] private float followSmoothTime = 0.06f;

        private Vector3 velocity;

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            if (target != null) transform.position = target.position;
        }

        private void Start()
        {
            if (target != null) transform.position = target.position;
        }

        private void LateUpdate()
        {
            if (target == null) return;
            transform.position = Vector3.SmoothDamp(transform.position, target.position, ref velocity, followSmoothTime);
        }
    }
}
