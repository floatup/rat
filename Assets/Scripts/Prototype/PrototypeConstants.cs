using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeLayers
    {
        public const int Ground = 6;
        public const int Hazard = 7;
        public const int Goal = 8;
        public const int Player = 9;
        public const int Enemy = 10;
    }

    public readonly struct TimeBlockSpec
    {
        public TimeBlockSpec(Vector2 position, float seconds)
        {
            Position = position;
            Seconds = seconds;
        }

        public Vector2 Position { get; }
        public float Seconds { get; }
    }

    public static class PrototypeLevelSettings
    {
        public const int LevelCount = 9;

        public static readonly Vector2 PlayerSpawn = new(-8f, -2.15f);

        public static string GetLevelDisplayName(int level)
        {
            return level switch
            {
                1 => "初出茅庐",
                2 => "人心叵测",
                3 => "时不我与",
                4 => "勇者不惧",
                5 => "大智若愚",
                6 => "故步自封",
                7 => "当机立断",
                8 => "机不可失",
                9 => "柳暗花明",
                _ => $"第 {level} 关"
            };
        }

        public static float GetLevelTimeLimit(int level)
        {
            return level switch
            {
                1 => 15f,
                2 => 20f,
                3 => 12f,
                4 => 20f,
                5 => 60f,
                6 => 60f,
                7 => 20f,
                8 => 8f,
                9 => 60f,
                _ => 10f
            };
        }

        public static TimeBlockSpec[] GetTimeBlocksForLevel(int level)
        {
            return level switch
            {
                1 => new[]
                {
                    new TimeBlockSpec(new Vector2(18f, -2.15f), 2f),
                    new TimeBlockSpec(new Vector2(40f, 0.35f), 5f),
                    new TimeBlockSpec(new Vector2(47f, -2.15f), -3f)
                },
                2 => new[] { new TimeBlockSpec(new Vector2(6.0f, 1.65f), 1f), new TimeBlockSpec(new Vector2(13.2f, -2.35f), -1f) },
                3 => new[] { new TimeBlockSpec(new Vector2(6.0f, 2.65f), 1f), new TimeBlockSpec(new Vector2(13.0f, -2.35f), -1f) },
                4 => new[] { new TimeBlockSpec(new Vector2(12.8f, 3.05f), 1f), new TimeBlockSpec(new Vector2(18.8f, -2.35f), -1f) },
                5 => new[] { new TimeBlockSpec(new Vector2(12.8f, 3.05f), 1f), new TimeBlockSpec(new Vector2(18.4f, -2.35f), -1f) },
                6 => new[] { new TimeBlockSpec(new Vector2(12.8f, 3.05f), 1f), new TimeBlockSpec(new Vector2(18.4f, -2.35f), -1f) },
                7 => new[] { new TimeBlockSpec(new Vector2(12.8f, 3.05f), 1f), new TimeBlockSpec(new Vector2(18.4f, -2.35f), -1f) },
                8 => new[] { new TimeBlockSpec(new Vector2(12.8f, 3.05f), 1f), new TimeBlockSpec(new Vector2(18.4f, -2.35f), -1f) },
                9 => new[] { new TimeBlockSpec(new Vector2(12.8f, 3.05f), 1f), new TimeBlockSpec(new Vector2(18.4f, -2.35f), -1f) },
                _ => new[] { new TimeBlockSpec(new Vector2(4.8f, 2.35f), 1f), new TimeBlockSpec(new Vector2(19.0f, -2.35f), -1f) }
            };
        }
    }
}
