using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeSecondLevelBuilder
    {
        public const string LevelName = "人心叵测";
        public const float TimeLimit = 20f;

        public static readonly Vector2 SpawnPoint = new(-8f, -2.15f);
        public static readonly Vector2 DoorPosition = new(108f, -1.2f);
        public static readonly Vector2 KeyPosition = new(70.5f, 0.35f);

        private static readonly Color GroundColor = new(0.38f, 0.24f, 0.13f);
        private static readonly Color GrassColor = new(0.21f, 0.67f, 0.24f);

        public static void Build()
        {
            var root = new GameObject("Prototype Level");
            var gameState = root.AddComponent<PrototypeGameState>();
            gameState.SpawnPoint = SpawnPoint;
            gameState.CurrentLevel = 2;
            gameState.FallDeathY = -10f;
            gameState.StartTimer(TimeLimit);

            PrototypeCameraRig.SetupLevelCamera(SpawnPoint, new Vector2(-8.5f, -8f), new Vector2(292.5f, 5f));
            BuildMainPath(root.transform);
            BuildSpikeTemptation(root.transform);
            BuildTimeTemptation(root.transform);
            BuildAbyssTemptation(root.transform);

            PrototypePickupBuilder.CreateKey("Key", KeyPosition, root.transform, 2);
            PrototypeDoorFactory.Create("Exit Door", DoorPosition, new Vector2(1.25f, 3.5f), new Color(0.48f, 0.24f, 0.10f), root.transform, 2);
            PrototypeSpawnTextBuilder.Build(root.transform, SpawnPoint, LevelName, new Vector2(0.8f, 3.15f));
            PrototypeBackgroundBuilder.Build(root.transform, 2);
            PrototypePlayerFactory.Build(root.transform, gameState, SpawnPoint);
        }

        private static void BuildMainPath(Transform root)
        {
            PrototypeRuntimeFactory.CreatePlatform("Guarded Main Road", new Vector2(52.5f, -3.2f), new Vector2(126f, 0.5f), GroundColor, GrassColor, root);
            CreateTemptationPlatform(root, "First Temptation", 18f);
            CreateTemptationPlatform(root, "Second Temptation", 45f);
            CreateTemptationPlatform(root, "Third Temptation", 72f);
            CreateTemptationPlatform(root, "Raised Time Decoy A", 25f);
            CreateTemptationPlatform(root, "Raised Time Decoy B", 87f);

            CreateTrapRow(root, "Opening Needle", 8f, 1, -2.45f);
            CreateTrapRow(root, "Broken Pair", 31f, 2, -2.45f);
            CreateTrapRow(root, "Middle Needle", 54f, 1, -2.45f);
            CreateTrapRow(root, "Middle Wall", 63f, 3, -2.45f);
            CreateTrapRow(root, "Gem Approach", 80f, 2, -2.45f);
            CreateTrapRow(root, "Final Long Jump", 94f, 4, -2.45f);

            PrototypeTimeBallFactory.Create("Main Time Drain 1", new Vector2(15f, -2.15f), -8f, root);
            PrototypeTimeBallFactory.Create("Raised Time Drain 1", new Vector2(25f, 0.35f), -8f, root);
            PrototypeTimeBallFactory.Create("Main Time Drain 2", new Vector2(39f, -2.15f), -8f, root);
            PrototypeTimeBallFactory.Create("Main Time Drain 3", new Vector2(58f, -2.15f), -8f, root);
            PrototypeTimeBallFactory.Create("Raised Time Drain 2", new Vector2(87f, 0.35f), -8f, root);
        }

        private static void BuildSpikeTemptation(Transform root)
        {
            PrototypeRuntimeFactory.CreatePlatform("Hidden Spike Road", new Vector2(153f, -6.95f), new Vector2(36f, 0.5f), GroundColor, GrassColor, root);
            PrototypePortalBuilder.CreatePair(root, "First Temptation Portal", new Vector2(18f, 0.7f), new Vector2(135f, -5.6f), new Vector2(1.25f, 2.2f), new Vector2(1.25f, 2.2f));
            PrototypeTimeBallFactory.Create("Tempting Time Plus 10", new Vector2(143f, -5.9f), 10f, root);
            CreateTrapRow(root, "Hidden Blocking Trap", 166f, 5, -6.2f);
        }

        private static void BuildTimeTemptation(Transform root)
        {
            PrototypeRuntimeFactory.CreatePlatform("Hidden Time Road", new Vector2(218.25f, -6.95f), new Vector2(36f, 0.5f), GroundColor, GrassColor, root);
            PrototypePortalBuilder.CreatePair(root, "Second Temptation Portal", new Vector2(45f, 0.7f), new Vector2(200.25f, -5.6f), new Vector2(1.25f, 2.2f), new Vector2(1.25f, 2.2f));
            PrototypeTimeBallFactory.Create("Tempting Time Plus 20", new Vector2(208f, -5.9f), 20f, root);

            for (var i = 0; i < 10; i++)
            {
                PrototypeTimeBallFactory.Create($"Hidden Fatal Time Drain {i + 1}", new Vector2(225f + i * 1.05f, -5.9f), -60f, root);
            }
        }

        private static void BuildAbyssTemptation(Transform root)
        {
            PrototypeRuntimeFactory.CreatePlatform("Hidden Abyss Road", new Vector2(279f, -6.95f), new Vector2(27f, 0.5f), GroundColor, GrassColor, root);
            PrototypePortalBuilder.CreatePair(root, "Third Temptation Portal", new Vector2(72f, 0.7f), new Vector2(265.5f, -5.6f), new Vector2(1.25f, 2.2f), new Vector2(1.25f, 2.2f));
            PrototypeTimeBallFactory.Create("Tempting Time Plus 30", new Vector2(273f, -5.9f), 30f, root);
        }

        private static void CreateTemptationPlatform(Transform root, string name, float x)
        {
            PrototypeRuntimeFactory.CreatePlatform(name, new Vector2(x, -0.65f), new Vector2(4.5f, 0.5f), GroundColor, GrassColor, root);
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
