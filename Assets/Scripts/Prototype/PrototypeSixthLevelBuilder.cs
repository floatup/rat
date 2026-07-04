using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeSixthLevelBuilder
    {
        public const string LevelName = "故步自封";
        public const float TimeLimit = 60f;

        public static readonly Vector2 SpawnPoint = new(-8f, -2.15f);
        public static readonly Vector2 DoorPosition = new(541.5f, -1.2f);
        public static readonly Vector2 KeyPosition = new(534f, -2.15f);

        private static readonly Color GroundColor = new(0.38f, 0.24f, 0.13f);
        private static readonly Color GrassColor = new(0.21f, 0.67f, 0.24f);

        public static void Build()
        {
            var root = new GameObject("Prototype Level");
            var gameState = root.AddComponent<PrototypeGameState>();
            gameState.SpawnPoint = SpawnPoint;
            gameState.CurrentLevel = 6;
            gameState.FallDeathY = -14f;
            gameState.StartTimer(TimeLimit);

            PrototypeCameraRig.SetupLevelCamera(SpawnPoint, new Vector2(-8.5f, -12.5f), new Vector2(541.5f, 5f));
            BuildMainPath(root.transform);
            BuildSpikeBranch(root.transform);
            BuildTimeDrainBranch(root.transform);
            BuildAbyssBranch(root.transform);
            BuildEscapeBranch(root.transform);

            PrototypePickupBuilder.CreateKey("Key", KeyPosition, root.transform, 6);
            PrototypeDoorFactory.Create("Exit Door", DoorPosition, new Vector2(1.25f, 3.5f), new Color(0.48f, 0.24f, 0.10f), root.transform, 6);
            PrototypeSpawnTextBuilder.Build(root.transform, SpawnPoint, LevelName, new Vector2(0.8f, 3.15f));
            PrototypeBackgroundBuilder.Build(root.transform, 6);
            PrototypePlayerFactory.Build(root.transform, gameState, SpawnPoint);
        }

        private static void BuildMainPath(Transform root)
        {
            PrototypeRuntimeFactory.CreatePlatform(
                "The Sealed Road",
                new Vector2(270f, -3.2f),
                new Vector2(562.5f, 0.5f),
                GroundColor,
                GrassColor,
                root);

            CreateTemptationPlatform(root, "Spike Temptation", 75f);
            CreateTemptationPlatform(root, "Time Temptation", 190f);
            CreateTemptationPlatform(root, "Unknown Temptation", 245f);
            CreateTemptationPlatform(root, "Abyss Temptation", 302f);
        }

        private static void BuildSpikeBranch(Transform root)
        {
            PrototypeRuntimeFactory.CreatePlatform("False Wisdom Platform", new Vector2(155.25f, -6.95f), new Vector2(72f, 0.5f), GroundColor, GrassColor, root);
            PrototypePortalBuilder.CreatePair(root, "Spike Temptation Portal", new Vector2(75f, 0.7f), new Vector2(130f, -5.6f), new Vector2(1.25f, 2.2f), new Vector2(1.25f, 2.2f));
            PrototypeTimeBallFactory.Create("Obvious Time Reward", new Vector2(138f, -5.9f), 10f, root);

            for (var x = 170f; x <= 189f; x += 1f)
            {
                PrototypeTrapFactory.Create($"Hidden Trap {x:0}", new Vector2(x, -6.2f), PrototypeTrapFactory.DefaultSize, root);
            }
        }

        private static void BuildTimeDrainBranch(Transform root)
        {
            PrototypeRuntimeFactory.CreatePlatform("Empty Cleverness Platform", new Vector2(274.5f, -6.95f), new Vector2(58.5f, 0.5f), GroundColor, GrassColor, root);
            PrototypePortalBuilder.CreatePair(root, "Time Temptation Portal", new Vector2(190f, 0.7f), new Vector2(250f, -5.6f), new Vector2(1.25f, 2.2f), new Vector2(1.25f, 2.2f));
            PrototypeTimeBallFactory.Create("Obvious Greater Reward", new Vector2(258f, -5.9f), 20f, root);

            for (var i = 0; i < 11; i++)
            {
                PrototypeTimeBallFactory.Create($"Hidden Time Drain {i + 1}", new Vector2(290f + i * 1.05f, -5.9f), -60f, root);
            }
        }

        private static void BuildAbyssBranch(Transform root)
        {
            PrototypeRuntimeFactory.CreatePlatform("Road Beneath the Road", new Vector2(397.5f, -6.95f), new Vector2(54f, 0.5f), GroundColor, GrassColor, root);
            PrototypePortalBuilder.CreatePair(root, "Abyss Temptation Portal", new Vector2(302f, 0.7f), new Vector2(370f, -5.6f), new Vector2(1.25f, 2.2f), new Vector2(1.25f, 2.2f));
            PrototypeTimeBallFactory.Create("Obvious Final Reward", new Vector2(380f, -5.9f), 30f, root);
        }

        private static void BuildEscapeBranch(Transform root)
        {
            PrototypeRuntimeFactory.CreatePlatform("Hidden Escape Road", new Vector2(480f, -11.45f), new Vector2(63f, 0.5f), GroundColor, GrassColor, root);
            PrototypePortalBuilder.CreatePair(root, "Unknown Temptation Portal", new Vector2(245f, 0.7f), new Vector2(450f, -10.1f), new Vector2(1.25f, 2.2f), new Vector2(1.25f, 2.2f));

            CreateTrapRow(root, "Escape Trap A", 465f, 2);
            CreateTrapRow(root, "Escape Trap B", 480f, 3);
            CreateTrapRow(root, "Escape Trap C", 496f, 2);
            PrototypeTimeBallFactory.Create("Escape Time Drain 1", new Vector2(488f, -10.4f), -10f, root);
            PrototypeTimeBallFactory.Create("Escape Time Drain 2", new Vector2(504f, -10.4f), -10f, root);

            PrototypePortalBuilder.CreatePair(root, "Escape Portal", new Vector2(508f, -10.1f), new Vector2(529f, -1.85f), new Vector2(1.25f, 2.2f), new Vector2(1.25f, 2.2f));
        }

        private static void CreateTemptationPlatform(Transform root, string name, float x)
        {
            PrototypeRuntimeFactory.CreatePlatform(name, new Vector2(x, -0.65f), new Vector2(4.5f, 0.5f), GroundColor, GrassColor, root);
        }

        private static void CreateTrapRow(Transform root, string name, float startX, int count)
        {
            for (var i = 0; i < count; i++)
            {
                PrototypeTrapFactory.Create($"{name} {i + 1}", new Vector2(startX + i, -10.7f), PrototypeTrapFactory.DefaultSize, root);
            }
        }
    }
}
