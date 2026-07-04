using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeSeventhLevelBuilder
    {
        public const string LevelName = "当机立断";
        public const float TimeLimit = 20f;

        public static readonly Vector2 SpawnPoint = new(-8f, -2.15f);
        public static readonly Vector2 DoorPosition = new(421.5f, -1.2f);
        public static readonly Vector2 KeyPosition = new(414f, -2.15f);

        private static readonly Color GroundColor = new(0.38f, 0.24f, 0.13f);
        private static readonly Color GrassColor = new(0.21f, 0.67f, 0.24f);
        private static readonly Vector2 PortalSize = new(1.25f, 2.2f);

        public static void Build()
        {
            var root = new GameObject("Prototype Level");
            var gameState = root.AddComponent<PrototypeGameState>();
            gameState.SpawnPoint = SpawnPoint;
            gameState.CurrentLevel = 7;
            gameState.FallDeathY = -14f;
            gameState.StartTimer(TimeLimit);

            PrototypeCameraRig.SetupLevelCamera(SpawnPoint, new Vector2(-8.5f, -12.5f), new Vector2(421.5f, 5f));
            BuildTerrain(root.transform);
            BuildPortals(root.transform);
            BuildRouteItems(root.transform);
            BuildHazards(root.transform);

            PrototypePickupBuilder.CreateKey("Key", KeyPosition, root.transform, 7);
            PrototypeDoorFactory.Create("Exit Door", DoorPosition, new Vector2(1.25f, 3.5f), new Color(0.48f, 0.24f, 0.10f), root.transform, 7);
            PrototypeSpawnTextBuilder.Build(root.transform, SpawnPoint, LevelName, new Vector2(0.8f, 3.15f));
            PrototypeBackgroundBuilder.Build(root.transform, 7);
            PrototypePlayerFactory.Build(root.transform, gameState, SpawnPoint);
        }

        private static void BuildTerrain(Transform root)
        {
            CreateGround(root, "Starting Runway", new Vector2(-4.5f, -3.2f), new Vector2(13.5f, 0.5f));
            CreateGround(root, "Choice Room 1", new Vector2(106f, -3.2f), new Vector2(27f, 0.5f));
            CreateGround(root, "Choice Room 1 Upper Platform", new Vector2(114f, -0.65f), new Vector2(4.5f, 0.5f));
            CreateGround(root, "Choice Room 2", new Vector2(206f, -3.2f), new Vector2(27f, 0.5f));
            CreateGround(root, "Choice Room 2 Upper Platform", new Vector2(214f, -0.65f), new Vector2(4.5f, 0.5f));
            CreateGround(root, "Choice Room 3", new Vector2(320f, -3.2f), new Vector2(27f, 0.5f));
            CreateGround(root, "Finish Runway", new Vector2(410f, -3.2f), new Vector2(31.5f, 0.5f));

            CreateGround(root, "Stage 1 Short Route", new Vector2(133.5f, -6.95f), new Vector2(27f, 0.5f));
            CreateGround(root, "Stage 1 Timed Route", new Vector2(140.25f, -11.45f), new Vector2(40.5f, 0.5f));
            CreateGround(root, "Stage 2 Short Route", new Vector2(233.5f, -6.95f), new Vector2(27f, 0.5f));
            CreateGround(root, "Stage 2 Timed Route", new Vector2(240.25f, -11.45f), new Vector2(40.5f, 0.5f));
            CreateGround(root, "Stage 3 Short Route", new Vector2(333.5f, -6.95f), new Vector2(27f, 0.5f));
            CreateGround(root, "Stage 3 Timed Route", new Vector2(340.25f, -11.45f), new Vector2(40.5f, 0.5f));
        }

        private static void BuildPortals(Transform root)
        {
            CreatePortal(root, "Opening Gate", new Vector2(0f, -1.85f), new Vector2(98.75f, -1.85f));

            CreatePortal(root, "Choice 1 Upper", new Vector2(114f, 0.7f), new Vector2(120f, -5.6f));
            CreatePortal(root, "Choice 1 Upper Return", new Vector2(142.25f, -5.6f), new Vector2(198.75f, -1.85f));
            CreatePortal(root, "Choice 1 Lower", new Vector2(114f, -1.85f), new Vector2(120f, -10.1f));
            CreatePortal(root, "Choice 1 Lower Return", new Vector2(156.25f, -10.1f), new Vector2(198.75f, -1.85f));

            CreatePortal(root, "Choice 2 Upper", new Vector2(214f, 0.7f), new Vector2(220f, -5.6f));
            CreatePortal(root, "Choice 2 Upper Return", new Vector2(242.25f, -5.6f), new Vector2(318.75f, -1.85f));
            CreatePortal(root, "Choice 2 Lower", new Vector2(214f, -1.85f), new Vector2(220f, -10.1f));
            CreatePortal(root, "Choice 2 Lower Return", new Vector2(256.25f, -10.1f), new Vector2(318.75f, -1.85f));

            CreatePortal(root, "Choice 3 Left", new Vector2(310f, -1.85f), new Vector2(320f, -5.6f));
            CreatePortal(root, "Choice 3 Left Return", new Vector2(342.25f, -5.6f), new Vector2(398.75f, -1.85f));
            CreatePortal(root, "Choice 3 Right", new Vector2(330f, -1.85f), new Vector2(320f, -10.1f));
            CreatePortal(root, "Choice 3 Right Return", new Vector2(356.25f, -10.1f), new Vector2(398.75f, -1.85f));
        }

        private static void BuildRouteItems(Transform root)
        {
            PrototypeTimeBallFactory.Create("Stage 1 Time Compensation", new Vector2(143f, -10.4f), 2f, root);
            PrototypeTimeBallFactory.Create("Stage 2 Time Compensation", new Vector2(243f, -10.4f), 2f, root);
            PrototypeTimeBallFactory.Create("Stage 3 Time Compensation", new Vector2(343f, -10.4f), 2f, root);
        }

        private static void BuildHazards(Transform root)
        {
            CreateTrapRow(root, "Stage 1 Short Trap", 132f, 2, -6.2f);
            CreateTrapRow(root, "Stage 1 Timed Trap", 148f, 1, -10.7f);
            CreateTrapRow(root, "Stage 2 Short Trap", 232f, 2, -6.2f);
            CreateTrapRow(root, "Stage 2 Timed Trap", 248f, 3, -10.7f);
            CreateTrapRow(root, "Stage 3 Short Trap", 332f, 3, -6.2f);
            CreateTrapRow(root, "Stage 3 Timed Trap A", 347f, 1, -10.7f);
            CreateTrapRow(root, "Stage 3 Timed Trap B", 352f, 2, -10.7f);
        }

        private static void CreateGround(Transform root, string name, Vector2 position, Vector2 size)
        {
            PrototypeRuntimeFactory.CreatePlatform(name, position, size, GroundColor, GrassColor, root);
        }

        private static void CreatePortal(Transform root, string name, Vector2 entrance, Vector2 exit)
        {
            PrototypePortalBuilder.CreatePair(root, name, entrance, exit, PortalSize, PortalSize);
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
