using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeTimeBlockBuilder
    {
        public static void Build(Transform root, int level)
        {
            var timeBlocks = PrototypeLevelSettings.GetTimeBlocksForLevel(level);
            for (var i = 0; i < timeBlocks.Length; i++)
            {
                var spec = timeBlocks[i];
                PrototypeTimeBallFactory.Create($"Time Ball {i + 1}", spec.Position, spec.Seconds, root);
            }
        }
    }

    public sealed class TimeBlockPickup : MonoBehaviour
    {
        public float Seconds = 1f;

        private bool collected;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (collected || other.GetComponent<PrototypePlayerController>() == null)
            {
                return;
            }

            collected = true;
            PrototypeGameState.Instance?.CollectTimeBall(Seconds);
            Destroy(gameObject);
        }
    }
}
