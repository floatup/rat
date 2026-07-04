using UnityEngine;

namespace RatGame.Prototype
{
    public sealed class PrototypeMusicPlayer : MonoBehaviour
    {
        private const string VolumePreferenceKey = "RatGame.BgmVolume";

        public static PrototypeMusicPlayer Instance { get; private set; }
        public float MusicVolume => musicVolume;

        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.45f;

        private AudioSource audioSource;
        private string currentTrack;

        public static PrototypeMusicPlayer EnsureExists()
        {
            if (Instance != null)
            {
                return Instance;
            }

            var existing = FindFirstObjectByType<PrototypeMusicPlayer>();
            if (existing != null)
            {
                return existing;
            }

            return new GameObject("Prototype Music Player").AddComponent<PrototypeMusicPlayer>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            musicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumePreferenceKey, musicVolume));
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.loop = true;
            audioSource.volume = musicVolume;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                PlayerPrefs.Save();
                Instance = null;
            }
        }

        public void PlayMenuMusic()
        {
            PlayTrack("menu");
        }

        public void PlayLevelMusic(int level)
        {
            PlayTrack(Mathf.Clamp(level, 1, PrototypeLevelSettings.LevelCount).ToString("00"));
        }

        public void SetMusicVolume(float volume)
        {
            var clampedVolume = Mathf.Clamp01(volume);
            if (Mathf.Approximately(musicVolume, clampedVolume))
            {
                return;
            }

            musicVolume = clampedVolume;
            if (audioSource != null)
            {
                audioSource.volume = musicVolume;
            }

            PlayerPrefs.SetFloat(VolumePreferenceKey, musicVolume);
        }

        private void PlayTrack(string trackName)
        {
            if (currentTrack == trackName && audioSource.isPlaying)
            {
                return;
            }

            var clip = Resources.Load<AudioClip>($"Music/{trackName}");
            if (clip == null)
            {
                Debug.LogWarning($"BGM not found at Resources/Music/{trackName}");
                return;
            }

            currentTrack = trackName;
            audioSource.clip = clip;
            audioSource.Play();
        }
    }
}
