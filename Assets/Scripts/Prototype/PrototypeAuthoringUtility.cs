using UnityEngine;

namespace RatGame.Prototype
{
    internal static class PrototypeAuthoringUtility
    {
        public static void ApplyBox(GameObject target, Color color, bool hasCollider, bool isTrigger, int layer, int sortingOrder)
        {
            target.layer = layer;

            var renderer = GetOrAdd<SpriteRenderer>(target);
            renderer.sprite = PrototypeSprites.Square(color);
            renderer.sortingOrder = sortingOrder;

            if (!hasCollider)
            {
                return;
            }

            var collider = GetOrAdd<BoxCollider2D>(target);
            collider.isTrigger = isTrigger;
        }

        public static void ApplySpike(GameObject target, Color color)
        {
            target.layer = PrototypeLayers.Hazard;

            var renderer = GetOrAdd<SpriteRenderer>(target);
            renderer.sprite = PrototypeSprites.Triangle(color);
            renderer.sortingOrder = 4;

            var collider = GetOrAdd<PolygonCollider2D>(target);
            collider.isTrigger = true;
            collider.points = new[]
            {
                new Vector2(-0.45f, -0.5f),
                new Vector2(0.45f, -0.5f),
                new Vector2(0f, 0.5f)
            };
        }

        public static T GetOrAdd<T>(GameObject target) where T : Component
        {
            var component = target.GetComponent<T>();
            return component != null ? component : target.AddComponent<T>();
        }
    }
}
