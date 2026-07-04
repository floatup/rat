using System.Collections.Generic;
using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypeLevelProgress
    {
        private static readonly HashSet<int> CompletedLevels = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnGameStart()
        {
            CompletedLevels.Clear();
        }

        public static bool IsCompleted(int level)
        {
            return CompletedLevels.Contains(level);
        }

        public static void MarkCompleted(int level)
        {
            CompletedLevels.Add(level);
        }
    }
}
