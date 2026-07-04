using UnityEngine;

namespace RatGame.Prototype
{
    public sealed class PrototypeCarriedKey : MonoBehaviour
    {
        public PrototypePlayerController Player;
        public float BackDistance = 0.82f;
        public float WaistHeight = 0.32f;
        public float BobAmplitude = 0.08f;
        public float BobFrequency = 0.6f;

        private void LateUpdate()
        {
            if (Player == null)
            {
                return;
            }

            SnapToPlayer();
        }

        public void SnapToPlayer()
        {
            var backX = -Player.FacingDirection * BackDistance;
            var bobY = Mathf.Sin(Time.time * BobFrequency * Mathf.PI * 2f) * BobAmplitude;
            transform.position = (Vector2)Player.transform.position + new Vector2(backX, WaistHeight + bobY);
        }
    }
}
