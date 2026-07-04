using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeFourthLevelBuilder
    {
        public const string LevelName = "勇者不惧";
        public const float TimeLimit = 20f;

        public static readonly Vector2 SpawnPoint = new(-8f, -2.15f);
        public static readonly Vector2 DoorPosition = new(225f, -1.2f);
        public static readonly Vector2 KeyPosition = new(138f, -2.15f);

        private static readonly Color GroundColor = new(0.38f, 0.24f, 0.13f);
        private static readonly Color GrassColor = new(0.21f, 0.67f, 0.24f);

        public static void Build()
        {
            var root = new GameObject("Prototype Level");
            var gameState = root.AddComponent<PrototypeGameState>();
            gameState.SpawnPoint = SpawnPoint;
            gameState.CurrentLevel = 4;
            gameState.FallDeathY = -14f;
            gameState.StartTimer(TimeLimit);

            PrototypeCameraRig.SetupLevelCamera(SpawnPoint, new Vector2(-24f, -12.5f), new Vector2(225f, 4f));
            BuildTerrain(root.transform);
            BuildTimeBalls(root.transform);
            BuildHazards(root.transform);
            BuildPortal(root.transform);

            PrototypePickupBuilder.CreateKey("Key", KeyPosition, root.transform, 4);
            PrototypeDoorFactory.Create("Exit Door", DoorPosition, new Vector2(1.25f, 3.5f), new Color(0.48f, 0.24f, 0.10f), root.transform, 4);
            PrototypeSpawnTextBuilder.Build(root.transform, SpawnPoint, LevelName, new Vector2(0.8f, 3.15f));
            PrototypeBackgroundBuilder.Build(root.transform, 4);
            PrototypePlayerFactory.Build(root.transform, gameState, SpawnPoint);
        }

        private static void BuildTerrain(Transform root)
        {
            PrototypeRuntimeFactory.CreatePlatform("Upper Courage Road", new Vector2(21f, -3.2f), new Vector2(63f, 0.5f), GroundColor, GrassColor, root);
            PrototypeRuntimeFactory.CreatePlatform("False Brave Shore", new Vector2(72f, -3.2f), new Vector2(31.5f, 0.5f), GroundColor, GrassColor, root);
            PrototypeRuntimeFactory.CreatePlatform("Hidden Abyss Floor", new Vector2(18.75f, -12.45f), new Vector2(85.5f, 0.5f), GroundColor, GrassColor, root);
            PrototypeRuntimeFactory.CreatePlatform("Final Courage Road", new Vector2(180f, -3.2f), new Vector2(103.5f, 0.5f), GroundColor, GrassColor, root);

            PrototypeRuntimeFactory.CreatePlatform("Lower Time Platform", new Vector2(30f, -9.9f), new Vector2(4.5f, 0.5f), GroundColor, GrassColor, root);
            PrototypeRuntimeFactory.CreatePlatform("Portal Choice Platform", new Vector2(0f, -9.9f), new Vector2(4.5f, 0.5f), GroundColor, GrassColor, root);
            PrototypeRuntimeFactory.CreatePlatform("Final Time Platform", new Vector2(185f, -0.65f), new Vector2(4.5f, 0.5f), GroundColor, GrassColor, root);
        }

        private static void BuildTimeBalls(Transform root)
        {
            PrototypeTimeBallFactory.Create("Required Time Plus 5", new Vector2(28f, -2.15f), 5f, root);
            PrototypeTimeBallFactory.Create("Lower Time Plus 4", new Vector2(30f, -8.9f), 4f, root);
            PrototypeTimeBallFactory.Create("Final Time Plus 6", new Vector2(185f, 0.35f), 6f, root);

            PrototypeTimeBallFactory.Create("Upper Time Minus", new Vector2(36f, -2.15f), -8f, root);
            PrototypeTimeBallFactory.Create("Lower Time Minus", new Vector2(40f, -11.4f), -8f, root);
            PrototypeTimeBallFactory.Create("Final Time Minus 1", new Vector2(158f, -2.15f), -8f, root);
            PrototypeTimeBallFactory.Create("Final Time Minus 2", new Vector2(205f, -2.15f), -8f, root);
        }

        private static void BuildHazards(Transform root)
        {
            CreateTrapRow(root, "Upper Trap", 44f, 2, -2.45f);
            CreateTrapRow(root, "Lower Trap", 18f, 2, -11.7f);
            CreateTrapRow(root, "Final Trap A", 145f, 2, -2.45f);
            CreateTrapRow(root, "Final Trap B", 195f, 3, -2.45f);
        }

        private static void BuildPortal(Transform root)
        {
            PrototypePortalBuilder.CreatePair(
                root,
                "Abyss Return Portal",
                new Vector2(0f, -8.55f),
                new Vector2(130f, -1.85f),
                new Vector2(1.25f, 2.2f),
                new Vector2(1.25f, 2.2f));
        }

        private static void CreateTrapRow(Transform root, string name, float startX, int count, float y)
        {
            for (var i = 0; i < count; i++)
            {
                PrototypeTrapFactory.Create($"{name} {i + 1}", new Vector2(startX + i, y), PrototypeTrapFactory.DefaultSize, root);
            }
        }
    }
}
