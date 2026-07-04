using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeHudUI
    {
        public static void Draw(PrototypeGameState state)
        {
            var writingFont = PrototypeChineseFontProvider.WritingFont;
            if (writingFont != null)
            {
                GUI.skin.font = writingFont;
            }

            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 24,
                normal = { textColor = Color.black }
            };

            var hudButtonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 24,
                fontStyle = FontStyle.Bold
            };

            if (GUI.Button(new Rect(20f, 18f, 140f, 48f), "返回", hudButtonStyle))
            {
                state.ToggleGameMenu();
            }

            GUI.Label(new Rect(180f, 24f, 220f, 36f), $"第 {state.CurrentLevel} 关", style);
            DrawTimer(state);

            if (state.IsDoorHintVisible)
            {
                DrawDoorHint();
            }

            if (state.IsGameMenuOpen)
            {
                DrawGameMenu(state);
            }

            if (state.HasFailed)
            {
                DrawFailureMenu(state);
                return;
            }

            if (state.IsComplete)
            {
                DrawCompleteMenu(state);
            }
        }

        private static void DrawCompleteMenu(PrototypeGameState state)
        {
            var winStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 44,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(1f, 0.95f, 0.25f) }
            };

            var buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 28,
                fontStyle = FontStyle.Bold
            };

            GUI.Label(new Rect(Screen.width * 0.5f - 330f, 70f, 660f, 90f), "宝石归位，通关成功！", winStyle);

            var buttonY = 172f;
            if (state.CurrentLevel < PrototypeLevelSettings.LevelCount && GUI.Button(new Rect(Screen.width * 0.5f - 190f, buttonY, 380f, 58f), "下一关", buttonStyle))
            {
                MarioPrototypeBootstrap.Instance?.BuildNextLevel(state.CurrentLevel);
            }

            if (GUI.Button(new Rect(Screen.width * 0.5f - 190f, buttonY + 70f, 380f, 58f), "选择关卡", buttonStyle))
            {
                MarioPrototypeBootstrap.Instance?.ShowLevelSelect();
            }
        }

        private static void DrawTimer(PrototypeGameState state)
        {
            const float width = 120f;
            const float height = 42f;
            var player = state.PlayerTransform;
            var camera = Camera.main;
            if (player == null || camera == null)
            {
                return;
            }

            var screenPoint = camera.WorldToScreenPoint(player.position + Vector3.up * 1.45f);
            if (screenPoint.z <= 0f)
            {
                return;
            }

            var rect = new Rect(
                Mathf.Clamp(screenPoint.x - width * 0.5f, 8f, Screen.width - width - 8f),
                Mathf.Clamp(Screen.height - screenPoint.y - height * 0.5f, 8f, Screen.height - height - 8f),
                width,
                height);

            var timeStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 30,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = state.TimeRemaining <= 3f ? new Color(1f, 0.28f, 0.22f) : new Color(1f, 0.93f, 0.22f) }
            };

            GUI.Label(rect, $"{state.TimeRemaining:0.0}", timeStyle);
        }

        private static void DrawDoorHint()
        {
            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 30,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(1f, 0.82f, 0.18f) }
            };

            var state = PrototypeGameState.Instance;
            var message = state != null ? state.DoorHintMessage : "门被封印了，先找到宝石！";
            GUI.Label(new Rect(Screen.width * 0.5f - 320f, 112f, 640f, 54f), message, style);
        }

        private static void DrawGameMenu(PrototypeGameState state)
        {
            var rect = new Rect(20f, 78f, 280f, 238f);
            GUI.color = new Color(0.05f, 0.06f, 0.08f, 0.94f);
            GUI.Box(rect, GUIContent.none);
            GUI.color = Color.white;

            var titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 26,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };

            var buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 24,
                fontStyle = FontStyle.Bold
            };

            GUI.Label(new Rect(rect.x + 16f, rect.y + 14f, rect.width - 32f, 36f), "游戏菜单", titleStyle);

            if (GUI.Button(new Rect(rect.x + 22f, rect.y + 62f, rect.width - 44f, 48f), "重新开始", buttonStyle))
            {
                MarioPrototypeBootstrap.Instance?.RestartCurrentLevel();
            }

            if (GUI.Button(new Rect(rect.x + 22f, rect.y + 122f, rect.width - 44f, 48f), "返回主菜单", buttonStyle))
            {
                MarioPrototypeBootstrap.Instance?.ShowMainMenu();
            }

            if (GUI.Button(new Rect(rect.x + 22f, rect.y + 182f, rect.width - 44f, 48f), "继续游戏", buttonStyle))
            {
                state.CloseGameMenu();
            }
        }

        private static void DrawFailureMenu(PrototypeGameState state)
        {
            var rect = new Rect(Screen.width * 0.5f - 240f, 96f, 480f, 260f);
            GUI.color = new Color(0.05f, 0.06f, 0.08f, 0.94f);
            GUI.Box(rect, GUIContent.none);
            GUI.color = Color.white;

            var titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 42,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(1f, 0.32f, 0.28f) }
            };

            var buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 28,
                fontStyle = FontStyle.Bold
            };

            GUI.Label(new Rect(rect.x + 20f, rect.y + 24f, rect.width - 40f, 58f), state.FailureMessage, titleStyle);

            if (GUI.Button(new Rect(rect.x + 60f, rect.y + 102f, rect.width - 120f, 58f), "重新开始", buttonStyle))
            {
                MarioPrototypeBootstrap.Instance?.RestartCurrentLevel();
            }

            if (GUI.Button(new Rect(rect.x + 60f, rect.y + 178f, rect.width - 120f, 58f), "返回主菜单", buttonStyle))
            {
                MarioPrototypeBootstrap.Instance?.ShowMainMenu();
            }
        }
    }
}
