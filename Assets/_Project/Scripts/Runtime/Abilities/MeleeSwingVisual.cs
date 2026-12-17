using UnityEngine;

namespace Prototype.Abilities
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class MeleeSwingVisual : MonoBehaviour
    {
        [SerializeField, Range(0.03f, 0.5f)] private float lifetime = 0.14f;
        [SerializeField, Range(4, 64)] private int segments = 24;
        [Tooltip("Height above the caster's origin; keeps the fan off the floor.")]
        [SerializeField] private float heightOffset = -0.8f;

        private Mesh mesh;
        private float age;

        public void Play(float range, float arcDegrees)
        {
            mesh = BuildFan(range, arcDegrees, segments);
            GetComponent<MeshFilter>().sharedMesh = mesh;
            transform.position += Vector3.up * heightOffset;
            transform.localScale = Vector3.one * 0.6f;
        }

        private void Update()
        {
            age += Time.deltaTime;
            float t = age / lifetime;
            float scale = t < 0.33f ? Mathf.Lerp(0.6f, 1f, t / 0.33f) : Mathf.Lerp(1f, 0f, (t - 0.33f) / 0.67f);
            transform.localScale = Vector3.one * Mathf.Max(0f, scale);

            if (t >= 1f)
                Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
        }

        private static Mesh BuildFan(float radius, float arcDegrees, int segments)
        {
            var vertices = new Vector3[segments + 2];
            var triangles = new int[segments * 3];
            float half = arcDegrees * 0.5f * Mathf.Deg2Rad;

            vertices[0] = Vector3.zero;
            for (int i = 0; i <= segments; i++)
            {
                float a = Mathf.Lerp(-half, half, i / (float)segments);
                vertices[i + 1] = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * radius;
            }

            for (int i = 0; i < segments; i++)
            {
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = i + 2;
            }

            var m = new Mesh { name = "MeleeFan", vertices = vertices, triangles = triangles };
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }
    }
}
