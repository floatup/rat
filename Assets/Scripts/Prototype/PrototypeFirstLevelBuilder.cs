using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeFirstLevelBuilder
    {
        public static readonly Vector2 SpawnPoint = new(-8f, -2.15f);
        public static readonly Vector2 DoorPosition = new(72f, -1.2f);

        private static readonly Color GroundColor = new(0.38f, 0.24f, 0.13f);
        private static readonly Color GrassColor = new(0.21f, 0.67f, 0.24f);

        public static void Build()
        {
            var root = new GameObject("Prototype Level");
            var gameState = root.AddComponent<PrototypeGameState>();
            gameState.SpawnPoint = SpawnPoint;
            gameState.CurrentLevel = 1;
            gameState.StartTimer(PrototypeLevelSettings.GetLevelTimeLimit(1));

            PrototypeCameraRig.SetupLevelCamera(SpawnPoint, new Vector2(-8.5f, -0.5f), new Vector2(72f, 3.2f));
            BuildTerrain(root.transform);
            BuildItems(root.transform);
            BuildHazards(root.transform);

            PrototypeDoorFactory.Create("Exit Door", DoorPosition, new Vector2(1.25f, 3.5f), new Color(0.48f, 0.24f, 0.10f), root.transform, 1);
            PrototypeSpawnTextBuilder.Build(root.transform, SpawnPoint, PrototypeSpawnTextBuilder.FirstLevelMessage, new Vector2(0.8f, 3.15f));
            PrototypeBackgroundBuilder.Build(root.transform, 1);
            PrototypePlayerFactory.Build(root.transform, gameState, SpawnPoint);
        }

        private static void BuildTerrain(Transform root)
        {
            CreateGround(root, "Start Ground", new Vector2(-3f, -3.2f), new Vector2(13.5f, 0.5f));
            CreateGround(root, "Middle Ground", new Vector2(9f, -3.2f), new Vector2(9f, 0.5f));
            CreateGround(root, "Long Ground 1", new Vector2(20.25f, -3.2f), new Vector2(13.5f, 0.5f));
            CreateGround(root, "Teaching Step", new Vector2(15.75f, -0.85f), new Vector2(4.5f, 0.5f));
            CreateGround(root, "High Route", new Vector2(24.75f, 0.45f), new Vector2(4.5f, 0.5f));
            CreateGround(root, "Middle Island", new Vector2(33.75f, -3.2f), new Vector2(9f, 0.5f));
            CreateGround(root, "Long Ground 2", new Vector2(45f, -3.2f), new Vector2(13.5f, 0.5f));
            CreateGround(root, "Key Ground", new Vector2(60.75f, -3.2f), new Vector2(13.5f, 0.5f));
            CreateGround(root, "Finish Ground", new Vector2(72f, -3.2f), new Vector2(9f, 0.5f));
            CreateGround(root, "Bonus Platform", new Vector2(40f, -0.65f), new Vector2(4.5f, 0.5f));
            CreateGround(root, "Key Platform", new Vector2(60f, -0.65f), new Vector2(4.5f, 0.5f));
        }

        private static void BuildItems(Transform root)
        {
            PrototypePickupBuilder.CreateKey("Key", new Vector2(60f, 0.35f), root, 1);
            PrototypeTimeBallFactory.Create("Time Plus 2", new Vector2(18f, -2.15f), 2f, root);
            PrototypeTimeBallFactory.Create("Time Plus 5", new Vector2(40f, 0.35f), 5f, root);
            PrototypeTimeBallFactory.Create("Time Minus 3", new Vector2(47f, -2.15f), -3f, root);
        }

        private static void BuildHazards(Transform root)
        {
            var positions = new[]
            {
                new Vector2(11f, -2.45f),
                new Vector2(34f, -2.45f),
                new Vector2(35f, -2.45f),
                new Vector2(55f, -2.45f),
                new Vector2(56f, -2.45f)
            };

            for (var i = 0; i < positions.Length; i++)
            {
                PrototypeTrapFactory.Create($"Trap {i + 1}", positions[i], PrototypeTrapFactory.DefaultSize, root);
            }
        }

        private static void CreateGround(Transform root, string name, Vector2 position, Vector2 size)
        {
            PrototypeRuntimeFactory.CreatePlatform(name, position, size, GroundColor, GrassColor, root);
        }
    }
}
