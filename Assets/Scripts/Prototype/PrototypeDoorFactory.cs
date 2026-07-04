using System.Collections;
using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeDoorFactory
    {
        public static GameObject Create(string name, Vector2 position, Vector2 size, Color color, Transform parent, int level)
        {
            var door = new GameObject(name);
            door.transform.SetParent(parent, true);
            door.transform.position = position;
            door.layer = PrototypeLayers.Goal;

            var collider = door.AddComponent<BoxCollider2D>();
            collider.size = size;
            collider.isTrigger = true;

            var doorRenderer = CreateDoorVisual(door.transform, size, color);
            var glow = CreateDoorGlow(door.transform, size);

            var gemSlot = CreateGemSlot(name, position + new Vector2(0f, -0.12f), parent, level);
            var sequence = door.AddComponent<PrototypeDoorUnlockSequence>();
            sequence.DoorRenderer = doorRenderer;
            sequence.DoorGlow = glow;
            sequence.GemSlot = gemSlot.transform;
            sequence.GemSlotRenderer = gemSlot.GetComponent<SpriteRenderer>();

            var trigger = door.AddComponent<DoorTrigger>();
            trigger.UnlockSequence = sequence;
            return door;
        }

        private static SpriteRenderer CreateDoorVisual(Transform parent, Vector2 size, Color fallbackColor)
        {
            var visual = new GameObject("Door Visual");
            visual.transform.SetParent(parent, false);

            var renderer = visual.AddComponent<SpriteRenderer>();
            var sprite = PrototypeDoorSpriteLibrary.Door;
            renderer.sprite = sprite != null ? sprite : PrototypeSprites.Square(fallbackColor);
            renderer.sortingOrder = 2;

            var sourceHeight = Mathf.Max(0.001f, renderer.sprite.bounds.size.y);
            visual.transform.localScale = Vector3.one * (size.y / sourceHeight);
            return renderer;
        }

        private static PrototypeDoorGlow CreateDoorGlow(Transform parent, Vector2 size)
        {
            var sprite = PrototypeDoorSpriteLibrary.Door;
            if (sprite == null)
            {
                return null;
            }

            var sourceHeight = Mathf.Max(0.001f, sprite.bounds.size.y);
            var baseScale = size.y / sourceHeight;
            var outer = CreateGlowLayer("Door Outer Glow", parent, sprite, baseScale * 1.10f, 0, new Color(0.48f, 0.24f, 1f, 0.22f));
            var inner = CreateGlowLayer("Door Inner Glow", parent, sprite, baseScale * 1.025f, 3, new Color(0.82f, 0.62f, 1f, 0.14f));

            var glow = parent.gameObject.AddComponent<PrototypeDoorGlow>();
            glow.OuterGlow = outer;
            glow.InnerGlow = inner;
            return glow;
        }

        private static SpriteRenderer CreateGlowLayer(string name, Transform parent, Sprite sprite, float scale, int sortingOrder, Color color)
        {
            var glowObject = new GameObject(name);
            glowObject.transform.SetParent(parent, false);
            glowObject.transform.localScale = Vector3.one * scale;

            var renderer = glowObject.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;
            renderer.color = color;
            return renderer;
        }

        private static GameObject CreateGemSlot(string name, Vector2 position, Transform parent, int level)
        {
            var slot = new GameObject(name + " Gem Slot");
            slot.transform.SetParent(parent, true);
            slot.transform.position = position;

            var renderer = slot.AddComponent<SpriteRenderer>();
            var sprite = PrototypeLevelGemLibrary.GetSprite(level);
            renderer.sprite = sprite;
            renderer.sortingOrder = 4;
            renderer.color = new Color(0.025f, 0.025f, 0.035f, 0.88f);

            if (sprite != null)
            {
                var largestSide = Mathf.Max(sprite.bounds.size.x, sprite.bounds.size.y);
                var scale = largestSide > 0f ? 0.72f / largestSide : 1f;
                slot.transform.localScale = Vector3.one * scale;
            }

            return slot;
        }
    }

    public sealed class PrototypeDoorUnlockSequence : MonoBehaviour
    {
        public SpriteRenderer DoorRenderer;
        public PrototypeDoorGlow DoorGlow;
        public Transform GemSlot;
        public SpriteRenderer GemSlotRenderer;

        private bool playing;

        public void Play(PrototypeGameState state)
        {
            if (!playing)
            {
                StartCoroutine(AnimateUnlock(state));
            }
        }

        private IEnumerator AnimateUnlock(PrototypeGameState state)
        {
            playing = true;
            var carriedKey = state.CarriedKey != null
                ? state.CarriedKey
                : Object.FindFirstObjectByType<PrototypeCarriedKey>();

            if (carriedKey == null || GemSlot == null)
            {
                state.FinishDoorUnlock();
                yield break;
            }

            carriedKey.enabled = false;
            carriedKey.Player = null;

            var gem = carriedKey.transform;
            var startPosition = gem.position;
            var startScale = gem.localScale;
            var startRotation = gem.rotation;
            var targetScale = Vector3.one * 0.92f;
            const float insertDuration = 1.2f;

            for (var elapsed = 0f; elapsed < insertDuration; elapsed += Time.deltaTime)
            {
                var progress = Mathf.Clamp01(elapsed / insertDuration);
                var eased = progress * progress * (3f - 2f * progress);
                gem.position = Vector3.Lerp(startPosition, GemSlot.position, eased);
                gem.localScale = Vector3.Lerp(startScale, targetScale, eased);
                gem.rotation = startRotation * Quaternion.Euler(0f, 0f, 360f * eased);
                yield return null;
            }

            gem.position = GemSlot.position;
            gem.localScale = targetScale;
            gem.rotation = Quaternion.identity;
            if (GemSlotRenderer != null)
            {
                GemSlotRenderer.enabled = false;
            }

            var gemRenderers = gem.GetComponentsInChildren<SpriteRenderer>();
            var gemColors = new Color[gemRenderers.Length];
            for (var i = 0; i < gemRenderers.Length; i++)
            {
                gemRenderers[i].sortingOrder = 4;
                gemColors[i] = gemRenderers[i].color;
            }

            const float settleDuration = 0.35f;
            for (var elapsed = 0f; elapsed < settleDuration; elapsed += Time.deltaTime)
            {
                var progress = Mathf.Clamp01(elapsed / settleDuration);
                var pulse = 1f + Mathf.Sin(progress * Mathf.PI) * 0.15f;
                gem.localScale = targetScale * pulse;
                yield return null;
            }

            gem.localScale = targetScale;
            DoorGlow?.PlayUnlockBurst();
            if (DoorRenderer != null)
            {
                var startColor = DoorRenderer.color;
                const float fadeDuration = 0.4f;
                for (var elapsed = 0f; elapsed < fadeDuration; elapsed += Time.deltaTime)
                {
                    var progress = Mathf.Clamp01(elapsed / fadeDuration);
                    var opacity = 1f - progress * 0.78f;
                    DoorRenderer.color = new Color(startColor.r, startColor.g, startColor.b, startColor.a * opacity);
                    for (var i = 0; i < gemRenderers.Length; i++)
                    {
                        var gemColor = gemColors[i];
                        gemRenderers[i].color = new Color(gemColor.r, gemColor.g, gemColor.b, gemColor.a * opacity);
                    }

                    if (DoorGlow != null)
                    {
                        DoorGlow.Opacity = opacity;
                    }
                    yield return null;
                }
            }

            state.FinishDoorUnlock();
        }
    }

    public sealed class PrototypeDoorGlow : MonoBehaviour
    {
        public SpriteRenderer OuterGlow;
        public SpriteRenderer InnerGlow;
        public float Opacity = 1f;

        private float burst;
        private Vector3 outerScale;
        private Vector3 innerScale;

        private void Start()
        {
            if (OuterGlow != null)
            {
                outerScale = OuterGlow.transform.localScale;
            }

            if (InnerGlow != null)
            {
                innerScale = InnerGlow.transform.localScale;
            }
        }

        private void Update()
        {
            if (OuterGlow == null || InnerGlow == null)
            {
                return;
            }

            if (outerScale == Vector3.zero)
            {
                outerScale = OuterGlow.transform.localScale;
                innerScale = InnerGlow.transform.localScale;
            }

            burst = Mathf.MoveTowards(burst, 0f, Time.deltaTime * 1.2f);
            var pulse = (Mathf.Sin(Time.time * Mathf.PI * 1.1f) + 1f) * 0.5f;
            OuterGlow.transform.localScale = outerScale * (1f + pulse * 0.035f + burst * 0.08f);
            InnerGlow.transform.localScale = innerScale * (1f + pulse * 0.018f + burst * 0.05f);
            OuterGlow.color = new Color(0.48f, 0.24f, 1f, (0.14f + pulse * 0.10f + burst * 0.28f) * Opacity);
            InnerGlow.color = new Color(0.82f, 0.62f, 1f, (0.09f + pulse * 0.08f + burst * 0.34f) * Opacity);
        }

        public void PlayUnlockBurst()
        {
            burst = 1f;
        }
    }

    public static class PrototypeDoorSpriteLibrary
    {
        private static Sprite door;

        public static Sprite Door => door != null ? door : door = Resources.Load<Sprite>("Doors/Door");
    }
}
