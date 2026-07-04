using System.Text;
using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeSpawnTextBuilder
    {
        public const string DefaultMessage = "争分夺秒，找到宝石！";
        public const string FirstLevelMessage = "初出茅庐";

        public static string GetMessageForLevel(int level)
        {
            var levelName = PrototypeLevelSettings.GetLevelDisplayName(level);
            var explanation = GetExplanationForLevel(level);
            return string.IsNullOrWhiteSpace(explanation)
                ? levelName
                : $"{levelName}\n{explanation}";
        }

        private static string GetExplanationForLevel(int level)
        {
            return level switch
            {
                1 => "亲爱的“语”，冒险之路从这里开始",
                2 => "你能相信的，只有你自己",
                3 => "多一秒，就多一分生路",
                4 => "向前，纵身一跃",
                5 => "机关算尽太聪明，反误了卿卿性命",
                6 => "走过的路，并不总是好走",
                7 => "有些抉择，容不得哪怕一秒的迟疑",
                8 => "天予不取，必受其咎",
                9 => "亲爱的“语”，翻过这座山，\n你会看到黎明的曙光",
                _ => string.Empty
            };
        }

        public static void Build(Transform root, Vector2 spawn, string message, Vector2 offset)
        {
            if (Application.isPlaying && PrototypeGameState.Instance != null)
            {
                var level = PrototypeGameState.Instance.CurrentLevel;
                var explanation = GetExplanationForLevel(level);
                var position = spawn + offset;

                CreateText(
                    root,
                    "Spawn Message Title",
                    position + Vector2.up * 0.7f,
                    PrototypeLevelSettings.GetLevelDisplayName(level),
                    104,
                    0.09f,
                    new Color(0.25f, 0.12f, 0.32f),
                    8);

                if (!string.IsNullOrWhiteSpace(explanation))
                {
                    CreateText(
                        root,
                        "Spawn Message Explanation",
                        position + Vector2.down * 0.55f,
                        explanation,
                        84,
                        0.075f,
                        new Color(0.58f, 0.43f, 0.65f),
                        level == 9 ? 14 : 24);
                }

                return;
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            CreateText(
                root,
                "Spawn Message Text",
                spawn + offset + Vector2.up * 0.7f,
                message,
                104,
                0.09f,
                new Color(0.25f, 0.12f, 0.32f),
                12);
        }

        private static void CreateText(
            Transform root,
            string objectName,
            Vector2 position,
            string message,
            int fontSize,
            float characterSize,
            Color color,
            int charactersPerLine)
        {
            var textObject = new GameObject(objectName);
            textObject.transform.SetParent(root, true);
            textObject.transform.position = new Vector3(position.x, position.y, -0.1f);

            var textMesh = textObject.AddComponent<TextMesh>();
            textMesh.text = WrapText(message, charactersPerLine);
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.alignment = TextAlignment.Center;
            textMesh.fontSize = fontSize;
            textMesh.characterSize = characterSize;
            textMesh.lineSpacing = 0.9f;
            textMesh.color = color;

            var font = PrototypeChineseFontProvider.WritingFont;
            if (font != null)
            {
                textMesh.font = font;
                textObject.GetComponent<MeshRenderer>().sharedMaterial = font.material;
            }

            textObject.GetComponent<MeshRenderer>().sortingOrder = 13;
        }

        private static string WrapText(string value, int charactersPerLine)
        {
            var builder = new StringBuilder();
            var lineLength = 0;
            for (var i = 0; i < value.Length; i++)
            {
                var character = value[i];
                if (character == '\r')
                {
                    continue;
                }

                if (character == '\n')
                {
                    builder.Append(character);
                    lineLength = 0;
                    continue;
                }

                if (lineLength >= charactersPerLine)
                {
                    builder.Append('\n');
                    lineLength = 0;
                }

                builder.Append(character);
                lineLength++;
            }

            return builder.ToString();
        }
    }
}
