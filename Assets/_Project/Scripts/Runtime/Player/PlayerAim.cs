using Prototype.Core;
using UnityEngine;

namespace Prototype.Player
{
    public sealed class PlayerAim : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private Camera viewCamera;

        public Vector3 AimDirection { get; private set; } = Vector3.forward;

        private void Awake()
        {
            if (viewCamera == null) viewCamera = Camera.main;
            AimDirection = CameraRelative.Flatten(transform.forward).normalized;
        }

        private void Update()
        {
            if (TryGetAim(out Vector3 direction))
            {
                AimDirection = direction;
                transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
            }
        }

        private bool TryGetAim(out Vector3 direction)
        {
            direction = default;

            if (input.UsingStickAim)
            {
                Vector2 stick = input.AimStick;
                if (stick.sqrMagnitude > 0.01f)
                    return Normalise(CameraRelative.ToWorldPlanar(stick, viewCamera.transform), out direction);

                return Normalise(motor.DesiredDirection, out direction);
            }

            Ray ray = viewCamera.ScreenPointToRay(input.PointerPosition);
            var ground = new Plane(Vector3.up, transform.position);
            if (!ground.Raycast(ray, out float distance))
                return false;

            return Normalise(CameraRelative.Flatten(ray.GetPoint(distance) - transform.position), out direction);
        }

        private static bool Normalise(Vector3 v, out Vector3 direction)
        {
            direction = default;
            if (v.sqrMagnitude < 0.0025f)
                return false;
            direction = v.normalized;
            return true;
        }
    }
}
