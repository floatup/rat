using UnityEngine;

namespace RatGame.Prototype
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class PrototypeHazardAuthoring : MonoBehaviour
    {
        public Color Color = new(0.86f, 0.12f, 0.11f);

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
            transform.localScale = Vector3.one;
            gameObject.layer = PrototypeLayers.Hazard;

            var renderer = PrototypeAuthoringUtility.GetOrAdd<SpriteRenderer>(gameObject);
            renderer.sprite = PrototypeTrapFactory.TrapSprite != null
                ? PrototypeTrapFactory.TrapSprite
                : PrototypeSprites.Triangle(Color);
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = PrototypeTrapFactory.DefaultSize;
            renderer.sortingOrder = 4;

            var polygonCollider = GetComponent<PolygonCollider2D>();
            if (polygonCollider != null)
            {
                polygonCollider.enabled = false;
            }

            var collider = PrototypeAuthoringUtility.GetOrAdd<BoxCollider2D>(gameObject);
            collider.size = new Vector2(0.72f, 0.82f);
            collider.offset = new Vector2(0f, -0.08f);
            collider.isTrigger = true;
            PrototypeAuthoringUtility.GetOrAdd<HazardTrigger>(gameObject);

            var level = GetComponentInParent<PrototypeLevelAuthoring>();
            transform.position = PrototypeTrapFactory.SnapToGround(transform.position, PrototypeTrapFactory.DefaultSize, level);
        }
    }
}
