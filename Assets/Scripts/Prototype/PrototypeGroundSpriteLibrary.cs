using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeGroundSpriteLibrary
    {
        private static Sprite ground;

        public static Sprite Ground => ground != null ? ground : ground = Resources.Load<Sprite>("Terrain/Ground");
    }

    public static class PrototypeGroundLayout
    {
        public const float Thickness = 0.5f;
        public const float UnitWidth = 4.5f;

        public static Vector2 NormalizeSize(Vector2 requestedSize)
        {
            var unitCount = Mathf.Max(1, Mathf.RoundToInt(Mathf.Abs(requestedSize.x) / UnitWidth));
            return new Vector2(unitCount * UnitWidth, Thickness);
        }

        public static Vector2 PreserveTopSurface(Vector2 position, Vector2 requestedSize, Vector2 normalizedSize)
        {
            var top = position.y + Mathf.Abs(requestedSize.y) * 0.5f;
            return new Vector2(position.x, top - normalizedSize.y * 0.5f);
        }
    }
}
