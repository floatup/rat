#if UNITY_EDITOR
using RatGame.Prototype;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace RatGame.Editor
{
    public static class PrototypeAuthoringMenu
    {
        private const string PrefabFolder = "Assets/Prefabs";
        private const string PrototypePrefabFolder = "Assets/Prefabs/Prototype";

        [MenuItem("Race Against Time/打开九关设计器", false, 0)]
        public static void OpenLevelDesigner()
        {
            PrototypeLevelDesignerWindow.Open();
        }

        [MenuItem("Race Against Time/创建或补齐全部九关", false, 1)]
        public static void CreateAllEditableLevels()
        {
            var activeLevel = FindActiveEditableLevel();
            for (var level = 1; level <= PrototypeLevelSettings.LevelCount; level++)
            {
                CreateEditableLevel(level);
            }

            ActivateLevelForEditing(activeLevel != null ? activeLevel.LevelNumber : 1);
            EditorUtility.DisplayDialog("九关已准备完成", "场景中已经包含第 1 至第 9 关。请通过关卡设计器切换当前编辑关卡。", "确定");
        }

        [MenuItem("Race Against Time/Create Editable Level 1", false, 20)]
        public static void CreateEditableLevelOne()
        {
            CreateEditableLevel(1);
            ActivateLevelForEditing(1);
        }

        public static PrototypeLevelAuthoring CreateEditableLevel(int level)
        {
            level = Mathf.Clamp(level, 1, PrototypeLevelSettings.LevelCount);
            var existing = PrototypeLevelAuthoring.FindForLevel(level);
            if (existing != null)
            {
                existing.gameObject.tag = "EditorOnly";
                return existing;
            }

            var root = new GameObject($"Editable Level {level}");
            root.tag = "EditorOnly";
            Undo.RegisterCreatedObjectUndo(root, $"Create Editable Level {level}");

            var authoring = root.AddComponent<PrototypeLevelAuthoring>();
            authoring.LevelNumber = level;
            authoring.TimeLimit = PrototypeLevelSettings.GetLevelTimeLimit(level);

            if (level == 2)
            {
                authoring.CameraMin = new Vector2(-8.5f, -8f);
                authoring.CameraMax = new Vector2(292.5f, 5f);
                authoring.FallDeathY = -10f;
                authoring.SpawnMessage = PrototypeSecondLevelBuilder.LevelName;
                BuildSecondLevelTerrain(root.transform);
                BuildSecondLevelItems(root.transform);
                BuildSecondLevelPortals(root.transform);
                BuildSecondLevelHazards(root.transform);
                CreateAuthoring<PrototypePlayerStart>("Player Start", PrototypeSecondLevelBuilder.SpawnPoint, new Vector2(0.8f, 1.2f), root.transform);
                CreateAuthoring<PrototypeGoalAuthoring>("Exit Door", PrototypeSecondLevelBuilder.DoorPosition, new Vector2(1.25f, 3.5f), root.transform);
                EditorSceneManager.MarkSceneDirty(root.scene);
                return authoring;
            }

            if (level == 3)
            {
                authoring.CameraMin = new Vector2(-8.5f, -0.5f);
                authoring.CameraMax = new Vector2(142.5f, 4f);
                authoring.SpawnMessage = PrototypeThirdLevelBuilder.LevelName;
                BuildThirdLevelTerrain(root.transform);
                BuildThirdLevelItems(root.transform);
                BuildThirdLevelPortal(root.transform);
                BuildThirdLevelHazards(root.transform);
                CreateAuthoring<PrototypePlayerStart>("Player Start", PrototypeThirdLevelBuilder.SpawnPoint, new Vector2(0.8f, 1.2f), root.transform);
                CreateAuthoring<PrototypeGoalAuthoring>("Exit Door", PrototypeThirdLevelBuilder.DoorPosition, new Vector2(1.25f, 3.5f), root.transform);
                EditorSceneManager.MarkSceneDirty(root.scene);
                return authoring;
            }

            if (level == 4)
            {
                authoring.CameraMin = new Vector2(-24f, -12.5f);
                authoring.CameraMax = new Vector2(225f, 4f);
                authoring.FallDeathY = -14f;
                authoring.SpawnMessage = PrototypeFourthLevelBuilder.LevelName;
                BuildFourthLevelTerrain(root.transform);
                BuildFourthLevelItems(root.transform);
                BuildFourthLevelPortal(root.transform);
                BuildFourthLevelHazards(root.transform);
                CreateAuthoring<PrototypePlayerStart>("Player Start", PrototypeFourthLevelBuilder.SpawnPoint, new Vector2(0.8f, 1.2f), root.transform);
                CreateAuthoring<PrototypeGoalAuthoring>("Exit Door", PrototypeFourthLevelBuilder.DoorPosition, new Vector2(1.25f, 3.5f), root.transform);
                EditorSceneManager.MarkSceneDirty(root.scene);
                return authoring;
            }

            if (level == 5)
            {
                authoring.CameraMin = new Vector2(-8.5f, -6.5f);
                authoring.CameraMax = new Vector2(421.5f, 5f);
                authoring.SpawnMessage = PrototypeFifthLevelBuilder.LevelName;
                BuildFifthLevelTerrain(root.transform);
                BuildFifthLevelItems(root.transform);
                BuildFifthLevelPortals(root.transform);
                BuildFifthLevelHazards(root.transform);
                CreateAuthoring<PrototypePlayerStart>("Player Start", PrototypeFifthLevelBuilder.SpawnPoint, new Vector2(0.8f, 1.2f), root.transform);
                CreateAuthoring<PrototypeGoalAuthoring>("Exit Door", PrototypeFifthLevelBuilder.DoorPosition, new Vector2(1.25f, 3.5f), root.transform);
                EditorSceneManager.MarkSceneDirty(root.scene);
                return authoring;
            }

            if (level == 6)
            {
                authoring.CameraMin = new Vector2(-8.5f, -12.5f);
                authoring.CameraMax = new Vector2(541.5f, 5f);
                authoring.FallDeathY = -14f;
                authoring.SpawnMessage = PrototypeSixthLevelBuilder.LevelName;
                BuildSixthLevelTerrain(root.transform);
                BuildSixthLevelItems(root.transform);
                BuildSixthLevelPortals(root.transform);
                BuildSixthLevelHazards(root.transform);
                CreateAuthoring<PrototypePlayerStart>("Player Start", PrototypeSixthLevelBuilder.SpawnPoint, new Vector2(0.8f, 1.2f), root.transform);
                CreateAuthoring<PrototypeGoalAuthoring>("Exit Door", PrototypeSixthLevelBuilder.DoorPosition, new Vector2(1.25f, 3.5f), root.transform);
                EditorSceneManager.MarkSceneDirty(root.scene);
                return authoring;
            }

            if (level == 7)
            {
                authoring.CameraMin = new Vector2(-8.5f, -12.5f);
                authoring.CameraMax = new Vector2(421.5f, 5f);
                authoring.FallDeathY = -14f;
                authoring.SpawnMessage = PrototypeSeventhLevelBuilder.LevelName;
                BuildSeventhLevelTerrain(root.transform);
                BuildSeventhLevelItems(root.transform);
                BuildSeventhLevelPortals(root.transform);
                BuildSeventhLevelHazards(root.transform);
                CreateAuthoring<PrototypePlayerStart>("Player Start", PrototypeSeventhLevelBuilder.SpawnPoint, new Vector2(0.8f, 1.2f), root.transform);
                CreateAuthoring<PrototypeGoalAuthoring>("Exit Door", PrototypeSeventhLevelBuilder.DoorPosition, new Vector2(1.25f, 3.5f), root.transform);
                EditorSceneManager.MarkSceneDirty(root.scene);
                return authoring;
            }

            if (level == 8)
            {
                authoring.CameraMin = new Vector2(-8.5f, -0.5f);
                authoring.CameraMax = new Vector2(430.5f, 4f);
                authoring.SpawnMessage = PrototypeEighthLevelBuilder.LevelName;
                BuildEighthLevelTerrain(root.transform);
                BuildEighthLevelItems(root.transform);
                BuildEighthLevelPortals(root.transform);
                BuildEighthLevelHazards(root.transform);
                CreateAuthoring<PrototypePlayerStart>("Player Start", PrototypeEighthLevelBuilder.SpawnPoint, new Vector2(0.8f, 1.2f), root.transform);
                CreateAuthoring<PrototypeGoalAuthoring>("Exit Door", PrototypeEighthLevelBuilder.DoorPosition, new Vector2(1.25f, 3.5f), root.transform);
                EditorSceneManager.MarkSceneDirty(root.scene);
                return authoring;
            }

            if (level == 9)
            {
                authoring.CameraMin = new Vector2(-8.5f, -12.5f);
                authoring.CameraMax = new Vector2(544.5f, 5f);
                authoring.FallDeathY = -14f;
                authoring.SpawnMessage = PrototypeNinthLevelBuilder.LevelName;
                BuildNinthLevelTerrain(root.transform);
                BuildNinthLevelItems(root.transform);
                BuildNinthLevelPortals(root.transform);
                BuildNinthLevelHazards(root.transform);
                CreateAuthoring<PrototypePlayerStart>("Player Start", PrototypeNinthLevelBuilder.SpawnPoint, new Vector2(0.8f, 1.2f), root.transform);
                CreateAuthoring<PrototypeGoalAuthoring>("Exit Door", PrototypeNinthLevelBuilder.DoorPosition, new Vector2(1.25f, 3.5f), root.transform);
                EditorSceneManager.MarkSceneDirty(root.scene);
                return authoring;
            }

            if (level == 1)
            {
                authoring.CameraMax = new Vector2(72f, 3.2f);
                authoring.SpawnMessage = PrototypeSpawnTextBuilder.FirstLevelMessage;
                BuildFirstLevelTerrain(root.transform);
                BuildFirstLevelItems(root.transform);
                BuildFirstLevelHazards(root.transform);
                CreateAuthoring<PrototypePlayerStart>("Player Start", new Vector2(-8f, -2.15f), new Vector2(0.8f, 1.2f), root.transform);
                CreateAuthoring<PrototypeGoalAuthoring>("Exit Door", new Vector2(72f, -1.2f), new Vector2(1.25f, 3.5f), root.transform);
                EditorSceneManager.MarkSceneDirty(root.scene);
                return authoring;
            }

            BuildLevelOneTerrain(root.transform);
            BuildLevelOneItems(root.transform);
            BuildLevelOnePortals(root.transform);
            BuildLevelOneHazards(root.transform);
            CreateAuthoring<PrototypePlayerStart>("Player Start", new Vector2(-8f, -2.15f), new Vector2(0.8f, 1.2f), root.transform);
            CreateAuthoring<PrototypeGoalAuthoring>("Exit Door", new Vector2(31.2f, -1.35f), new Vector2(1.25f, 3.5f), root.transform);

            EditorSceneManager.MarkSceneDirty(root.scene);
            return authoring;
        }

        private static void BuildSecondLevelTerrain(Transform root)
        {
            CreateGround("Guarded Main Road", new Vector2(52.5f, -3.2f), new Vector2(126f, 0.5f), root);
            CreateGround("First Temptation", new Vector2(18f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Second Temptation", new Vector2(45f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Third Temptation", new Vector2(72f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Raised Time Decoy A", new Vector2(25f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Raised Time Decoy B", new Vector2(87f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Hidden Spike Road", new Vector2(153f, -6.95f), new Vector2(36f, 0.5f), root);
            CreateGround("Hidden Time Road", new Vector2(218.25f, -6.95f), new Vector2(36f, 0.5f), root);
            CreateGround("Hidden Abyss Road", new Vector2(279f, -6.95f), new Vector2(27f, 0.5f), root);
        }

        private static void BuildSecondLevelItems(Transform root)
        {
            CreateKey("Key", PrototypeSecondLevelBuilder.KeyPosition, root);
            CreateTimeBlock("Main Time Drain 1", new Vector2(15f, -2.15f), -8f, root);
            CreateTimeBlock("Raised Time Drain 1", new Vector2(25f, 0.35f), -8f, root);
            CreateTimeBlock("Main Time Drain 2", new Vector2(39f, -2.15f), -8f, root);
            CreateTimeBlock("Main Time Drain 3", new Vector2(58f, -2.15f), -8f, root);
            CreateTimeBlock("Raised Time Drain 2", new Vector2(87f, 0.35f), -8f, root);
            CreateTimeBlock("Tempting Time Plus 10", new Vector2(143f, -5.9f), 10f, root);
            CreateTimeBlock("Tempting Time Plus 20", new Vector2(208f, -5.9f), 20f, root);
            CreateTimeBlock("Tempting Time Plus 30", new Vector2(273f, -5.9f), 30f, root);

            for (var i = 0; i < 10; i++)
            {
                CreateTimeBlock($"Hidden Fatal Time Drain {i + 1}", new Vector2(225f + i * 1.05f, -5.9f), -60f, root);
            }
        }

        private static void BuildSecondLevelPortals(Transform root)
        {
            CreatePortalEntrance("First Temptation Entrance", new Vector2(18f, 0.7f), root, 1);
            CreatePortalExit("First Temptation Exit", new Vector2(135f, -5.6f), root, 1);
            CreatePortalEntrance("Second Temptation Entrance", new Vector2(45f, 0.7f), root, 2);
            CreatePortalExit("Second Temptation Exit", new Vector2(200.25f, -5.6f), root, 2);
            CreatePortalEntrance("Third Temptation Entrance", new Vector2(72f, 0.7f), root, 3);
            CreatePortalExit("Third Temptation Exit", new Vector2(265.5f, -5.6f), root, 3);
        }

        private static void BuildSecondLevelHazards(Transform root)
        {
            var trapIndex = 1;
            CreateAuthoringTrapRow(root, "Opening Needle", 8f, 1, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Broken Pair", 31f, 2, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Middle Needle", 54f, 1, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Middle Wall", 63f, 3, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Gem Approach", 80f, 2, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Final Long Jump", 94f, 4, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Hidden Blocking Trap", 166f, 5, -6.2f, ref trapIndex);
        }

        private static void BuildThirdLevelTerrain(Transform root)
        {
            CreateGround("Start Road", new Vector2(2.25f, -3.2f), new Vector2(27f, 0.5f), root);
            CreateGround("Second Island", new Vector2(23.625f, -3.2f), new Vector2(13.5f, 0.5f), root);
            CreateGround("Portal Island", new Vector2(39.375f, -3.2f), new Vector2(13.5f, 0.5f), root);
            CreateGround("After Portal Road", new Vector2(66.375f, -3.2f), new Vector2(18f, 0.5f), root);
            CreateGround("Fourth Island", new Vector2(83.25f, -3.2f), new Vector2(13.5f, 0.5f), root);
            CreateGround("Fifth Island", new Vector2(99f, -3.2f), new Vector2(13.5f, 0.5f), root);
            CreateGround("Final Road", new Vector2(128.25f, -3.2f), new Vector2(40.5f, 0.5f), root);

            CreateGround("First Time Platform", new Vector2(8f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Second Time Step", new Vector2(22f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Second Time Platform", new Vector2(27f, 0.45f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Portal Time Platform", new Vector2(42f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Fourth Time Step", new Vector2(65f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Fourth Time Platform", new Vector2(70f, 0.45f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Fifth Time Platform", new Vector2(101f, -0.65f), new Vector2(4.5f, 0.5f), root);
        }

        private static void BuildThirdLevelItems(Transform root)
        {
            CreateKey("Key", PrototypeThirdLevelBuilder.KeyPosition, root);
            CreateTimeBlock("Required Time Plus 1", new Vector2(8f, 0.35f), 2f, root);
            CreateTimeBlock("Required Time Plus 2", new Vector2(27f, 1.45f), 2f, root);
            CreateTimeBlock("Required Time Plus 3", new Vector2(41f, 0.35f), 2f, root);
            CreateTimeBlock("Required Time Plus 4", new Vector2(70f, 1.45f), 2f, root);
            CreateTimeBlock("Required Time Plus 5", new Vector2(101f, 0.35f), 2f, root);

            CreateTimeBlock("Time Minus 1", new Vector2(18f, -2.15f), -3f, root);
            CreateTimeBlock("Time Minus 2", new Vector2(61f, -2.15f), -3f, root);
            CreateTimeBlock("Time Minus 3", new Vector2(95f, -2.15f), -3f, root);
            CreateTimeBlock("Time Minus 4", new Vector2(122f, -2.15f), -3f, root);
        }

        private static void BuildThirdLevelPortal(Transform root)
        {
            CreatePortalEntrance("Clockwork Passage Entrance", new Vector2(43f, 0.7f), root, 1);
            CreatePortalExit("Clockwork Passage Exit", new Vector2(57f, -1.85f), root, 1);
        }

        private static void BuildThirdLevelHazards(Transform root)
        {
            var trapIndex = 1;
            CreateAuthoringTrapRow(root, "Start Trap", 12f, 2, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Portal Trap", 35f, 2, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Fourth Island Trap", 82f, 2, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Final Trap A", 115f, 3, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Final Trap B", 134f, 2, -2.45f, ref trapIndex);
        }

        private static void BuildFourthLevelTerrain(Transform root)
        {
            CreateGround("Upper Courage Road", new Vector2(21f, -3.2f), new Vector2(63f, 0.5f), root);
            CreateGround("False Brave Shore", new Vector2(72f, -3.2f), new Vector2(31.5f, 0.5f), root);
            CreateGround("Hidden Abyss Floor", new Vector2(18.75f, -12.45f), new Vector2(85.5f, 0.5f), root);
            CreateGround("Final Courage Road", new Vector2(180f, -3.2f), new Vector2(103.5f, 0.5f), root);
            CreateGround("Lower Time Platform", new Vector2(30f, -9.9f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Portal Choice Platform", new Vector2(0f, -9.9f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Final Time Platform", new Vector2(185f, -0.65f), new Vector2(4.5f, 0.5f), root);
        }

        private static void BuildFourthLevelItems(Transform root)
        {
            CreateKey("Key", PrototypeFourthLevelBuilder.KeyPosition, root);
            CreateTimeBlock("Required Time Plus 5", new Vector2(28f, -2.15f), 5f, root);
            CreateTimeBlock("Lower Time Plus 4", new Vector2(30f, -8.9f), 4f, root);
            CreateTimeBlock("Final Time Plus 6", new Vector2(185f, 0.35f), 6f, root);
            CreateTimeBlock("Upper Time Minus", new Vector2(36f, -2.15f), -8f, root);
            CreateTimeBlock("Lower Time Minus", new Vector2(40f, -11.4f), -8f, root);
            CreateTimeBlock("Final Time Minus 1", new Vector2(158f, -2.15f), -8f, root);
            CreateTimeBlock("Final Time Minus 2", new Vector2(205f, -2.15f), -8f, root);
        }

        private static void BuildFourthLevelPortal(Transform root)
        {
            CreatePortalEntrance("Abyss Return Entrance", new Vector2(0f, -8.55f), root, 1);
            CreatePortalExit("Abyss Return Exit", new Vector2(130f, -1.85f), root, 1);
        }

        private static void BuildFourthLevelHazards(Transform root)
        {
            var trapIndex = 1;
            CreateAuthoringTrapRow(root, "Upper Trap", 44f, 2, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Lower Trap", 18f, 2, -11.7f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Final Trap A", 145f, 2, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Final Trap B", 195f, 3, -2.45f, ref trapIndex);
        }

        private static void CreateAuthoringTrapRow(Transform root, string name, float startX, int count, float y, ref int trapIndex)
        {
            for (var i = 0; i < count; i++)
            {
                CreateAuthoring<PrototypeHazardAuthoring>($"{name} {trapIndex++}", new Vector2(startX + i, y), Vector2.one, root);
            }
        }

        private static void BuildFifthLevelTerrain(Transform root)
        {
            CreateGround("The Only Road", new Vector2(207.75f, -3.2f), new Vector2(436.5f, 0.5f), root);
            CreateGround("Spike Temptation", new Vector2(75f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Time Temptation", new Vector2(190f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Abyss Temptation", new Vector2(302f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("False Wisdom Platform", new Vector2(155.25f, -6.95f), new Vector2(72f, 0.5f), root);
            CreateGround("Empty Cleverness Platform", new Vector2(274.5f, -6.95f), new Vector2(58.5f, 0.5f), root);
            CreateGround("Road Beneath the Road", new Vector2(397.5f, -6.95f), new Vector2(54f, 0.5f), root);
        }

        private static void BuildFifthLevelItems(Transform root)
        {
            CreateKey("Key", PrototypeFifthLevelBuilder.KeyPosition, root);
            CreateTimeBlock("Obvious Time Reward", new Vector2(138f, -5.9f), 10f, root);
            CreateTimeBlock("Obvious Greater Reward", new Vector2(258f, -5.9f), 20f, root);
            CreateTimeBlock("Obvious Final Reward", new Vector2(380f, -5.9f), 30f, root);

            for (var i = 0; i < 11; i++)
            {
                CreateTimeBlock($"Hidden Time Drain {i + 1}", new Vector2(290f + i * 1.05f, -5.9f), -60f, root);
            }
        }

        private static void BuildFifthLevelPortals(Transform root)
        {
            CreatePortalEntrance("Spike Temptation Entrance", new Vector2(75f, 0.7f), root, 1);
            CreatePortalExit("Spike Temptation Exit", new Vector2(130f, -5.6f), root, 1);
            CreatePortalEntrance("Time Temptation Entrance", new Vector2(190f, 0.7f), root, 2);
            CreatePortalExit("Time Temptation Exit", new Vector2(250f, -5.6f), root, 2);
            CreatePortalEntrance("Abyss Temptation Entrance", new Vector2(302f, 0.7f), root, 3);
            CreatePortalExit("Abyss Temptation Exit", new Vector2(370f, -5.6f), root, 3);
        }

        private static void BuildFifthLevelHazards(Transform root)
        {
            var trapIndex = 1;
            for (var x = 170f; x <= 189f; x += 1f)
            {
                CreateAuthoring<PrototypeHazardAuthoring>($"Hidden Trap {trapIndex++}", new Vector2(x, -6.2f), Vector2.one, root);
            }
        }

        private static void BuildSixthLevelTerrain(Transform root)
        {
            CreateGround("The Sealed Road", new Vector2(270f, -3.2f), new Vector2(562.5f, 0.5f), root);
            CreateGround("Spike Temptation", new Vector2(75f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Time Temptation", new Vector2(190f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Unknown Temptation", new Vector2(245f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Abyss Temptation", new Vector2(302f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("False Wisdom Platform", new Vector2(155.25f, -6.95f), new Vector2(72f, 0.5f), root);
            CreateGround("Empty Cleverness Platform", new Vector2(274.5f, -6.95f), new Vector2(58.5f, 0.5f), root);
            CreateGround("Road Beneath the Road", new Vector2(397.5f, -6.95f), new Vector2(54f, 0.5f), root);
            CreateGround("Hidden Escape Road", new Vector2(480f, -11.45f), new Vector2(63f, 0.5f), root);
        }

        private static void BuildSixthLevelItems(Transform root)
        {
            CreateKey("Key", PrototypeSixthLevelBuilder.KeyPosition, root);
            CreateTimeBlock("Obvious Time Reward", new Vector2(138f, -5.9f), 10f, root);
            CreateTimeBlock("Obvious Greater Reward", new Vector2(258f, -5.9f), 20f, root);
            CreateTimeBlock("Obvious Final Reward", new Vector2(380f, -5.9f), 30f, root);

            for (var i = 0; i < 11; i++)
            {
                CreateTimeBlock($"Hidden Time Drain {i + 1}", new Vector2(290f + i * 1.05f, -5.9f), -60f, root);
            }

            CreateTimeBlock("Escape Time Drain 1", new Vector2(488f, -10.4f), -10f, root);
            CreateTimeBlock("Escape Time Drain 2", new Vector2(504f, -10.4f), -10f, root);
        }

        private static void BuildSixthLevelPortals(Transform root)
        {
            CreatePortalEntrance("Spike Temptation Entrance", new Vector2(75f, 0.7f), root, 1);
            CreatePortalExit("Spike Temptation Exit", new Vector2(130f, -5.6f), root, 1);
            CreatePortalEntrance("Time Temptation Entrance", new Vector2(190f, 0.7f), root, 2);
            CreatePortalExit("Time Temptation Exit", new Vector2(250f, -5.6f), root, 2);
            CreatePortalEntrance("Abyss Temptation Entrance", new Vector2(302f, 0.7f), root, 3);
            CreatePortalExit("Abyss Temptation Exit", new Vector2(370f, -5.6f), root, 3);
            CreatePortalEntrance("Unknown Temptation Entrance", new Vector2(245f, 0.7f), root, 4);
            CreatePortalExit("Unknown Temptation Exit", new Vector2(450f, -10.1f), root, 4);
            CreatePortalEntrance("Escape Entrance", new Vector2(508f, -10.1f), root, 5);
            CreatePortalExit("Escape Exit", new Vector2(529f, -1.85f), root, 5);
        }

        private static void BuildSixthLevelHazards(Transform root)
        {
            var trapIndex = 1;
            CreateAuthoringTrapRow(root, "Escape Trap A", 465f, 2, -10.7f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Escape Trap B", 480f, 3, -10.7f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Escape Trap C", 496f, 2, -10.7f, ref trapIndex);

            for (var x = 170f; x <= 189f; x += 1f)
            {
                CreateAuthoring<PrototypeHazardAuthoring>($"Hidden Trap {trapIndex++}", new Vector2(x, -6.2f), Vector2.one, root);
            }
        }

        private static void BuildSeventhLevelTerrain(Transform root)
        {
            CreateGround("Starting Runway", new Vector2(-4.5f, -3.2f), new Vector2(13.5f, 0.5f), root);
            CreateGround("Choice Room 1", new Vector2(106f, -3.2f), new Vector2(27f, 0.5f), root);
            CreateGround("Choice Room 1 Upper Platform", new Vector2(114f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Choice Room 2", new Vector2(206f, -3.2f), new Vector2(27f, 0.5f), root);
            CreateGround("Choice Room 2 Upper Platform", new Vector2(214f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Choice Room 3", new Vector2(320f, -3.2f), new Vector2(27f, 0.5f), root);
            CreateGround("Finish Runway", new Vector2(410f, -3.2f), new Vector2(31.5f, 0.5f), root);
            CreateGround("Stage 1 Short Route", new Vector2(133.5f, -6.95f), new Vector2(27f, 0.5f), root);
            CreateGround("Stage 1 Timed Route", new Vector2(140.25f, -11.45f), new Vector2(40.5f, 0.5f), root);
            CreateGround("Stage 2 Short Route", new Vector2(233.5f, -6.95f), new Vector2(27f, 0.5f), root);
            CreateGround("Stage 2 Timed Route", new Vector2(240.25f, -11.45f), new Vector2(40.5f, 0.5f), root);
            CreateGround("Stage 3 Short Route", new Vector2(333.5f, -6.95f), new Vector2(27f, 0.5f), root);
            CreateGround("Stage 3 Timed Route", new Vector2(340.25f, -11.45f), new Vector2(40.5f, 0.5f), root);
        }

        private static void BuildSeventhLevelItems(Transform root)
        {
            CreateKey("Key", PrototypeSeventhLevelBuilder.KeyPosition, root);
            CreateTimeBlock("Stage 1 Time Compensation", new Vector2(143f, -10.4f), 2f, root);
            CreateTimeBlock("Stage 2 Time Compensation", new Vector2(243f, -10.4f), 2f, root);
            CreateTimeBlock("Stage 3 Time Compensation", new Vector2(343f, -10.4f), 2f, root);
        }

        private static void BuildSeventhLevelPortals(Transform root)
        {
            CreatePortalPair(root, "Opening Gate", new Vector2(0f, -1.85f), new Vector2(98.75f, -1.85f), 1);
            CreatePortalPair(root, "Choice 1 Upper", new Vector2(114f, 0.7f), new Vector2(120f, -5.6f), 2);
            CreatePortalPair(root, "Choice 1 Upper Return", new Vector2(142.25f, -5.6f), new Vector2(198.75f, -1.85f), 3);
            CreatePortalPair(root, "Choice 1 Lower", new Vector2(114f, -1.85f), new Vector2(120f, -10.1f), 4);
            CreatePortalPair(root, "Choice 1 Lower Return", new Vector2(156.25f, -10.1f), new Vector2(198.75f, -1.85f), 5);
            CreatePortalPair(root, "Choice 2 Upper", new Vector2(214f, 0.7f), new Vector2(220f, -5.6f), 6);
            CreatePortalPair(root, "Choice 2 Upper Return", new Vector2(242.25f, -5.6f), new Vector2(318.75f, -1.85f), 7);
            CreatePortalPair(root, "Choice 2 Lower", new Vector2(214f, -1.85f), new Vector2(220f, -10.1f), 8);
            CreatePortalPair(root, "Choice 2 Lower Return", new Vector2(256.25f, -10.1f), new Vector2(318.75f, -1.85f), 9);
            CreatePortalPair(root, "Choice 3 Left", new Vector2(310f, -1.85f), new Vector2(320f, -5.6f), 10);
            CreatePortalPair(root, "Choice 3 Left Return", new Vector2(342.25f, -5.6f), new Vector2(398.75f, -1.85f), 11);
            CreatePortalPair(root, "Choice 3 Right", new Vector2(330f, -1.85f), new Vector2(320f, -10.1f), 12);
            CreatePortalPair(root, "Choice 3 Right Return", new Vector2(356.25f, -10.1f), new Vector2(398.75f, -1.85f), 13);
        }

        private static void BuildSeventhLevelHazards(Transform root)
        {
            var trapIndex = 1;
            CreateAuthoringTrapRow(root, "Stage 1 Short Trap", 132f, 2, -6.2f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Stage 1 Timed Trap", 148f, 1, -10.7f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Stage 2 Short Trap", 232f, 2, -6.2f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Stage 2 Timed Trap", 248f, 3, -10.7f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Stage 3 Short Trap", 332f, 3, -6.2f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Stage 3 Timed Trap A", 347f, 1, -10.7f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Stage 3 Timed Trap B", 352f, 2, -10.7f, ref trapIndex);
        }

        private static void CreatePortalPair(Transform root, string name, Vector2 entrance, Vector2 exit, int portalId)
        {
            CreatePortalEntrance(name + " Entrance", entrance, root, portalId);
            CreatePortalExit(name + " Exit", exit, root, portalId);
        }

        private static void BuildEighthLevelTerrain(Transform root)
        {
            CreateGround("Opportunity Stage 1", new Vector2(6.75f, -3.2f), new Vector2(36f, 0.5f), root);
            CreateGround("Opportunity Stage 2", new Vector2(114.75f, -3.2f), new Vector2(36f, 0.5f), root);
            CreateGround("Opportunity Stage 3", new Vector2(214.75f, -3.2f), new Vector2(36f, 0.5f), root);
            CreateGround("Opportunity Stage 4 Approach", new Vector2(303.75f, -3.2f), new Vector2(22.5f, 0.5f), root);
            CreateGround("Opportunity Stage 4 Island", new Vector2(325.125f, -3.2f), new Vector2(18f, 0.5f), root);
            CreateGround("Finish Runway", new Vector2(414f, -3.2f), new Vector2(40.5f, 0.5f), root);
            CreateGround("Time Platform 1", new Vector2(17f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Portal Platform 2", new Vector2(118f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Time Step 3", new Vector2(224f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("High Time Platform 3", new Vector2(229f, 0.45f), new Vector2(4.5f, 0.5f), root);
        }

        private static void BuildEighthLevelItems(Transform root)
        {
            CreateKey("Key", PrototypeEighthLevelBuilder.KeyPosition, root);
            CreateTimeBlock("Required Time Plus 1", new Vector2(17f, 0.35f), 5f, root);
            CreateTimeBlock("Required Time Plus 2", new Vector2(129f, -2.15f), 8f, root);
            CreateTimeBlock("Required Time Plus 3", new Vector2(326f, -2.15f), 7f, root);
        }

        private static void BuildEighthLevelPortals(Transform root)
        {
            CreatePortalPair(root, "Opportunity Portal 1", new Vector2(10f, -1.85f), new Vector2(98.75f, -1.85f), 1);
            CreatePortalPair(root, "Opportunity Portal 2", new Vector2(118f, 0.7f), new Vector2(198.75f, -1.85f), 2);
            CreatePortalPair(root, "Opportunity Portal 3", new Vector2(218f, -1.85f), new Vector2(298.75f, -1.85f), 3);
            CreatePortalPair(root, "Opportunity Portal 4", new Vector2(313f, -1.85f), new Vector2(398.75f, -1.85f), 4);
        }

        private static void BuildEighthLevelHazards(Transform root)
        {
            var trapIndex = 1;
            CreateAuthoringTrapRow(root, "Stage 2 Trap", 106f, 1, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Stage 3 Trap", 206f, 2, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Stage 4 Trap A", 306f, 1, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Stage 4 Trap B", 309f, 1, -2.45f, ref trapIndex);
        }

        private static void BuildNinthLevelTerrain(Transform root)
        {
            CreateGround("Dawn Road", new Vector2(22.5f, -3.2f), new Vector2(67.5f, 0.5f), root);
            CreateGround("First Crossing", new Vector2(63f, -3.2f), new Vector2(9f, 0.5f), root);
            CreateGround("Twisting Road 1", new Vector2(99f, -3.2f), new Vector2(58.5f, 0.5f), root);
            CreateGround("Second Crossing", new Vector2(135f, -3.2f), new Vector2(9f, 0.5f), root);
            CreateGround("Twisting Road 2", new Vector2(171f, -3.2f), new Vector2(58.5f, 0.5f), root);
            CreateGround("Third Crossing", new Vector2(207f, -3.2f), new Vector2(9f, 0.5f), root);
            CreateGround("Twisting Road 3", new Vector2(243f, -3.2f), new Vector2(58.5f, 0.5f), root);
            CreateGround("Gem Crossing", new Vector2(279f, -3.2f), new Vector2(9f, 0.5f), root);
            CreateGround("Final Light", new Vector2(306f, -3.2f), new Vector2(40.5f, 0.5f), root);

            CreateGround("Second False Hope Step", new Vector2(174f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Second False Hope Gate", new Vector2(179f, 0.45f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Third False Hope Step", new Vector2(233f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Third False Hope Gate", new Vector2(238f, 0.45f), new Vector2(4.5f, 0.5f), root);

            CreateGround("Mountain Ascent 1", new Vector2(39.75f, -0.65f), new Vector2(2.25f, 0.5f), root, useUnitWidth: false);
            CreateGround("Mountain Ascent 2", new Vector2(42f, 0.1f), new Vector2(2.25f, 0.5f), root, useUnitWidth: false);
            CreateGround("Mountain Peak", new Vector2(44.25f, 0.65f), new Vector2(2.25f, 0.5f), root, useUnitWidth: false);
            CreateGround("Mountain Descent 1", new Vector2(46.5f, 0.1f), new Vector2(2.25f, 0.5f), root, useUnitWidth: false);
            CreateGround("Mountain Descent 2", new Vector2(48.75f, -0.65f), new Vector2(2.25f, 0.5f), root, useUnitWidth: false);
            CreateGround("Mountain Descent Ceiling", new Vector2(44.25f, 2.4f), new Vector2(13.5f, 0.5f), root);

            CreateGround("Relief Mountain Ascent 1", new Vector2(260f, -0.65f), new Vector2(2.25f, 0.5f), root, useUnitWidth: false);
            CreateGround("Relief Mountain Ascent 2", new Vector2(262.25f, 0.1f), new Vector2(2.25f, 0.5f), root, useUnitWidth: false);
            CreateGround("Relief Mountain Peak", new Vector2(264.5f, 0.65f), new Vector2(2.25f, 0.5f), root, useUnitWidth: false);
            CreateGround("Relief Mountain Descent 1", new Vector2(266.75f, 0.1f), new Vector2(2.25f, 0.5f), root, useUnitWidth: false);
            CreateGround("Relief Mountain Descent 2", new Vector2(269f, -0.65f), new Vector2(2.25f, 0.5f), root, useUnitWidth: false);

            CreateGround("Early Time Route Step", new Vector2(85f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Early Time Route Reward", new Vector2(90f, 0.45f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Middle Time Route Step", new Vector2(150f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Middle Time Route Reward", new Vector2(155f, 0.45f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Late Time Route Step", new Vector2(203f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Late Time Route Reward", new Vector2(208f, 0.45f), new Vector2(4.5f, 0.5f), root);

            CreateGround("Fourth Time Lock", new Vector2(247f, -1.2f), new Vector2(13.5f, 0.5f), root);

            CreateGround("Sealed Shortcut", new Vector2(375f, -11.45f), new Vector2(54f, 0.5f), root);
            CreateGround("Fading Shortcut", new Vector2(456f, -11.45f), new Vector2(49.5f, 0.5f), root);
            CreateGround("Abyss Shortcut", new Vector2(526.5f, -11.45f), new Vector2(36f, 0.5f), root);
        }

        private static void BuildNinthLevelItems(Transform root)
        {
            CreateKey("Key", PrototypeNinthLevelBuilder.KeyPosition, root);
            CreateTimeBlock("Mountain Time Drain 1", new Vector2(39.75f, 0.35f), -2f, root);
            CreateTimeBlock("Mountain Time Drain 2", new Vector2(42f, 1.1f), -2f, root);
            CreateTimeBlock("Mountain Time Drain 3", new Vector2(44.25f, 1.65f), -2f, root);
            CreateTimeBlock("Mountain Time Drain 4", new Vector2(46.5f, 1.1f), -2f, root);
            CreateTimeBlock("Mountain Time Drain 5", new Vector2(48.75f, 0.35f), -2f, root);
            CreateVerticalDrainWallAuthoring(root, 118f);
            CreateTimeBlock("Mandatory Time Drain 4", new Vector2(247f, -2.15f), -10f, root);
            CreateTimeBlock("Early Time Plus", new Vector2(90f, 1.45f), 10f, root);
            CreateTimeBlock("Middle Time Plus", new Vector2(155f, 1.45f), 10f, root);
            CreateTimeBlock("Late Time Plus", new Vector2(208f, 1.45f), 10f, root);
            CreateTimeBlock("Gem Mountain Time Drain 1", new Vector2(260f, 0.35f), -10f, root);
            CreateTimeBlock("Gem Mountain Time Drain 2", new Vector2(262.25f, 1.1f), -10f, root);
            CreateTimeBlock("Gem Mountain Time Drain 3", new Vector2(266.75f, 1.1f), -10f, root);
            CreateTimeBlock("Gem Mountain Time Drain 4", new Vector2(269f, 0.35f), -10f, root);
        }

        private static void BuildNinthLevelPortals(Transform root)
        {
            CreatePortalPair(root, "Mountain Dead End Portal", new Vector2(48.75f, -1.85f), new Vector2(348f, -10.1f), 1);
            CreatePortalPair(root, "Fading Shortcut Portal", new Vector2(179f, 1.8f), new Vector2(431.25f, -10.1f), 2);
            CreatePortalPair(root, "Abyss Shortcut Portal", new Vector2(238f, 1.8f), new Vector2(508.5f, -10.1f), 3);
        }

        private static void BuildNinthLevelHazards(Transform root)
        {
            var trapIndex = 1;
            CreateAuthoringTrapRow(root, "Main Trap A", 73f, 2, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Main Trap B", 145f, 1, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Main Trap C", 216f, 3, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Final Trap", 287f, 3, -2.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Mountain Ceiling Roof", 38f, 13, 3.15f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Fourth Lock Roof", 241f, 13, -0.45f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Sealed Branch Wall", 394f, 8, -10.7f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Fading Branch Trap A", 450f, 2, -10.7f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Fading Branch Trap B", 462f, 3, -10.7f, ref trapIndex);
            CreateAuthoringTrapRow(root, "Fading Branch Trap C", 474f, 4, -10.7f, ref trapIndex);
        }

        private static void BuildFirstLevelTerrain(Transform root)
        {
            CreateGround("Start Ground", new Vector2(-3f, -3.2f), new Vector2(13.5f, 0.5f), root);
            CreateGround("Middle Ground", new Vector2(9f, -3.2f), new Vector2(9f, 0.5f), root);
            CreateGround("Long Ground 1", new Vector2(20.25f, -3.2f), new Vector2(13.5f, 0.5f), root);
            CreateGround("Teaching Step", new Vector2(15.75f, -0.85f), new Vector2(4.5f, 0.5f), root);
            CreateGround("High Route", new Vector2(24.75f, 0.45f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Middle Island", new Vector2(33.75f, -3.2f), new Vector2(9f, 0.5f), root);
            CreateGround("Long Ground 2", new Vector2(45f, -3.2f), new Vector2(13.5f, 0.5f), root);
            CreateGround("Key Ground", new Vector2(60.75f, -3.2f), new Vector2(13.5f, 0.5f), root);
            CreateGround("Finish Ground", new Vector2(72f, -3.2f), new Vector2(9f, 0.5f), root);
            CreateGround("Bonus Platform", new Vector2(40f, -0.65f), new Vector2(4.5f, 0.5f), root);
            CreateGround("Key Platform", new Vector2(60f, -0.65f), new Vector2(4.5f, 0.5f), root);
        }

        private static void BuildFirstLevelItems(Transform root)
        {
            CreateKey("Key", new Vector2(60f, 0.35f), root);
            CreateTimeBlock("Time Plus 2", new Vector2(18f, -2.15f), 2f, root);
            CreateTimeBlock("Time Plus 5", new Vector2(40f, 0.35f), 5f, root);
            CreateTimeBlock("Time Minus 3", new Vector2(47f, -2.15f), -3f, root);
        }

        private static void BuildFirstLevelHazards(Transform root)
        {
            var spikes = new[]
            {
                new Vector2(11f, -2.45f),
                new Vector2(34f, -2.45f),
                new Vector2(35f, -2.45f),
                new Vector2(55f, -2.45f),
                new Vector2(56f, -2.45f)
            };

            for (var i = 0; i < spikes.Length; i++)
            {
                CreateAuthoring<PrototypeHazardAuthoring>($"Trap {i + 1}", spikes[i], Vector2.one, root);
            }
        }

        public static void ActivateLevelForEditing(int level)
        {
            var levels = Object.FindObjectsByType<PrototypeLevelAuthoring>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            PrototypeLevelAuthoring selected = null;
            for (var i = 0; i < levels.Length; i++)
            {
                Undo.RecordObject(levels[i].gameObject, "Switch Editable Level");
                var shouldShow = levels[i].LevelNumber == level && selected == null;
                levels[i].gameObject.SetActive(shouldShow);
                if (shouldShow)
                {
                    selected = levels[i];
                }
            }

            if (selected != null)
            {
                Selection.activeGameObject = selected.gameObject;
                EditorGUIUtility.PingObject(selected.gameObject);
                EditorSceneManager.MarkSceneDirty(selected.gameObject.scene);
            }
        }

        public static PrototypeLevelAuthoring FindActiveEditableLevel()
        {
            var levels = Object.FindObjectsByType<PrototypeLevelAuthoring>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (var i = 0; i < levels.Length; i++)
            {
                if (levels[i].gameObject.activeSelf)
                {
                    return levels[i];
                }
            }

            return null;
        }

        [MenuItem("Race Against Time/Create Prototype Prefabs")]
        public static void CreatePrototypePrefabs()
        {
            EnsureFolder(PrefabFolder);
            EnsureFolder(PrototypePrefabFolder);

            SavePrefab(CreateAuthoring<PrototypePlayerStart>("PlayerStart", Vector2.zero, new Vector2(0.8f, 1.2f), null), "PlayerStart");
            SavePrefab(CreateGround("GroundPlatform", Vector2.zero, new Vector2(4.5f, 0.5f), null), "GroundPlatform");
            SavePrefab(CreateAuthoring<PrototypeHazardAuthoring>("Spike", Vector2.zero, new Vector2(0.8f, 0.8f), null), "Spike");
            SavePrefab(CreateAuthoring<PrototypeGoalAuthoring>("Door", Vector2.zero, new Vector2(1.25f, 3.5f), null), "Door");
            SavePrefab(CreateKey("Key", Vector2.zero, null), "Key");
            SavePrefab(CreatePortalEntrance("PortalEntrance", Vector2.zero, null, 1), "PortalEntrance");
            SavePrefab(CreatePortalExit("PortalExit", Vector2.zero, null, 1), "PortalExit");
            SavePrefab(CreateTimeBlock("TimePlus", Vector2.zero, 1f, null), "TimePlus");
            SavePrefab(CreateTimeBlock("TimeMinus", Vector2.zero, -1f, null), "TimeMinus");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            var folder = AssetDatabase.LoadAssetAtPath<Object>(PrototypePrefabFolder);
            Selection.activeObject = folder;
            EditorGUIUtility.PingObject(folder);
            Debug.Log($"Prototype prefabs created at {PrototypePrefabFolder}");
            EditorUtility.DisplayDialog("Prototype Prefabs Created", $"Prefabs were created at:\n{PrototypePrefabFolder}", "OK");
        }

        private static void BuildLevelOneTerrain(Transform root)
        {
            var ground = new Color(0.38f, 0.24f, 0.13f);
            var grass = new Color(0.21f, 0.67f, 0.24f);
            var brick = new Color(0.73f, 0.38f, 0.18f);
            var stone = new Color(0.52f, 0.56f, 0.58f);

            CreateGround("Start Ground", new Vector2(-5.5f, -3.2f), new Vector2(13.5f, 0.5f), root, ground, grass);
            CreateGround("Middle Ground", new Vector2(9.2f, -3.2f), new Vector2(13.5f, 0.5f), root, ground, grass);
            CreateGround("Finish Ground", new Vector2(26.15f, -3.2f), new Vector2(18f, 0.5f), root, ground, grass);
            CreateGround("Step 1", new Vector2(-0.2f, -1.625f), new Vector2(4.5f, 0.5f), root, brick, grass);
            CreateGround("Step 2", new Vector2(2.9f, -0.525f), new Vector2(4.5f, 0.5f), root, brick, grass);
            CreateGround("High Platform", new Vector2(7.2f, 0.825f), new Vector2(4.5f, 0.5f), root, brick, grass);
            CreateGround("Tiny Platform", new Vector2(12.1f, -0.225f), new Vector2(4.5f, 0.5f), root, stone, grass);
            CreateGround("Middle Platform", new Vector2(17.4f, 0.575f), new Vector2(4.5f, 0.5f), root, brick, grass);
            CreateGround("Last Jump", new Vector2(22.2f, -0.975f), new Vector2(4.5f, 0.5f), root, stone, grass);
        }

        private static void BuildLevelOneItems(Transform root)
        {
            CreateKey("Key", new Vector2(12.1f, 0.55f), root);
            CreateTimeBlock("Time Plus", new Vector2(4.8f, 2.35f), 1f, root);
            CreateTimeBlock("Time Minus", new Vector2(19.0f, -2.35f), -1f, root);
        }

        private static void BuildLevelOnePortals(Transform root)
        {
            CreatePortalEntrance("Portal 1 Entrance", new Vector2(-2.5f, -1.85f), root, 1);
            CreatePortalExit("Portal 1 Exit", new Vector2(8.8f, -1.85f), root, 1);
        }

        private static void BuildLevelOneHazards(Transform root)
        {
            var spikes = new[]
            {
                new Vector2(0.2f, -2.45f),
                new Vector2(13.8f, -2.45f),
                new Vector2(15.0f, -2.45f),
                new Vector2(19.0f, -2.45f),
                new Vector2(20.2f, -2.45f)
            };

            for (var i = 0; i < spikes.Length; i++)
            {
                CreateAuthoring<PrototypeHazardAuthoring>($"Trap {i + 1}", spikes[i], Vector2.one, root);
            }
        }

        private static PrototypeGroundAuthoring CreateGround(string name, Vector2 position, Vector2 size, Transform parent, Color? bodyColor = null, Color? topColor = null, bool showGrass = true, bool useUnitWidth = true)
        {
            var ground = CreateAuthoring<PrototypeGroundAuthoring>(name, position, size, parent);
            ground.transform.position = position;
            ground.transform.localScale = new Vector3(size.x, size.y, 1f);
            ground.BodyColor = bodyColor ?? ground.BodyColor;
            ground.TopColor = topColor ?? ground.TopColor;
            ground.ShowGrassTop = showGrass;
            ground.UseUnitWidth = useUnitWidth;
            ground.RefreshPreview();
            return ground;
        }

        private static PrototypeTimeBlockAuthoring CreateTimeBlock(string name, Vector2 position, float seconds, Transform parent)
        {
            var block = CreateAuthoring<PrototypeTimeBlockAuthoring>(name, position, Vector2.one, parent);
            block.Seconds = seconds;
            block.RefreshPreview();
            return block;
        }

        private static void CreateVerticalDrainWallAuthoring(Transform root, float x)
        {
            var heights = new[] { -2.25f, -1.6f, -0.95f, -0.3f, 0.35f, 1f };
            for (var i = 0; i < heights.Length; i++)
            {
                CreateTimeBlock($"Mandatory Vertical Drain {i + 1}", new Vector2(x, heights[i]), -5f, root);
            }
        }

        private static PrototypeKeyAuthoring CreateKey(string name, Vector2 position, Transform parent)
        {
            var key = CreateAuthoring<PrototypeKeyAuthoring>(name, position, new Vector2(0.5f, 0.5f), parent);
            key.transform.rotation = Quaternion.Euler(0f, 0f, 45f);
            return key;
        }

        private static PrototypePortalEntranceAuthoring CreatePortalEntrance(string name, Vector2 position, Transform parent, int portalId)
        {
            var entrance = CreateAuthoring<PrototypePortalEntranceAuthoring>(name, position, new Vector2(1.25f, 2.2f), parent);
            entrance.PortalId = portalId;
            return entrance;
        }

        private static PrototypePortalExitAuthoring CreatePortalExit(string name, Vector2 position, Transform parent, int portalId)
        {
            var exit = CreateAuthoring<PrototypePortalExitAuthoring>(name, position, new Vector2(1.25f, 2.2f), parent);
            exit.PortalId = portalId;
            return exit;
        }

        private static T CreateAuthoring<T>(string name, Vector2 position, Vector2 scale, Transform parent) where T : Component
        {
            var gameObject = new GameObject(name);
            if (parent != null)
            {
                gameObject.transform.SetParent(parent, true);
            }

            gameObject.transform.position = position;
            gameObject.transform.localScale = new Vector3(scale.x, scale.y, 1f);
            return gameObject.AddComponent<T>();
        }

        private static void SavePrefab(Component component, string name)
        {
            var path = $"{PrototypePrefabFolder}/{name}.prefab";
            PrefabUtility.SaveAsPrefabAsset(component.gameObject, path);
            Object.DestroyImmediate(component.gameObject);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var parent = System.IO.Path.GetDirectoryName(path)?.Replace("\\", "/");
            var name = System.IO.Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }

            AssetDatabase.CreateFolder(parent ?? "Assets", name);
        }
    }
}
#endif
