using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypePortalBuilder
    {
        private static readonly Vector2 DefaultEntrance = new(-2.5f, -1.85f);
        private static readonly Vector2 DefaultExit = new(8.8f, -1.85f);
        private static readonly Vector2 DefaultSize = new(1.25f, 2.2f);

        public static void Build(Transform root, int level)
        {
            CreatePair(root, $"Portal {level}", DefaultEntrance, DefaultExit, DefaultSize, DefaultSize);
        }

        public static void Build(Transform root, PrototypeLevelAuthoring authoring, int level)
        {
            var entrances = authoring.GetComponentsInChildren<PrototypePortalEntranceAuthoring>(true);
            var exits = authoring.GetComponentsInChildren<PrototypePortalExitAuthoring>(true);
            if (entrances.Length == 0 && exits.Length == 0)
            {
                Build(root, level);
                return;
            }

            for (var i = 0; i < entrances.Length; i++)
            {
                var entrance = entrances[i];
                var exit = FindExit(exits, entrance.PortalId);
                if (exit == null)
                {
                    Debug.LogWarning($"Portal entrance {entrance.name} has no exit with Portal Id {entrance.PortalId}.");
                    continue;
                }

                CreatePair(
                    root,
                    $"Portal {entrance.PortalId}",
                    entrance.transform.position,
                    exit.transform.position,
                    entrance.transform.lossyScale,
                    exit.transform.lossyScale);
            }
        }

        private static PrototypePortalExitAuthoring FindExit(PrototypePortalExitAuthoring[] exits, int portalId)
        {
            for (var i = 0; i < exits.Length; i++)
            {
                if (exits[i].PortalId == portalId)
                {
                    return exits[i];
                }
            }

            return null;
        }

        public static void CreatePair(Transform root, string name, Vector2 entrancePosition, Vector2 exitPosition, Vector2 entranceSize, Vector2 exitSize)
        {
            var entrance = new GameObject(name + " Entrance");
            entrance.transform.SetParent(root, true);
            entrance.transform.position = entrancePosition;

            var collider = entrance.AddComponent<BoxCollider2D>();
            collider.size = entranceSize;
            collider.isTrigger = true;

            var portal = entrance.AddComponent<OneWayPortalEntrance>();
            portal.ExitPosition = exitPosition;
            CreateVisual(entrance.transform, PrototypePortalSpriteLibrary.Entrance, entranceSize, new Color(0.10f, 0.78f, 1f, 0.78f), 0f);

            var exit = new GameObject(name + " Exit");
            exit.transform.SetParent(root, true);
            exit.transform.position = exitPosition;
            CreateVisual(exit.transform, PrototypePortalSpriteLibrary.Exit, exitSize, new Color(1f, 0.42f, 0.08f, 0.78f), 0.5f);
        }

        private static void CreateVisual(Transform parent, Sprite sprite, Vector2 size, Color fallbackColor, float phase)
        {
            var main = CreateSpriteObject("Portal Visual", parent, sprite, size, fallbackColor, 6);
            var mainPulse = main.AddComponent<PrototypePortalPulse>();
            mainPulse.Phase = phase;

            var glow = CreateSpriteObject("Portal Glow", parent, sprite, size, fallbackColor, 5);
            glow.transform.localScale = Vector3.one * 1.1f;
            var glowPulse = glow.AddComponent<PrototypePortalPulse>();
            glowPulse.Phase = phase + 0.5f;
            glowPulse.MinimumAlpha = 0.10f;
            glowPulse.MaximumAlpha = 0.32f;
            glowPulse.ScaleAmount = 0.07f;
            glowPulse.RotationAmount = 2.2f;
        }

        private static GameObject CreateSpriteObject(string name, Transform parent, Sprite sprite, Vector2 size, Color fallbackColor, int sortingOrder)
        {
            var visual = new GameObject(name);
            visual.transform.SetParent(parent, false);

            var renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite != null ? sprite : PrototypeSprites.Square(fallbackColor);
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = size;
            renderer.sortingOrder = sortingOrder;
            return visual;
        }
    }

    public sealed class OneWayPortalEntrance : MonoBehaviour
    {
        public Vector2 ExitPosition;
        public Vector2 ExitOffset = new(1.25f, 0f);

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponent<PrototypePlayerController>();
            var state = PrototypeGameState.Instance;
            if (player == null || state == null || state.IsComplete || state.HasFailed || state.IsGameMenuOpen)
            {
                return;
            }

            var body = player.GetComponent<Rigidbody2D>();
            var destination = ExitPosition + ExitOffset;
            if (body != null)
            {
                body.position = destination;
                body.linearVelocity = new Vector2(2f, 0f);
            }
            else
            {
                player.transform.position = destination;
            }
        }
    }

    public sealed class PrototypePortalPulse : MonoBehaviour
    {
        public float Phase;
        public float MinimumAlpha = 0.72f;
        public float MaximumAlpha = 1f;
        public float ScaleAmount = 0.035f;
        public float RotationAmount = 1.2f;

        private SpriteRenderer spriteRenderer;
        private Vector3 baseScale;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            baseScale = transform.localScale;
        }

        private void Update()
        {
            if (spriteRenderer == null)
            {
                return;
            }

            var wave = (Mathf.Sin((Time.time * 0.65f + Phase) * Mathf.PI * 2f) + 1f) * 0.5f;
            var alpha = Mathf.Lerp(MinimumAlpha, MaximumAlpha, wave);
            spriteRenderer.color = new Color(1f, 1f, 1f, alpha);
            transform.localScale = baseScale * (1f + (wave - 0.5f) * 2f * ScaleAmount);
            transform.localRotation = Quaternion.Euler(0f, 0f, (wave - 0.5f) * 2f * RotationAmount);
        }
    }
}
