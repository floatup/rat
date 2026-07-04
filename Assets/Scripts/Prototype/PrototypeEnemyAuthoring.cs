using UnityEngine;

namespace RatGame.Prototype
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class PrototypeEnemyAuthoring : MonoBehaviour
    {
        public float MinX = 7.2f;
        public float MaxX = 11.2f;

        private void OnEnable()
        {
            Configure();
        }

        private void OnValidate()
        {
            Configure();
        }

        private void Configure()
        {
            var renderer = GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                renderer.enabled = false;
            }

            var collider = GetComponent<Collider2D>();
            if (collider != null)
            {
                collider.enabled = false;
            }

            var body = GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.simulated = false;
            }

            var patrol = GetComponent<EnemyPatrol>();
            if (patrol != null)
            {
                patrol.enabled = false;
            }
        }
    }
}
