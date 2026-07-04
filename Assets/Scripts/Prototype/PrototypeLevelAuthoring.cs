using UnityEngine;

namespace RatGame.Prototype
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class PrototypeLevelAuthoring : MonoBehaviour
    {
        [Min(1)] public int LevelNumber = 1;
        [Min(0.1f)] public float TimeLimit = 10f;
        public Vector2 CameraMin = new(-8.5f, -0.5f);
        public Vector2 CameraMax = new(32f, 3.2f);
        public float FallDeathY = -8f;
        public bool BuildBackground = true;

        [Header("Spawn Message")]
        [TextArea(2, 5)] public string SpawnMessage = PrototypeSpawnTextBuilder.DefaultMessage;
        public Vector2 SpawnMessageOffset = new(0.8f, 3.15f);

        [SerializeField, HideInInspector] private int terrainLayoutVersion;

        private void OnEnable()
        {
            UpgradeTerrainLayout();
        }

        private void OnValidate()
        {
            if (!Application.isPlaying)
            {
                gameObject.tag = "EditorOnly";
            }

            LevelNumber = Mathf.Clamp(LevelNumber, 1, PrototypeLevelSettings.LevelCount);
            TimeLimit = Mathf.Max(0.1f, TimeLimit);
            UpgradeTerrainLayout();
        }

        public Vector2 SpawnPoint
        {
            get
            {
                var marker = GetComponentInChildren<PrototypePlayerStart>(true);
                return marker != null ? (Vector2)marker.transform.position : PrototypeLevelSettings.PlayerSpawn;
            }
        }

        public static PrototypeLevelAuthoring FindForLevel(int level)
        {
            var levels = Object.FindObjectsByType<PrototypeLevelAuthoring>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            PrototypeLevelAuthoring match = null;
            for (var i = 0; i < levels.Length; i++)
            {
                if (levels[i].LevelNumber != level)
                {
                    continue;
                }

                if (match == null || (!match.gameObject.activeSelf && levels[i].gameObject.activeSelf))
                {
                    match = levels[i];
                }
            }

            return match;
        }

        public static void HideAllRuntimeAuthoringRoots()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            var levels = Object.FindObjectsByType<PrototypeLevelAuthoring>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (var i = 0; i < levels.Length; i++)
            {
                levels[i].gameObject.SetActive(false);
            }
        }

        private void UpgradeTerrainLayout()
        {
            const int currentVersion = 1;
            if (terrainLayoutVersion >= currentVersion || LevelNumber != 1)
            {
                return;
            }

            SetGroundTransform("Start Ground", new Vector2(-5.5f, -3.2f), new Vector2(13.5f, 0.5f));
            SetGroundTransform("Middle Ground", new Vector2(9.2f, -3.2f), new Vector2(13.5f, 0.5f));
            SetGroundTransform("Finish Ground", new Vector2(26.15f, -3.2f), new Vector2(18f, 0.5f));

            var traps = GetComponentsInChildren<PrototypeHazardAuthoring>(true);
            for (var i = 0; i < traps.Length; i++)
            {
                var x = TrapPositionForName(traps[i].name);
                if (float.IsNaN(x))
                {
                    continue;
                }

                var position = traps[i].transform.localPosition;
                traps[i].transform.localPosition = new Vector3(x, -2.45f, position.z);
            }

            terrainLayoutVersion = currentVersion;
        }

        private void SetGroundTransform(string objectName, Vector2 position, Vector2 size)
        {
            var grounds = GetComponentsInChildren<PrototypeGroundAuthoring>(true);
            for (var i = 0; i < grounds.Length; i++)
            {
                if (grounds[i].name != objectName)
                {
                    continue;
                }

                var z = grounds[i].transform.localPosition.z;
                grounds[i].transform.localPosition = new Vector3(position.x, position.y, z);
                grounds[i].transform.localScale = new Vector3(size.x, size.y, 1f);
                return;
            }
        }

        private static float TrapPositionForName(string objectName)
        {
            if (objectName.EndsWith("1")) return 0.2f;
            if (objectName.EndsWith("2")) return 13.8f;
            if (objectName.EndsWith("3")) return 15.0f;
            if (objectName.EndsWith("4")) return 19.0f;
            if (objectName.EndsWith("5")) return 20.2f;
            return float.NaN;
        }
    }
}
