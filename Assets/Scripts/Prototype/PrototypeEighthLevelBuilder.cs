using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeEighthLevelBuilder
    {
        public const string LevelName = "机不可失";
        public const float TimeLimit = 8f;

        public static readonly Vector2 SpawnPoint = new(-8f, -2.15f);
        public static readonly Vector2 DoorPosition = new(430.5f, -1.2f);
        public static readonly Vector2 KeyPosition = new(229f, 1.45f);

        private static readonly Color GroundColor = new(0.38f, 0.24f, 0.13f);
        private static readonly Color GrassColor = new(0.21f, 0.67f, 0.24f);
        private static readonly Vector2 PortalSize = new(1.25f, 2.2f);

        public static void Build()
        {
            var root = new GameObject("Prototype Level");
            var gameState = root.AddComponent<PrototypeGameState>();
            gameState.SpawnPoint = SpawnPoint;
            gameState.CurrentLevel = 8;
            gameState.RequiredTimeBallCount = 3;
            gameState.StartTimer(TimeLimit);

            PrototypeCameraRig.SetupLevelCamera(SpawnPoint, new Vector2(-8.5f, -0.5f), new Vector2(430.5f, 4f));
            BuildTerrain(root.transform);
            BuildPortals(root.transform);
            BuildTimeBalls(root.transform);
            BuildHazards(root.transform);

            PrototypePickupBuilder.CreateKey("Key", KeyPosition, root.transform, 8);
            PrototypeDoorFactory.Create("Exit Door", DoorPosition, new Vector2(1.25f, 3.5f), new Color(0.48f, 0.24f, 0.10f), root.transform, 8);
            PrototypeSpawnTextBuilder.Build(root.transform, SpawnPoint, LevelName, new Vector2(0.8f, 3.15f));
            PrototypeBackgroundBuilder.Build(root.transform, 8);
            PrototypePlayerFactory.Build(root.transform, gameState, SpawnPoint);
        }

        private static void BuildTerrain(Transform root)
        {
            CreateGround(root, "Opportunity Stage 1", new Vector2(6.75f, -3.2f), new Vector2(36f, 0.5f));
            CreateGround(root, "Opportunity Stage 2", new Vector2(114.75f, -3.2f), new Vector2(36f, 0.5f));
            CreateGround(root, "Opportunity Stage 3", new Vector2(214.75f, -3.2f), new Vector2(36f, 0.5f));
            CreateGround(root, "Opportunity Stage 4 Approach", new Vector2(303.75f, -3.2f), new Vector2(22.5f, 0.5f));
            CreateGround(root, "Opportunity Stage 4 Island", new Vector2(325.125f, -3.2f), new Vector2(18f, 0.5f));
            CreateGround(root, "Finish Runway", new Vector2(414f, -3.2f), new Vector2(40.5f, 0.5f));

            CreateGround(root, "Time Platform 1", new Vector2(17f, -0.65f), new Vector2(4.5f, 0.5f));
            CreateGround(root, "Portal Platform 2", new Vector2(118f, -0.65f), new Vector2(4.5f, 0.5f));
            CreateGround(root, "Time Step 3", new Vector2(224f, -0.65f), new Vector2(4.5f, 0.5f));
            CreateGround(root, "High Time Platform 3", new Vector2(229f, 0.45f), new Vector2(4.5f, 0.5f));
        }

        private static void BuildPortals(Transform root)
        {
            CreatePortal(root, "Opportunity Portal 1", new Vector2(10f, -1.85f), new Vector2(98.75f, -1.85f));
            CreatePortal(root, "Opportunity Portal 2", new Vector2(118f, 0.7f), new Vector2(198.75f, -1.85f));
            CreatePortal(root, "Opportunity Portal 3", new Vector2(218f, -1.85f), new Vector2(298.75f, -1.85f));
            CreatePortal(root, "Opportunity Portal 4", new Vector2(313f, -1.85f), new Vector2(398.75f, -1.85f));
        }

        private static void BuildTimeBalls(Transform root)
        {
            PrototypeTimeBallFactory.Create("Required Time Plus 1", new Vector2(17f, 0.35f), 5f, root);
            PrototypeTimeBallFactory.Create("Required Time Plus 2", new Vector2(129f, -2.15f), 8f, root);
            PrototypeTimeBallFactory.Create("Required Time Plus 3", new Vector2(326f, -2.15f), 7f, root);
        }

        private static void BuildHazards(Transform root)
        {
            CreateTrapRow(root, "Stage 2 Trap", 106f, 1);
            CreateTrapRow(root, "Stage 3 Trap", 206f, 2);
            CreateTrapRow(root, "Stage 4 Trap A", 306f, 1);
            CreateTrapRow(root, "Stage 4 Trap B", 309f, 1);
        }

        private static void CreateGround(Transform root, string name, Vector2 position, Vector2 size)
        {
            PrototypeRuntimeFactory.CreatePlatform(name, position, size, GroundColor, GrassColor, root);
        }

        private static void CreatePortal(Transform root, string name, Vector2 entrance, Vector2 exit)
        {
            PrototypePortalBuilder.CreatePair(root, name, entrance, exit, PortalSize, PortalSize);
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
