using UnityEngine;

namespace Prototype.Core
{
    public static class CameraRelative
    {
        public static Vector3 ToWorldPlanar(Vector2 input, Transform view)
        {
            if (view == null)
                return new Vector3(input.x, 0f, input.y);

            Vector3 forward = Vector3.ProjectOnPlane(view.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.0001f)
                forward = Vector3.ProjectOnPlane(view.up, Vector3.up);
            forward.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, forward);

            return forward * input.y + right * input.x;
        }

        public static Vector3 Flatten(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
