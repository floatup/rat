using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypePickupBuilder
    {
        public static void BuildKey(Transform root, int level)
        {
            var position = level switch
            {
                1 => new Vector2(60f, 0.35f),
                2 => new Vector2(10.0f, 1.0f),
                3 => new Vector2(10.0f, 1.0f),
                4 => new Vector2(12.8f, 2.9f),
                5 => new Vector2(12.8f, 2.9f),
                6 => new Vector2(12.8f, 2.9f),
                7 => new Vector2(12.8f, 2.9f),
                8 => new Vector2(12.8f, 2.9f),
                9 => new Vector2(12.8f, 2.9f),
                _ => new Vector2(12.8f, 2.9f)
            };

            CreateKey("Key", position, root, level);
        }

        public static GameObject CreateKey(string name, Vector2 position, Transform parent, int level)
        {
            var key = new GameObject(name);
            key.transform.SetParent(parent, true);
            key.transform.position = position;

            var collider = key.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(1.0f, 0.7f);
            collider.isTrigger = true;
            key.AddComponent<KeyPickup>();

            var gemSprite = PrototypeLevelGemLibrary.GetSprite(level);
            if (gemSprite != null)
            {
                CreateGemVisual(name, gemSprite, key.transform);
            }
            else
            {
                CreateFallbackKeyVisual(name, position, key.transform);
            }

            var bob = key.AddComponent<PrototypeBobAnimation>();
            bob.Amplitude = 0.14f;
            bob.Frequency = 0.6f;
            bob.Phase = position.x * 0.07f;
            return key;
        }

        private static void CreateGemVisual(string name, Sprite sprite, Transform parent)
        {
            var visual = new GameObject(name + " Gem");
            visual.transform.SetParent(parent, false);

            var renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 7;

            var spriteSize = sprite.bounds.size;
            var largestSide = Mathf.Max(spriteSize.x, spriteSize.y);
            var scale = largestSide > 0f ? 0.78f / largestSide : 1f;
            visual.transform.localScale = Vector3.one * scale;
        }

        private static void CreateFallbackKeyVisual(string name, Vector2 position, Transform parent)
        {
            var color = new Color(1f, 0.82f, 0.08f);
            var ring = PrototypeRuntimeFactory.CreateBox(name + " Ring", position + new Vector2(-0.27f, 0f), new Vector2(0.42f, 0.42f), color, parent, false, 7);
            ring.transform.rotation = Quaternion.Euler(0f, 0f, 45f);
            PrototypeRuntimeFactory.CreateBox(name + " Shaft", position + new Vector2(0.20f, 0f), new Vector2(0.62f, 0.13f), color, parent, false, 7);
            PrototypeRuntimeFactory.CreateBox(name + " Tooth", position + new Vector2(0.44f, -0.13f), new Vector2(0.13f, 0.30f), color, parent, false, 7);
        }
    }

    public sealed class KeyPickup : MonoBehaviour
    {
        private bool collected;

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponent<PrototypePlayerController>();
            var state = PrototypeGameState.Instance;
            if (collected || player == null || state == null || state.HasFailed || state.IsComplete)
            {
                return;
            }

            collected = true;
            state.CollectKey();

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

            transform.localScale = Vector3.one * 0.82f;
            transform.name = "Carried Key";

            var renderers = GetComponentsInChildren<SpriteRenderer>();
            for (var i = 0; i < renderers.Length; i++)
            {
                renderers[i].sortingOrder = 9;
            }

            var carriedKey = gameObject.AddComponent<PrototypeCarriedKey>();
            carriedKey.Player = player;
            carriedKey.SnapToPlayer();
            state.RegisterCarriedKey(carriedKey);
        }
    }

    // Kept so older editable scenes do not show Missing Script components.
    public sealed class CoinPickup : MonoBehaviour
    {
    }
}
