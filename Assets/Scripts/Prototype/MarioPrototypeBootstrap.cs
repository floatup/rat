using UnityEngine;

namespace RatGame.Prototype
{
    [DefaultExecutionOrder(-1000)]
    public sealed class MarioPrototypeBootstrap : MonoBehaviour
    {
        private enum PrototypeScreen
        {
            MainMenu,
            LevelSelect,
            Settings,
            Playing
        }

        public enum FailureReason
        {
            TimeUp,
            Spike,
            Enemy,
            Fall
        }

        public static MarioPrototypeBootstrap Instance { get; private set; }

        private PrototypeScreen screen = PrototypeScreen.MainMenu;
        private int currentLevel = 1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootstrapExists()
        {
            if (FindFirstObjectByType<MarioPrototypeBootstrap>() != null)
            {
                return;
            }

            new GameObject("Prototype Bootstrap").AddComponent<MarioPrototypeBootstrap>();
        }

        private void Awake()
        {
            if (FindObjectsByType<MarioPrototypeBootstrap>(FindObjectsSortMode.None).Length > 1)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            ShowMainMenu();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void OnGUI()
        {
            if (screen == PrototypeScreen.Playing)
            {
                return;
            }

            PrototypeMenuUI.Draw(
                this,
                screen == PrototypeScreen.MainMenu,
                screen == PrototypeScreen.Settings);
        }

        public void ShowMainMenu()
        {
            PrototypeLevelBuilder.ClearLevel();
            PrototypeCameraRig.SetupMenuCamera();
            screen = PrototypeScreen.MainMenu;
            PrototypeMusicPlayer.EnsureExists().PlayMenuMusic();
        }

        public void ShowLevelSelect()
        {
            PrototypeLevelBuilder.ClearLevel();
            PrototypeCameraRig.SetupMenuCamera();
            screen = PrototypeScreen.LevelSelect;
            PrototypeMusicPlayer.EnsureExists().PlayMenuMusic();
        }

        public void ShowSettings()
        {
            PrototypeLevelBuilder.ClearLevel();
            PrototypeCameraRig.SetupMenuCamera();
            screen = PrototypeScreen.Settings;
            PrototypeMusicPlayer.EnsureExists().PlayMenuMusic();
        }

        public void StartLevel(int level)
        {
            PrototypeLevelBuilder.ClearLevel();
            Physics2D.gravity = new Vector2(0f, -25f);
            screen = PrototypeScreen.Playing;
            currentLevel = Mathf.Clamp(level, 1, PrototypeLevelSettings.LevelCount);
            PrototypeMusicPlayer.EnsureExists().PlayLevelMusic(currentLevel);
            PrototypeLevelBuilder.Build(currentLevel);
        }

        public void RestartCurrentLevel()
        {
            StartLevel(currentLevel);
        }

        public void BuildNextLevel(int completedLevel)
        {
            StartLevel(Mathf.Clamp(completedLevel + 1, 1, PrototypeLevelSettings.LevelCount));
        }

        public void ExitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
