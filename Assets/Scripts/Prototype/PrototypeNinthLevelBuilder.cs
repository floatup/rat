using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeNinthLevelBuilder
    {
        public const string LevelName = "柳暗花明";
        public const float TimeLimit = 60f;

        public static readonly Vector2 SpawnPoint = new(-8f, -2.15f);
        public static readonly Vector2 DoorPosition = new(315f, -1.2f);
        public static readonly Vector2 KeyPosition = new(264.5f, 1.65f);

        private static readonly Color GroundColor = new(0.38f, 0.24f, 0.13f);
        private static readonly Color GrassColor = new(0.21f, 0.67f, 0.24f);

        public static void Build()
        {
            var root = new GameObject("Prototype Level");
            var gameState = root.AddComponent<PrototypeGameState>();
            gameState.SpawnPoint = SpawnPoint;
            gameState.CurrentLevel = 9;
            gameState.FallDeathY = -14f;
            gameState.StartTimer(TimeLimit);

            PrototypeCameraRig.SetupLevelCamera(SpawnPoint, new Vector2(-8.5f, -12.5f), new Vector2(544.5f, 5f));
            BuildCorrectRoute(root.transform);
            BuildMandatoryTimeSequence(root.transform);
            BuildTemptationPortals(root.transform);
            BuildHazards(root.transform);

            PrototypePickupBuilder.CreateKey("Key", KeyPosition, root.transform, 9);
            PrototypeDoorFactory.Create("Exit Door", DoorPosition, new Vector2(1.25f, 3.5f), new Color(0.48f, 0.24f, 0.10f), root.transform, 9);
            PrototypeSpawnTextBuilder.Build(root.transform, SpawnPoint, LevelName, new Vector2(0.8f, 3.15f));
            PrototypeBackgroundBuilder.Build(root.transform, 9);
            PrototypePlayerFactory.Build(root.transform, gameState, SpawnPoint);
        }

        private static void BuildCorrectRoute(Transform root)
        {
            CreateGround(root, "Dawn Road", new Vector2(22.5f, -3.2f), new Vector2(67.5f, 0.5f));
            CreateGround(root, "First Crossing", new Vector2(63f, -3.2f), new Vector2(9f, 0.5f));
            CreateGround(root, "Twisting Road 1", new Vector2(99f, -3.2f), new Vector2(58.5f, 0.5f));
            CreateGround(root, "Second Crossing", new Vector2(135f, -3.2f), new Vector2(9f, 0.5f));
            CreateGround(root, "Twisting Road 2", new Vector2(171f, -3.2f), new Vector2(58.5f, 0.5f));
            CreateGround(root, "Third Crossing", new Vector2(207f, -3.2f), new Vector2(9f, 0.5f));
            CreateGround(root, "Twisting Road 3", new Vector2(243f, -3.2f), new Vector2(58.5f, 0.5f));
            CreateGround(root, "Gem Crossing", new Vector2(279f, -3.2f), new Vector2(9f, 0.5f));
            CreateGround(root, "Final Light", new Vector2(306f, -3.2f), new Vector2(40.5f, 0.5f));

            CreateFalseBypass(root, "Second False Hope", 174f, 179f);
            CreateFalseBypass(root, "Third False Hope", 233f, 238f);
            CreateMountainDrain(root);
            CreateMountainRelief(root);
            CreateHighTimeRoute(root, "Early Time Route", 85f, 90f);
            CreateHighTimeRoute(root, "Middle Time Route", 150f, 155f);
            CreateHighTimeRoute(root, "Late Time Route", 203f, 208f);
        }

        private static void BuildMandatoryTimeSequence(Transform root)
        {
            CreateLowCeiling(root, "Fourth Time Lock", 247f, 13.5f);

            PrototypeTimeBallFactory.Create("Mountain Time Drain 1", new Vector2(39.75f, 0.35f), -2f, root);
            PrototypeTimeBallFactory.Create("Mountain Time Drain 2", new Vector2(42f, 1.1f), -2f, root);
            PrototypeTimeBallFactory.Create("Mountain Time Drain 3", new Vector2(44.25f, 1.65f), -2f, root);
            PrototypeTimeBallFactory.Create("Mountain Time Drain 4", new Vector2(46.5f, 1.1f), -2f, root);
            PrototypeTimeBallFactory.Create("Mountain Time Drain 5", new Vector2(48.75f, 0.35f), -2f, root);
            CreateVerticalDrainWall(root, 118f);
            PrototypeTimeBallFactory.Create("Mandatory Time Drain 4", new Vector2(247f, -2.15f), -10f, root);

            PrototypeTimeBallFactory.Create("Early Time Plus", new Vector2(90f, 1.45f), 10f, root);
            PrototypeTimeBallFactory.Create("Middle Time Plus", new Vector2(155f, 1.45f), 10f, root);
            PrototypeTimeBallFactory.Create("Late Time Plus", new Vector2(208f, 1.45f), 10f, root);

            PrototypeTimeBallFactory.Create("Gem Mountain Time Drain 1", new Vector2(260f, 0.35f), -10f, root);
            PrototypeTimeBallFactory.Create("Gem Mountain Time Drain 2", new Vector2(262.25f, 1.1f), -10f, root);
            PrototypeTimeBallFactory.Create("Gem Mountain Time Drain 3", new Vector2(266.75f, 1.1f), -10f, root);
            PrototypeTimeBallFactory.Create("Gem Mountain Time Drain 4", new Vector2(269f, 0.35f), -10f, root);
        }

        private static void BuildTemptationPortals(Transform root)
        {
            PrototypeRuntimeFactory.CreatePlatform("Sealed Shortcut", new Vector2(375f, -11.45f), new Vector2(54f, 0.5f), GroundColor, GrassColor, root);
            PrototypePortalBuilder.CreatePair(root, "Mountain Dead End Portal", new Vector2(48.75f, -1.85f), new Vector2(348f, -10.1f), new Vector2(1.25f, 2.2f), new Vector2(1.25f, 2.2f));

            PrototypeRuntimeFactory.CreatePlatform("Fading Shortcut", new Vector2(456f, -11.45f), new Vector2(49.5f, 0.5f), GroundColor, GrassColor, root);
            PrototypePortalBuilder.CreatePair(root, "Fading Shortcut Portal", new Vector2(179f, 1.8f), new Vector2(431.25f, -10.1f), new Vector2(1.25f, 2.2f), new Vector2(1.25f, 2.2f));

            PrototypeRuntimeFactory.CreatePlatform("Abyss Shortcut", new Vector2(526.5f, -11.45f), new Vector2(36f, 0.5f), GroundColor, GrassColor, root);
            PrototypePortalBuilder.CreatePair(root, "Abyss Shortcut Portal", new Vector2(238f, 1.8f), new Vector2(508.5f, -10.1f), new Vector2(1.25f, 2.2f), new Vector2(1.25f, 2.2f));
        }

        private static void BuildHazards(Transform root)
        {
            CreateTrapRow(root, "Main Trap A", 73f, 2, -2.45f);
            CreateTrapRow(root, "Main Trap B", 145f, 1, -2.45f);
            CreateTrapRow(root, "Main Trap C", 216f, 3, -2.45f);
            CreateTrapRow(root, "Final Trap", 287f, 3, -2.45f);
            CreateTrapRow(root, "Mountain Ceiling Roof", 38f, 13, 3.15f);

            CreateTrapRow(root, "Fourth Lock Roof", 241f, 13, -0.45f);

            CreateTrapRow(root, "Sealed Branch Wall", 394f, 8, -10.7f);
            CreateTrapRow(root, "Fading Branch Trap A", 450f, 2, -10.7f);
            CreateTrapRow(root, "Fading Branch Trap B", 462f, 3, -10.7f);
            CreateTrapRow(root, "Fading Branch Trap C", 474f, 4, -10.7f);
        }

        private static void CreateGround(Transform root, string name, Vector2 position, Vector2 size)
        {
            PrototypeRuntimeFactory.CreatePlatform(name, position, size, GroundColor, GrassColor, root);
        }

        private static void CreateFalseBypass(Transform root, string name, float stepX, float gateX)
        {
            CreateGround(root, name + " Step", new Vector2(stepX, -0.65f), new Vector2(4.5f, 0.5f));
            CreateGround(root, name + " Gate", new Vector2(gateX, 0.45f), new Vector2(4.5f, 0.5f));
        }

        private static void CreateMountainDrain(Transform root)
        {
            CreateCompactGround(root, "Mountain Ascent 1", new Vector2(39.75f, -0.65f));
            CreateCompactGround(root, "Mountain Ascent 2", new Vector2(42f, 0.1f));
            CreateCompactGround(root, "Mountain Peak", new Vector2(44.25f, 0.65f));
            CreateCompactGround(root, "Mountain Descent 1", new Vector2(46.5f, 0.1f));
            CreateCompactGround(root, "Mountain Descent 2", new Vector2(48.75f, -0.65f));
            CreateGround(root, "Mountain Descent Ceiling", new Vector2(44.25f, 2.4f), new Vector2(13.5f, 0.5f));
        }

        private static void CreateMountainRelief(Transform root)
        {
            CreateCompactGround(root, "Relief Mountain Ascent 1", new Vector2(260f, -0.65f));
            CreateCompactGround(root, "Relief Mountain Ascent 2", new Vector2(262.25f, 0.1f));
            CreateCompactGround(root, "Relief Mountain Peak", new Vector2(264.5f, 0.65f));
            CreateCompactGround(root, "Relief Mountain Descent 1", new Vector2(266.75f, 0.1f));
            CreateCompactGround(root, "Relief Mountain Descent 2", new Vector2(269f, -0.65f));
        }

        private static void CreateHighTimeRoute(Transform root, string name, float stepX, float rewardX)
        {
            CreateGround(root, name + " Step", new Vector2(stepX, -0.65f), new Vector2(4.5f, 0.5f));
            CreateGround(root, name + " Reward", new Vector2(rewardX, 0.45f), new Vector2(4.5f, 0.5f));
        }

        private static void CreateCompactGround(Transform root, string name, Vector2 position)
        {
            PrototypeRuntimeFactory.CreateCompactPlatform(name, position, new Vector2(2.25f, 0.5f), GroundColor, GrassColor, root);
        }

        private static void CreateLowCeiling(Transform root, string name, float x, float width)
        {
            CreateGround(root, name, new Vector2(x, -1.2f), new Vector2(width, 0.5f));
        }

        private static void CreateVerticalDrainWall(Transform root, float x)
        {
            var heights = new[] { -2.25f, -1.6f, -0.95f, -0.3f, 0.35f, 1f };
            for (var i = 0; i < heights.Length; i++)
            {
                PrototypeTimeBallFactory.Create($"Mandatory Vertical Drain {i + 1}", new Vector2(x, heights[i]), -5f, root);
            }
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
