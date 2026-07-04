using System.Collections.Generic;
using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeLevelGemLibrary
    {
        private static readonly Dictionary<int, Sprite> Sprites = new();

        public static Sprite GetSprite(int level)
        {
            level = Mathf.Clamp(level, 1, PrototypeLevelSettings.LevelCount);
            if (Sprites.TryGetValue(level, out var sprite))
            {
                return sprite;
            }

            sprite = Resources.Load<Sprite>($"Keys/Level{level:00}Gem");
            if (sprite != null)
            {
                Sprites[level] = sprite;
            }

            return sprite;
        }
    }
}
