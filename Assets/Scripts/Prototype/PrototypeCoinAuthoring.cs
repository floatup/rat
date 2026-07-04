using UnityEngine;

namespace RatGame.Prototype
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class PrototypeCoinAuthoring : MonoBehaviour
    {
        [Min(0f)] public float BobAmplitude = 0.16f;
        [Min(0f)] public float BobFrequency = 1.8f;
        public float BobPhase;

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
            PrototypeAuthoringUtility.ApplyBox(gameObject, new Color(0.55f, 0.55f, 0.55f, 0.35f), false, false, 0, 1);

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

            var bob = GetComponent<PrototypeBobAnimation>();
            if (bob != null)
            {
                bob.enabled = false;
            }
        }
    }
}
