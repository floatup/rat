using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeTimeBallFactory
    {
        private const float VisualSize = 0.9f;

        private static Sprite plusSprite;
        private static Sprite minusSprite;

        public static GameObject Create(string name, Vector2 position, float seconds, Transform parent)
        {
            var ball = new GameObject(name);
            ball.transform.SetParent(parent, true);
            ball.transform.position = position;
            Configure(ball, seconds, true);
            return ball;
        }

        public static void Configure(GameObject ball, float seconds, bool animate)
        {
            var rootRenderer = ball.GetComponent<SpriteRenderer>();
            if (rootRenderer != null)
            {
                rootRenderer.enabled = false;
            }

            SetLegacyMarkActive(ball.transform, "Mark A", false);
            SetLegacyMarkActive(ball.transform, "Mark B", false);

            var collider = PrototypeAuthoringUtility.GetOrAdd<BoxCollider2D>(ball);
            collider.size = new Vector2(0.72f, 0.72f);
            collider.isTrigger = true;

            var pickup = PrototypeAuthoringUtility.GetOrAdd<TimeBlockPickup>(ball);
            pickup.Seconds = seconds;

            var sprite = GetSprite(seconds);
            var fallback = seconds >= 0f ? new Color(0.12f, 0.78f, 0.95f) : new Color(0.92f, 0.18f, 0.30f);
            var visual = ConfigureSpriteChild(ball.transform, "Ball Visual", sprite, fallback, VisualSize, 8);
            var glow = ConfigureSpriteChild(ball.transform, "Ball Glow", sprite, fallback, VisualSize * 1.18f, 7);
            glow.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.28f);
            ConfigureLabel(ball.transform, seconds);

            if (!animate)
            {
                var existingMotion = ball.GetComponent<PrototypeTimeBallMotion>();
                if (existingMotion != null)
                {
                    existingMotion.enabled = false;
                }

                return;
            }

            var motion = PrototypeAuthoringUtility.GetOrAdd<PrototypeTimeBallMotion>(ball);
            motion.enabled = true;
            motion.Visual = visual.transform;
            motion.Glow = glow.transform;
            motion.Direction = seconds >= 0f ? 1f : -1f;

            var bob = PrototypeAuthoringUtility.GetOrAdd<PrototypeBobAnimation>(ball);
            bob.Amplitude = 0.08f;
            bob.Frequency = 0.65f;
            bob.Phase = ball.transform.position.x * 0.05f;
        }

        private static Sprite GetSprite(float seconds)
        {
            if (seconds >= 0f)
            {
                return plusSprite != null ? plusSprite : plusSprite = Resources.Load<Sprite>("TimeBalls/TimePlus");
            }

            return minusSprite != null ? minusSprite : minusSprite = Resources.Load<Sprite>("TimeBalls/TimeMinus");
        }

        private static GameObject ConfigureSpriteChild(Transform parent, string name, Sprite sprite, Color fallback, float size, int sortingOrder)
        {
            var child = parent.Find(name);
            if (child == null)
            {
                child = new GameObject(name).transform;
                child.SetParent(parent, false);
            }

            child.gameObject.SetActive(true);
            child.localPosition = Vector3.zero;
            child.localRotation = Quaternion.identity;
            child.localScale = Vector3.one;

            var renderer = PrototypeAuthoringUtility.GetOrAdd<SpriteRenderer>(child.gameObject);
            renderer.sprite = sprite != null ? sprite : PrototypeSprites.Square(fallback);
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = Vector2.one * size;
            renderer.sortingOrder = sortingOrder;
            return child.gameObject;
        }

        private static void ConfigureLabel(Transform parent, float seconds)
        {
            var labelTransform = parent.Find("Time Label");
            if (labelTransform == null)
            {
                labelTransform = new GameObject("Time Label").transform;
                labelTransform.SetParent(parent, false);
            }

            labelTransform.gameObject.SetActive(true);
            labelTransform.localPosition = new Vector3(0f, 0f, -0.1f);
            labelTransform.localRotation = Quaternion.identity;
            labelTransform.localScale = Vector3.one;

            var magnitude = Mathf.Abs(seconds);
            var text = $"{(seconds >= 0f ? "+" : "-")}{magnitude:0.#}";
            var textMesh = PrototypeAuthoringUtility.GetOrAdd<TextMesh>(labelTransform.gameObject);
            textMesh.text = text;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.alignment = TextAlignment.Center;
            textMesh.fontSize = 64;
            textMesh.characterSize = text.Length > 2 ? 0.065f : 0.08f;
            textMesh.fontStyle = FontStyle.Bold;
            textMesh.color = Color.white;

            var renderer = labelTransform.GetComponent<MeshRenderer>();
            var font = PrototypeChineseFontProvider.WritingFont;
            if (font != null)
            {
                textMesh.font = font;
                renderer.sharedMaterial = font.material;
            }

            renderer.sortingOrder = 9;
        }

        private static void SetLegacyMarkActive(Transform parent, string name, bool active)
        {
            var mark = parent.Find(name);
            if (mark != null)
            {
                mark.gameObject.SetActive(active);
            }
        }
    }

    public sealed class PrototypeTimeBallMotion : MonoBehaviour
    {
        public Transform Visual;
        public Transform Glow;
        public float Direction = 1f;

        private Vector3 visualScale;
        private Vector3 glowScale;
        private bool initialized;

        private void Update()
        {
            if (Visual == null || Glow == null)
            {
                return;
            }

            if (!initialized)
            {
                visualScale = Visual.localScale;
                glowScale = Glow.localScale;
                initialized = true;
            }

            var time = Time.time;
            Visual.localRotation = Quaternion.Euler(0f, 0f, time * 12f * Direction);
            Glow.localRotation = Quaternion.Euler(0f, 0f, -time * 8f * Direction);

            var pulse = (Mathf.Sin(time * 1.5f) + 1f) * 0.5f;
            Visual.localScale = visualScale * Mathf.Lerp(0.97f, 1.03f, pulse);
            Glow.localScale = glowScale * Mathf.Lerp(0.96f, 1.12f, pulse);

            var glowRenderer = Glow.GetComponent<SpriteRenderer>();
            glowRenderer.color = new Color(1f, 1f, 1f, Mathf.Lerp(0.16f, 0.38f, pulse));
        }
    }
}
