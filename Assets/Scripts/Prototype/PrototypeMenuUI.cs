using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeMenuUI
    {
        public static void Draw(MarioPrototypeBootstrap owner, bool isMainMenu, bool isSettings)
        {
            DrawBackground();

            var writingFont = PrototypeChineseFontProvider.WritingFont;
            if (writingFont != null)
            {
                GUI.skin.font = writingFont;
            }

            var width = Mathf.Min(720f, Screen.width - 40f);
            var height = Mathf.Min(isMainMenu || isSettings ? 480f : 720f, Screen.height - 40f);
            var rect = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);

            GUILayout.BeginArea(new Rect(rect.x + 46f, rect.y + 38f, rect.width - 92f, rect.height - 76f));

            var titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 44,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.38f, 0.27f, 0.43f) }
            };

            var buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 30,
                fixedHeight = 68f
            };

            var mainTitleStyle = new GUIStyle(titleStyle)
            {
                fontSize = 58
            };

            var settingLabelStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 30,
                normal = { textColor = new Color(0.12f, 0.24f, 0.26f) }
            };

            var volumeStyle = new GUIStyle(settingLabelStyle)
            {
                fontSize = 26
            };

            var sliderStyle = new GUIStyle(GUI.skin.horizontalSlider)
            {
                fixedHeight = 18f
            };

            var sliderThumbStyle = new GUIStyle(GUI.skin.horizontalSliderThumb)
            {
                fixedWidth = 28f,
                fixedHeight = 34f
            };

            if (isMainMenu)
            {
                GUILayout.Label("时之轻语", mainTitleStyle, GUILayout.Height(108f));
                GUILayout.Space(24f);

                if (GUILayout.Button("开始游戏", buttonStyle))
                {
                    owner.ShowLevelSelect();
                }

                GUILayout.Space(18f);

                if (GUILayout.Button("设置", buttonStyle))
                {
                    owner.ShowSettings();
                }

                GUILayout.Space(18f);

                if (GUILayout.Button("退出游戏", buttonStyle))
                {
                    owner.ExitGame();
                }
            }
            else if (isSettings)
            {
                GUILayout.Label("设置", titleStyle, GUILayout.Height(90f));
                GUILayout.Space(24f);
                GUILayout.Label("背景音乐音量", settingLabelStyle, GUILayout.Height(48f));

                var musicPlayer = PrototypeMusicPlayer.EnsureExists();
                var sliderArea = GUILayoutUtility.GetRect(
                    GUIContent.none,
                    sliderStyle,
                    GUILayout.ExpandWidth(true),
                    GUILayout.Height(42f));
                var sliderRect = new Rect(sliderArea.x, sliderArea.y + 12f, sliderArea.width, 18f);
                var volume = GUI.HorizontalSlider(
                    sliderRect,
                    musicPlayer.MusicVolume,
                    0f,
                    1f,
                    sliderStyle,
                    sliderThumbStyle);
                musicPlayer.SetMusicVolume(volume);

                GUILayout.Label($"{Mathf.RoundToInt(volume * 100f)}%", volumeStyle, GUILayout.Height(42f));
                GUILayout.FlexibleSpace();

                if (GUILayout.Button("返回主菜单", buttonStyle))
                {
                    owner.ShowMainMenu();
                }
            }
            else
            {
                GUILayout.Label("选择关卡", titleStyle, GUILayout.Height(90f));
                GUILayout.Space(18f);

                DrawLevelGrid(owner, buttonStyle);
                GUILayout.Space(24f);

                if (GUILayout.Button("返回主菜单", buttonStyle))
                {
                    owner.ShowMainMenu();
                }
            }

            GUILayout.EndArea();
        }

        private static void DrawBackground()
        {
            var background = PrototypeMenuBackgroundLibrary.Background;
            if (background != null)
            {
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), background, ScaleMode.ScaleAndCrop);
            }
        }

        private static void DrawLevelGrid(MarioPrototypeBootstrap owner, GUIStyle buttonStyle)
        {
            const int columns = 3;
            for (var firstLevel = 1; firstLevel <= PrototypeLevelSettings.LevelCount; firstLevel += columns)
            {
                GUILayout.BeginHorizontal();
                for (var column = 0; column < columns; column++)
                {
                    if (column > 0)
                    {
                        GUILayout.Space(14f);
                    }

                    var level = firstLevel + column;
                    if (level <= PrototypeLevelSettings.LevelCount)
                    {
                        DrawLevelButton(owner, level, buttonStyle);
                    }
                    else
                    {
                        GUILayout.FlexibleSpace();
                    }
                }

                GUILayout.EndHorizontal();
                if (firstLevel + columns <= PrototypeLevelSettings.LevelCount)
                {
                    GUILayout.Space(14f);
                }
            }
        }

        private static void DrawLevelButton(MarioPrototypeBootstrap owner, int level, GUIStyle buttonStyle)
        {
            var rect = GUILayoutUtility.GetRect(GUIContent.none, buttonStyle, GUILayout.ExpandWidth(true), GUILayout.Height(buttonStyle.fixedHeight));
            if (GUI.Button(rect, GUIContent.none, buttonStyle))
            {
                owner.StartLevel(level);
            }

            var sprite = PrototypeLevelGemLibrary.GetSprite(level);
            var textX = rect.x + 12f;
            if (sprite != null)
            {
                var iconSize = Mathf.Min(52f, rect.height - 12f);
                var iconRect = new Rect(rect.x + 10f, rect.y + (rect.height - iconSize) * 0.5f, iconSize, iconSize);
                DrawGemSlot(iconRect, sprite, PrototypeLevelProgress.IsCompleted(level));
                textX = iconRect.xMax + 4f;
            }

            var textStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 26,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white }
            };
            GUI.Label(new Rect(textX, rect.y, rect.xMax - textX - 8f, rect.height), PrototypeLevelSettings.GetLevelDisplayName(level), textStyle);
        }

        private static void DrawGemSlot(Rect rect, Sprite sprite, bool isCompleted)
        {
            var rimRect = new Rect(rect.x - 2f, rect.y - 2f, rect.width + 4f, rect.height + 4f);
            DrawSprite(rimRect, sprite, new Color(0.72f, 0.76f, 0.78f, 0.55f));
            DrawSprite(rect, sprite, new Color(0.035f, 0.04f, 0.055f, 0.96f));

            if (isCompleted)
            {
                DrawSprite(rect, sprite, Color.white);
            }
        }

        private static void DrawSprite(Rect rect, Sprite sprite, Color color)
        {
            var texture = sprite.texture;
            var source = sprite.textureRect;
            var uv = new Rect(
                source.x / texture.width,
                source.y / texture.height,
                source.width / texture.width,
                source.height / texture.height);
            var previousColor = GUI.color;
            GUI.color = color;
            GUI.DrawTextureWithTexCoords(rect, texture, uv, true);
            GUI.color = previousColor;
        }
    }

    public static class PrototypeMenuBackgroundLibrary
    {
        private static Texture2D background;

        public static Texture2D Background => background != null
            ? background
            : background = Resources.Load<Texture2D>("UI/MenuBackground");
    }
}
