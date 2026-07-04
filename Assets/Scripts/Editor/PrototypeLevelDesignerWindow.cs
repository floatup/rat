#if UNITY_EDITOR
using RatGame.Prototype;
using UnityEditor;
using UnityEngine;

namespace RatGame.Editor
{
    public sealed class PrototypeLevelDesignerWindow : EditorWindow
    {
        private const string PrototypePrefabFolder = "Assets/Prefabs/Prototype";

        [MenuItem("Window/Race Against Time/九关设计器")]
        public static void Open()
        {
            var window = GetWindow<PrototypeLevelDesignerWindow>("九关设计器");
            window.minSize = new Vector2(430f, 470f);
            window.Show();
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("Race Against Time 九关设计器", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("每个 Editable Level 根物体是一关。切换关卡时只显示当前关，其他关仍会保存并可被游戏加载。", MessageType.Info);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("创建或补齐全部九关", GUILayout.Height(34f)))
            {
                PrototypeAuthoringMenu.CreateAllEditableLevels();
            }

            if (GUILayout.Button("生成可拖拽组件", GUILayout.Height(34f)))
            {
                PrototypeAuthoringMenu.CreatePrototypePrefabs();
            }
            EditorGUILayout.EndHorizontal();

            if (GUILayout.Button("定位可拖拽组件文件夹", GUILayout.Height(26f)))
            {
                var folder = AssetDatabase.LoadAssetAtPath<Object>(PrototypePrefabFolder);
                Selection.activeObject = folder;
                EditorGUIUtility.PingObject(folder);
            }

            EditorGUILayout.Space(10f);
            DrawLevelGrid();
            EditorGUILayout.Space(12f);
            DrawActiveLevelSummary();
        }

        private static void DrawLevelGrid()
        {
            for (var row = 0; row < 3; row++)
            {
                EditorGUILayout.BeginHorizontal();
                for (var column = 0; column < 3; column++)
                {
                    var level = row * 3 + column + 1;
                    var authoring = PrototypeLevelAuthoring.FindForLevel(level);
                    var previousColor = GUI.backgroundColor;
                    if (authoring != null && authoring.gameObject.activeSelf)
                    {
                        GUI.backgroundColor = new Color(0.48f, 0.86f, 0.58f);
                    }

                    var label = authoring == null ? $"创建第 {level} 关" : $"编辑第 {level} 关";
                    if (GUILayout.Button(label, GUILayout.Height(46f)))
                    {
                        PrototypeAuthoringMenu.CreateEditableLevel(level);
                        PrototypeAuthoringMenu.ActivateLevelForEditing(level);
                    }

                    GUI.backgroundColor = previousColor;
                }
                EditorGUILayout.EndHorizontal();
            }
        }

        private static void DrawActiveLevelSummary()
        {
            var active = PrototypeAuthoringMenu.FindActiveEditableLevel();
            if (active == null)
            {
                EditorGUILayout.HelpBox("当前没有显示任何可编辑关卡。请点击上方关卡按钮。", MessageType.Warning);
                return;
            }

            EditorGUILayout.LabelField($"当前编辑：第 {active.LevelNumber} 关", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("倒计时", $"{active.TimeLimit:0.##} 秒");
            EditorGUILayout.LabelField("地面", active.GetComponentsInChildren<PrototypeGroundAuthoring>(true).Length.ToString());
            EditorGUILayout.LabelField("陷阱", active.GetComponentsInChildren<PrototypeHazardAuthoring>(true).Length.ToString());
            EditorGUILayout.LabelField("能量球", active.GetComponentsInChildren<PrototypeTimeBlockAuthoring>(true).Length.ToString());
            EditorGUILayout.LabelField("传送入口", active.GetComponentsInChildren<PrototypePortalEntranceAuthoring>(true).Length.ToString());

            if (GUILayout.Button("在 Inspector 中编辑关卡设置", GUILayout.Height(28f)))
            {
                Selection.activeGameObject = active.gameObject;
                EditorGUIUtility.PingObject(active.gameObject);
            }

            var duplicateCount = CountLevels(active.LevelNumber);
            if (duplicateCount > 1)
            {
                EditorGUILayout.HelpBox($"发现 {duplicateCount} 个 LevelNumber 为 {active.LevelNumber} 的根物体，请删除重复项或修改编号。", MessageType.Error);
            }
        }

        private static int CountLevels(int level)
        {
            var levels = Object.FindObjectsByType<PrototypeLevelAuthoring>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var count = 0;
            for (var i = 0; i < levels.Length; i++)
            {
                if (levels[i].LevelNumber == level)
                {
                    count++;
                }
            }

            return count;
        }

        private void OnHierarchyChange()
        {
            Repaint();
        }

        private void OnSelectionChange()
        {
            Repaint();
        }
    }
}
#endif
