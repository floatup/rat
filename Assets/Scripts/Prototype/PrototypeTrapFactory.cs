using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeTrapFactory
    {
        public static readonly Vector2 DefaultSize = Vector2.one;

        private static Sprite trapSprite;

        public static Sprite TrapSprite => trapSprite != null ? trapSprite : trapSprite = Resources.Load<Sprite>("Hazards/Trap");

        public static GameObject Create(string name, Vector2 position, Vector2 size, Transform parent)
        {
            var trap = new GameObject(name);
            trap.transform.SetParent(parent, true);
            trap.transform.position = position;
            trap.layer = PrototypeLayers.Hazard;

            var renderer = trap.AddComponent<SpriteRenderer>();
            renderer.sprite = TrapSprite != null ? TrapSprite : PrototypeSprites.Triangle(new Color(0.86f, 0.12f, 0.11f));
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = size;
            renderer.sortingOrder = 4;

            var collider = trap.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(size.x * 0.72f, size.y * 0.82f);
            collider.offset = new Vector2(0f, -size.y * 0.08f);
            collider.isTrigger = true;
            trap.AddComponent<HazardTrigger>();
            return trap;
        }

        public static Vector2 SnapToGround(Vector2 position, Vector2 size, PrototypeLevelAuthoring level)
        {
            if (level == null)
            {
                return position;
            }

            var grounds = level.GetComponentsInChildren<PrototypeGroundAuthoring>(true);
            var bestPosition = position;
            var bestScore = float.MaxValue;
            for (var i = 0; i < grounds.Length; i++)
            {
                var ground = grounds[i];
                if (!ground.ShowGrassTop)
                {
                    continue;
                }

                var groundSize = (Vector2)ground.transform.lossyScale;
                var halfGroundWidth = Mathf.Abs(groundSize.x) * 0.5f;
                var halfTrapWidth = size.x * 0.5f;
                var minimumX = ground.transform.position.x - halfGroundWidth + halfTrapWidth;
                var maximumX = ground.transform.position.x + halfGroundWidth - halfTrapWidth;
                if (minimumX > maximumX)
                {
                    continue;
                }

                var snappedX = Mathf.Clamp(position.x, minimumX, maximumX);
                var surfaceY = ground.transform.position.y + Mathf.Abs(groundSize.y) * 0.5f;
                var snappedY = surfaceY + size.y * 0.5f;
                var horizontalDistance = Mathf.Abs(position.x - snappedX);
                var verticalDistance = Mathf.Abs(position.y - snappedY);
                var score = horizontalDistance * 4f + verticalDistance;
                if (score < bestScore)
                {
                    bestScore = score;
                    bestPosition = new Vector2(snappedX, snappedY);
                }
            }

            return bestPosition;
        }
    }
}
