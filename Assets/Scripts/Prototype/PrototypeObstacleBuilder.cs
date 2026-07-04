using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeObstacleBuilder
    {
        public static void Build(Transform root, int level)
        {
            BuildTraps(root, level);
        }

        private static void BuildTraps(Transform root, int level)
        {
            var positions = level switch
            {
                1 => new[] { new Vector2(0.2f, -2.45f), new Vector2(13.8f, -2.45f), new Vector2(15.0f, -2.45f), new Vector2(19.0f, -2.45f), new Vector2(20.2f, -2.45f) },
                2 => new[] { new Vector2(0.2f, -2.45f), new Vector2(13.8f, -2.45f), new Vector2(19.0f, -2.45f) },
                3 => new[] { new Vector2(-0.8f, -2.45f), new Vector2(0.4f, -2.45f), new Vector2(13.8f, -2.45f), new Vector2(19.0f, -2.45f) },
                4 => new[] { new Vector2(-0.8f, -2.45f), new Vector2(0.4f, -2.45f), new Vector2(13.8f, -2.45f), new Vector2(19.0f, -2.45f), new Vector2(23.0f, -2.45f) },
                _ => new[] { new Vector2(-0.8f, -2.45f), new Vector2(0.4f, -2.45f), new Vector2(13.8f, -2.45f), new Vector2(19.0f, -2.45f), new Vector2(20.2f, -2.45f), new Vector2(23.0f, -2.45f) }
            };

            for (var i = 0; i < positions.Length; i++)
            {
                CreateTrap($"Trap {i + 1}", positions[i], root);
            }
        }

        private static void CreateTrap(string name, Vector2 position, Transform parent)
        {
            PrototypeTrapFactory.Create(name, position, PrototypeTrapFactory.DefaultSize, parent);
        }

    }
}
