using UnityEngine;

namespace RatGame.Prototype
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class PrototypeTimeBlockAuthoring : MonoBehaviour
    {
        [Tooltip("Positive values add time; negative values remove time.")]
        public float Seconds = 1f;

        private void OnEnable()
        {
            Configure();
        }

        private void OnValidate()
        {
            Configure();
        }

        public void RefreshPreview()
        {
            Configure();
        }

        private void Configure()
        {
            transform.localScale = Vector3.one;
            PrototypeTimeBallFactory.Configure(gameObject, Seconds, false);
        }
    }
}
