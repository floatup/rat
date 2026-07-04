using UnityEngine;

namespace RatGame.Prototype
{
    public sealed class PrototypeBobAnimation : MonoBehaviour
    {
        [Min(0f)] public float Amplitude = 0.16f;
        [Min(0f)] public float Frequency = 1.8f;
        public float Phase;

        private Vector3 origin;

        private void OnEnable()
        {
            origin = transform.localPosition;
        }

        private void Update()
        {
            var position = origin;
            position.y += Mathf.Sin((Time.time * Frequency + Phase) * Mathf.PI * 2f) * Amplitude;
            transform.localPosition = position;
        }
    }
}
