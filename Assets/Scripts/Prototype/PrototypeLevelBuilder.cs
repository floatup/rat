using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeLevelBuilder
    {
        public static void Build(int level)
        {
            var authoring = PrototypeLevelAuthoring.FindForLevel(level);
            if (authoring != null)
            {
                PrototypeSceneLevelBuilder.Build(authoring, level);
                return;
            }

            if (level == 1)
            {
                PrototypeFirstLevelBuilder.Build();
                return;
            }

            if (level == 2)
            {
                PrototypeSecondLevelBuilder.Build();
                return;
            }

            if (level == 3)
            {
                PrototypeThirdLevelBuilder.Build();
                return;
            }

            if (level == 4)
            {
                PrototypeFourthLevelBuilder.Build();
                return;
            }

            if (level == 5)
            {
                PrototypeFifthLevelBuilder.Build();
                return;
            }

            if (level == 6)
            {
                PrototypeSixthLevelBuilder.Build();
                return;
            }

            if (level == 7)
            {
                PrototypeSeventhLevelBuilder.Build();
                return;
            }

            if (level == 8)
            {
                PrototypeEighthLevelBuilder.Build();
                return;
            }

            if (level == 9)
            {
                PrototypeNinthLevelBuilder.Build();
                return;
            }

            var root = new GameObject("Prototype Level");
            var gameState = root.AddComponent<PrototypeGameState>();
            gameState.SpawnPoint = PrototypeLevelSettings.PlayerSpawn;
            gameState.CurrentLevel = level;
            gameState.StartTimer(PrototypeLevelSettings.GetLevelTimeLimit(level));

            PrototypeCameraRig.SetupLevelCamera();
            PrototypeTerrainBuilder.Build(root.transform, level);
            PrototypePortalBuilder.Build(root.transform, level);
            PrototypeObstacleBuilder.Build(root.transform, level);
            PrototypePickupBuilder.BuildKey(root.transform, level);
            PrototypeTimeBlockBuilder.Build(root.transform, level);
            BuildDoor(root.transform, level);
            PrototypeSpawnTextBuilder.Build(
                root.transform,
                PrototypeLevelSettings.PlayerSpawn,
                PrototypeSpawnTextBuilder.GetMessageForLevel(level),
                new Vector2(0.8f, 3.15f));
            PrototypeBackgroundBuilder.Build(root.transform, level);
            PrototypePlayerFactory.Build(root.transform, gameState);
        }

        public static void ClearLevel()
        {
            var existingRoot = GameObject.Find("Prototype Level");
            if (existingRoot != null)
            {
                Object.Destroy(existingRoot);
            }

            PrototypeLevelAuthoring.HideAllRuntimeAuthoringRoots();
        }

        private static void BuildDoor(Transform root, int level)
        {
            PrototypeDoorFactory.Create("Exit Door", new Vector2(31.2f, -1.35f), new Vector2(1.25f, 3.5f), new Color(0.48f, 0.24f, 0.10f), root, level);
        }
    }
}
