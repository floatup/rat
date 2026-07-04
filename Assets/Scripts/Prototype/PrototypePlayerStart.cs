using UnityEngine;

namespace RatGame.Prototype
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class PrototypePlayerStart : MonoBehaviour
    {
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
            PrototypeAuthoringUtility.ApplyBox(gameObject, new Color(0.20f, 0.75f, 0.35f), false, false, 0, 7);
            transform.localScale = new Vector3(0.8f, 1.2f, 1f);
        }
    }
}
