using UnityEngine;

namespace RatGame.Prototype
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class PrototypeKeyAuthoring : MonoBehaviour
    {
        [Min(0f)] public float BobAmplitude = 0.14f;
        [Min(0f)] public float BobFrequency = 0.6f;
        public float BobPhase;

        private void OnEnable()
        {
            Configure();
        }

        private void OnValidate()
        {
            Configure();
        }

        private void OnTransformParentChanged()
        {
            Configure();
        }

        private void Configure()
        {
            PrototypeAuthoringUtility.ApplyBox(gameObject, new Color(1f, 0.82f, 0.08f), true, true, 0, 7);
            var level = GetComponentInParent<PrototypeLevelAuthoring>()?.LevelNumber ?? 1;
            var gemSprite = PrototypeLevelGemLibrary.GetSprite(level);
            if (gemSprite != null)
            {
                var renderer = GetComponent<SpriteRenderer>();
                renderer.sprite = gemSprite;
                renderer.color = Color.white;
            }

            PrototypeAuthoringUtility.GetOrAdd<KeyPickup>(gameObject);

            var bob = PrototypeAuthoringUtility.GetOrAdd<PrototypeBobAnimation>(gameObject);
            bob.Amplitude = BobAmplitude;
            bob.Frequency = BobFrequency;
            bob.Phase = BobPhase;
        }
    }
}
