using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeThirdLevelBuilder
    {
        public const string LevelName = "时不我与";
        public const float TimeLimit = 12f;

        public static readonly Vector2 SpawnPoint = new(-8f, -2.15f);
        public static readonly Vector2 DoorPosition = new(142.5f, -1.2f);
        public static readonly Vector2 KeyPosition = new(130f, -2.15f);

        private static readonly Color GroundColor = new(0.38f, 0.24f, 0.13f);
        private static readonly Color GrassColor = new(0.21f, 0.67f, 0.24f);

        public static void Build()
        {
            var root = new GameObject("Prototype Level");
            var gameState = root.AddComponent<PrototypeGameState>();
            gameState.SpawnPoint = SpawnPoint;
            gameState.CurrentLevel = 3;
            gameState.StartTimer(TimeLimit);

            PrototypeCameraRig.SetupLevelCamera(SpawnPoint, new Vector2(-8.5f, -0.5f), new Vector2(142.5f, 4f));
            BuildTerrain(root.transform);
            BuildTimeBalls(root.transform);
            BuildHazards(root.transform);
            BuildPortal(root.transform);

            PrototypePickupBuilder.CreateKey("Key", KeyPosition, root.transform, 3);
            PrototypeDoorFactory.Create("Exit Door", DoorPosition, new Vector2(1.25f, 3.5f), new Color(0.48f, 0.24f, 0.10f), root.transform, 3);
            PrototypeSpawnTextBuilder.Build(root.transform, SpawnPoint, LevelName, new Vector2(0.8f, 3.15f));
            PrototypeBackgroundBuilder.Build(root.transform, 3);
            PrototypePlayerFactory.Build(root.transform, gameState, SpawnPoint);
        }

        private static void BuildTerrain(Transform root)
        {
            PrototypeRuntimeFactory.CreatePlatform("Start Road", new Vector2(2.25f, -3.2f), new Vector2(27f, 0.5f), GroundColor, GrassColor, root);
            PrototypeRuntimeFactory.CreatePlatform("Second Island", new Vector2(23.625f, -3.2f), new Vector2(13.5f, 0.5f), GroundColor, GrassColor, root);
            PrototypeRuntimeFactory.CreatePlatform("Portal Island", new Vector2(39.375f, -3.2f), new Vector2(13.5f, 0.5f), GroundColor, GrassColor, root);
            PrototypeRuntimeFactory.CreatePlatform("After Portal Road", new Vector2(66.375f, -3.2f), new Vector2(18f, 0.5f), GroundColor, GrassColor, root);
            PrototypeRuntimeFactory.CreatePlatform("Fourth Island", new Vector2(83.25f, -3.2f), new Vector2(13.5f, 0.5f), GroundColor, GrassColor, root);
            PrototypeRuntimeFactory.CreatePlatform("Fifth Island", new Vector2(99f, -3.2f), new Vector2(13.5f, 0.5f), GroundColor, GrassColor, root);
            PrototypeRuntimeFactory.CreatePlatform("Final Road", new Vector2(128.25f, -3.2f), new Vector2(40.5f, 0.5f), GroundColor, GrassColor, root);

            PrototypeRuntimeFactory.CreatePlatform("First Time Platform", new Vector2(8f, -0.65f), new Vector2(4.5f, 0.5f), GroundColor, GrassColor, root);
            PrototypeRuntimeFactory.CreatePlatform("Second Time Step", new Vector2(22f, -0.65f), new Vector2(4.5f, 0.5f), GroundColor, GrassColor, root);
            PrototypeRuntimeFactory.CreatePlatform("Second Time Platform", new Vector2(27f, 0.45f), new Vector2(4.5f, 0.5f), GroundColor, GrassColor, root);
            PrototypeRuntimeFactory.CreatePlatform("Portal Time Platform", new Vector2(42f, -0.65f), new Vector2(4.5f, 0.5f), GroundColor, GrassColor, root);
            PrototypeRuntimeFactory.CreatePlatform("Fourth Time Step", new Vector2(65f, -0.65f), new Vector2(4.5f, 0.5f), GroundColor, GrassColor, root);
            PrototypeRuntimeFactory.CreatePlatform("Fourth Time Platform", new Vector2(70f, 0.45f), new Vector2(4.5f, 0.5f), GroundColor, GrassColor, root);
            PrototypeRuntimeFactory.CreatePlatform("Fifth Time Platform", new Vector2(101f, -0.65f), new Vector2(4.5f, 0.5f), GroundColor, GrassColor, root);
        }

        private static void BuildTimeBalls(Transform root)
        {
            PrototypeTimeBallFactory.Create("Required Time Plus 1", new Vector2(8f, 0.35f), 2f, root);
            PrototypeTimeBallFactory.Create("Required Time Plus 2", new Vector2(27f, 1.45f), 2f, root);
            PrototypeTimeBallFactory.Create("Required Time Plus 3", new Vector2(41f, 0.35f), 2f, root);
            PrototypeTimeBallFactory.Create("Required Time Plus 4", new Vector2(70f, 1.45f), 2f, root);
            PrototypeTimeBallFactory.Create("Required Time Plus 5", new Vector2(101f, 0.35f), 2f, root);

            PrototypeTimeBallFactory.Create("Time Minus 1", new Vector2(18f, -2.15f), -3f, root);
            PrototypeTimeBallFactory.Create("Time Minus 2", new Vector2(61f, -2.15f), -3f, root);
            PrototypeTimeBallFactory.Create("Time Minus 3", new Vector2(95f, -2.15f), -3f, root);
            PrototypeTimeBallFactory.Create("Time Minus 4", new Vector2(122f, -2.15f), -3f, root);
        }

        private static void BuildHazards(Transform root)
        {
            CreateTrapRow(root, "Start Trap", 12f, 2);
            CreateTrapRow(root, "Portal Trap", 35f, 2);
            CreateTrapRow(root, "Fourth Island Trap", 82f, 2);
            CreateTrapRow(root, "Final Trap A", 115f, 3);
            CreateTrapRow(root, "Final Trap B", 134f, 2);
        }

        private static void BuildPortal(Transform root)
        {
            PrototypePortalBuilder.CreatePair(
                root,
                "Clockwork Passage",
                new Vector2(43f, 0.7f),
                new Vector2(57f, -1.85f),
                new Vector2(1.25f, 2.2f),
                new Vector2(1.25f, 2.2f));
        }

        private static void CreateTrapRow(Transform root, string name, float startX, int count)
        {
            for (var i = 0; i < count; i++)
            {
                PrototypeTrapFactory.Create($"{name} {i + 1}", new Vector2(startX + i, -2.45f), PrototypeTrapFactory.DefaultSize, root);
            }
        }
    }
}
