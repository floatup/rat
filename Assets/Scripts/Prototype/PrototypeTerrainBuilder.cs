using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeTerrainBuilder
    {
        public static void Build(Transform root, int level)
        {
            if (level == 1)
            {
                BuildLevelOneTerrain(root);
                return;
            }

            BuildVariantTerrain(root, level);
        }

        private static void BuildLevelOneTerrain(Transform root)
        {
            var ground = new Color(0.38f, 0.24f, 0.13f);
            var grass = new Color(0.21f, 0.67f, 0.24f);
            var brick = new Color(0.73f, 0.38f, 0.18f);
            var stone = new Color(0.52f, 0.56f, 0.58f);

            PrototypeRuntimeFactory.CreatePlatform("Start Ground", new Vector2(-5.5f, -3.2f), new Vector2(13.5f, 0.5f), ground, grass, root);
            PrototypeRuntimeFactory.CreatePlatform("Middle Ground", new Vector2(9.2f, -3.2f), new Vector2(13.5f, 0.5f), ground, grass, root);
            PrototypeRuntimeFactory.CreatePlatform("Finish Ground", new Vector2(26.15f, -3.2f), new Vector2(18f, 0.5f), ground, grass, root);

            PrototypeRuntimeFactory.CreatePlatform("Step 1", new Vector2(-0.2f, -1.625f), new Vector2(4.5f, 0.5f), brick, grass, root);
            PrototypeRuntimeFactory.CreatePlatform("Step 2", new Vector2(2.9f, -0.525f), new Vector2(4.5f, 0.5f), brick, grass, root);
            PrototypeRuntimeFactory.CreatePlatform("High Platform", new Vector2(7.2f, 0.825f), new Vector2(4.5f, 0.5f), brick, grass, root);
            PrototypeRuntimeFactory.CreatePlatform("Tiny Platform", new Vector2(12.1f, -0.225f), new Vector2(4.5f, 0.5f), stone, grass, root);
            PrototypeRuntimeFactory.CreatePlatform("Middle Platform", new Vector2(17.4f, 0.575f), new Vector2(4.5f, 0.5f), brick, grass, root);
            PrototypeRuntimeFactory.CreatePlatform("Last Jump", new Vector2(22.2f, -0.975f), new Vector2(4.5f, 0.5f), stone, grass, root);

        }

        private static void BuildVariantTerrain(Transform root, int level)
        {
            var ground = new Color(0.34f, 0.24f, 0.16f);
            var grass = Color.Lerp(new Color(0.21f, 0.67f, 0.24f), new Color(0.24f, 0.58f, 0.86f), (level - 2) * 0.25f);
            var brick = Color.Lerp(new Color(0.73f, 0.38f, 0.18f), new Color(0.58f, 0.52f, 0.74f), (level - 2) * 0.25f);
            var stone = new Color(0.52f, 0.56f, 0.58f);
            var heightShift = (level - 2) * 0.25f;

            PrototypeRuntimeFactory.CreatePlatform("Start Ground", new Vector2(-5.5f, -3.2f), new Vector2(13.5f, 0.5f), ground, grass, root);
            PrototypeRuntimeFactory.CreatePlatform("Middle Ground", new Vector2(9.2f, -3.2f), new Vector2(13.5f, 0.5f), ground, grass, root);
            PrototypeRuntimeFactory.CreatePlatform("Finish Ground", new Vector2(26.15f, -3.2f), new Vector2(18f, 0.5f), ground, grass, root);
            PrototypeRuntimeFactory.CreatePlatform("Low Step", new Vector2(-0.6f, -1.675f + heightShift), new Vector2(4.5f, 0.5f), brick, grass, root);
            PrototypeRuntimeFactory.CreatePlatform("Bridge A", new Vector2(3.0f, -0.425f + heightShift), new Vector2(4.5f, 0.5f), stone, grass, root);
            PrototypeRuntimeFactory.CreatePlatform("Bridge B", new Vector2(6.0f, 0.875f + heightShift), new Vector2(4.5f, 0.5f), brick, grass, root);
            PrototypeRuntimeFactory.CreatePlatform("Bridge C", new Vector2(10.0f, 0.225f), new Vector2(4.5f, 0.5f), stone, grass, root);
            PrototypeRuntimeFactory.CreatePlatform("Upper Runway", new Vector2(15.6f, 1.025f), new Vector2(4.5f, 0.5f), brick, grass, root);
            PrototypeRuntimeFactory.CreatePlatform("Final Hop", new Vector2(21.4f, -0.625f + heightShift), new Vector2(4.5f, 0.5f), stone, grass, root);

            if (level >= 4)
            {
                PrototypeRuntimeFactory.CreatePlatform("Upper Bonus", new Vector2(12.8f, 2.175f), new Vector2(4.5f, 0.5f), brick, grass, root);
            }
        }
    }
}
