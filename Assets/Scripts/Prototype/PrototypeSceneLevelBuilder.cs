using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeSceneLevelBuilder
    {
        public static void Build(PrototypeLevelAuthoring authoring, int level)
        {
            var root = new GameObject("Prototype Level");
            var gameState = root.AddComponent<PrototypeGameState>();
            var spawn = authoring.SpawnPoint;

            gameState.SpawnPoint = spawn;
            gameState.CurrentLevel = level;
            gameState.FallDeathY = authoring.FallDeathY;
            gameState.RequiredTimeBallCount = level == 8 ? CountPositiveTimeBalls(authoring) : 0;
            gameState.StartTimer(authoring.TimeLimit);

            PrototypeCameraRig.SetupLevelCamera(spawn, authoring.CameraMin, authoring.CameraMax);
            BuildGround(root.transform, authoring);
            PrototypePortalBuilder.Build(root.transform, authoring, level);
            BuildKeys(root.transform, authoring, level);
            BuildTimeBlocks(root.transform, authoring);
            BuildHazards(root.transform, authoring);
            BuildDoors(root.transform, authoring, level);
            PrototypeSpawnTextBuilder.Build(
                root.transform,
                spawn,
                authoring.SpawnMessage,
                authoring.SpawnMessageOffset);
            if (authoring.BuildBackground)
            {
                PrototypeBackgroundBuilder.Build(root.transform, level);
            }

            PrototypePlayerFactory.Build(root.transform, gameState, spawn);

            if (Application.isPlaying)
            {
                authoring.gameObject.SetActive(false);
            }
        }

        private static void BuildGround(Transform root, PrototypeLevelAuthoring authoring)
        {
            var items = authoring.GetComponentsInChildren<PrototypeGroundAuthoring>(true);
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                if (!item.ShowGrassTop)
                {
                    continue;
                }

                var size = (Vector2)item.transform.lossyScale;
                if (item.UseUnitWidth)
                {
                    PrototypeRuntimeFactory.CreatePlatform(item.name, item.transform.position, size, item.BodyColor, item.TopColor, root);
                }
                else
                {
                    PrototypeRuntimeFactory.CreateCompactPlatform(item.name, item.transform.position, size, item.BodyColor, item.TopColor, root);
                }
            }
        }

        private static void BuildKeys(Transform root, PrototypeLevelAuthoring authoring, int level)
        {
            var items = authoring.GetComponentsInChildren<PrototypeKeyAuthoring>(true);
            if (items.Length == 0)
            {
                PrototypePickupBuilder.BuildKey(root, level);
                return;
            }

            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var key = PrototypePickupBuilder.CreateKey(item.name, item.transform.position, root, level);
                var bob = key.GetComponent<PrototypeBobAnimation>();
                bob.Amplitude = item.BobAmplitude;
                bob.Frequency = item.BobFrequency;
                bob.Phase = item.BobPhase;
            }
        }

        private static void BuildTimeBlocks(Transform root, PrototypeLevelAuthoring authoring)
        {
            var items = authoring.GetComponentsInChildren<PrototypeTimeBlockAuthoring>(true);
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                PrototypeTimeBallFactory.Create(item.name, item.transform.position, item.Seconds, root);
            }
        }

        private static int CountPositiveTimeBalls(PrototypeLevelAuthoring authoring)
        {
            var items = authoring.GetComponentsInChildren<PrototypeTimeBlockAuthoring>(true);
            var count = 0;
            for (var i = 0; i < items.Length; i++)
            {
                if (items[i].Seconds > 0f)
                {
                    count++;
                }
            }

            return count;
        }

        private static void BuildHazards(Transform root, PrototypeLevelAuthoring authoring)
        {
            var items = authoring.GetComponentsInChildren<PrototypeHazardAuthoring>(true);
            for (var i = 0; i < items.Length; i++)
            {
                var position = PrototypeTrapFactory.SnapToGround(items[i].transform.position, PrototypeTrapFactory.DefaultSize, authoring);
                PrototypeTrapFactory.Create(items[i].name, position, PrototypeTrapFactory.DefaultSize, root);
            }
        }

        private static void BuildDoors(Transform root, PrototypeLevelAuthoring authoring, int level)
        {
            var items = authoring.GetComponentsInChildren<PrototypeGoalAuthoring>(true);
            if (items.Length == 0)
            {
                BuildDefaultDoor(root, level);
                return;
            }

            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var position = (Vector2)item.transform.position;
                PrototypeDoorFactory.Create(item.name, position, item.transform.lossyScale, item.DoorColor, root, level);
            }
        }

        private static void BuildDefaultDoor(Transform root, int level)
        {
            PrototypeDoorFactory.Create("Exit Door", new Vector2(31.2f, -1.35f), new Vector2(1.25f, 3.5f), new Color(0.48f, 0.24f, 0.10f), root, level);
        }

    }
}
