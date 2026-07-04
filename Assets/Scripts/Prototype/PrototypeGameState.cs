using UnityEngine;

namespace RatGame.Prototype
{
    public sealed class PrototypeGameState : MonoBehaviour
    {
        public static PrototypeGameState Instance { get; private set; }

        public Vector2 SpawnPoint { get; set; }
        public bool IsComplete { get; private set; }
        public bool HasFailed { get; private set; }
        public int CurrentLevel { get; set; } = 1;
        public bool HasKey { get; private set; }
        public bool IsUnlockingDoor { get; private set; }
        public float TimeLimit { get; private set; }
        public float TimeRemaining { get; private set; }
        public float FallDeathY { get; set; } = -8f;
        public bool HasTimerStarted { get; private set; }
        public bool IsGameMenuOpen { get; private set; }
        public bool IsDoorHintVisible => Time.unscaledTime < doorHintUntil;
        public string DoorHintMessage { get; private set; } = "门被封印了，先找到宝石！";
        public int RequiredTimeBallCount { get; set; }
        public int CollectedTimeBallCount { get; private set; }
        public string FailureMessage { get; private set; } = "你失败了";
        public PrototypeCarriedKey CarriedKey { get; private set; }
        public Transform PlayerTransform => player != null ? player.transform : null;

        private PrototypePlayerController player;
        private float doorHintUntil;

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            if (!HasTimerStarted || IsComplete || HasFailed || IsGameMenuOpen || IsUnlockingDoor)
            {
                return;
            }

            TimeRemaining = Mathf.Max(0f, TimeRemaining - Time.deltaTime);
            if (TimeRemaining <= 0f)
            {
                FailLevel(MarioPrototypeBootstrap.FailureReason.TimeUp);
            }
        }

        private void OnGUI()
        {
            PrototypeHudUI.Draw(this);
        }

        public void RegisterPlayer(PrototypePlayerController controller)
        {
            player = controller;
        }

        public void CollectKey()
        {
            if (IsComplete || HasFailed)
            {
                return;
            }

            HasKey = true;
            doorHintUntil = 0f;
        }

        public void RegisterCarriedKey(PrototypeCarriedKey carriedKey)
        {
            CarriedKey = carriedKey;
        }

        public void CollectTimeBall(float seconds)
        {
            if (seconds > 0f)
            {
                CollectedTimeBallCount++;
            }

            AddTime(seconds);
        }

        public bool TryBeginDoorUnlock()
        {
            if (HasFailed || IsComplete || IsUnlockingDoor)
            {
                return false;
            }

            if (!HasKey)
            {
                DoorHintMessage = "门被封印了，先找到宝石！";
                doorHintUntil = Time.unscaledTime + 2f;
                return false;
            }

            if (CollectedTimeBallCount < RequiredTimeBallCount)
            {
                DoorHintMessage = "封印尚存，必须收集全部加时球！";
                doorHintUntil = Time.unscaledTime + 2f;
                return false;
            }

            IsUnlockingDoor = true;
            IsGameMenuOpen = false;

            if (player != null)
            {
                var body = player.GetComponent<Rigidbody2D>();
                if (body != null)
                {
                    body.linearVelocity = Vector2.zero;
                }
            }

            return true;
        }

        public void FinishDoorUnlock()
        {
            if (!IsUnlockingDoor)
            {
                return;
            }

            IsUnlockingDoor = false;
            CompleteLevel();
        }

        public void StartTimer(float seconds)
        {
            TimeLimit = Mathf.Max(0.1f, seconds);
            TimeRemaining = TimeLimit;
            HasTimerStarted = false;
        }

        public void BeginTimer()
        {
            if (!HasTimerStarted && !IsComplete && !HasFailed && !IsGameMenuOpen && !IsUnlockingDoor)
            {
                HasTimerStarted = true;
            }
        }

        public void AddTime(float seconds)
        {
            if (IsComplete || HasFailed)
            {
                return;
            }

            TimeRemaining = Mathf.Max(0f, TimeRemaining + seconds);
            if (TimeRemaining <= 0f)
            {
                FailLevel(MarioPrototypeBootstrap.FailureReason.TimeUp);
            }
        }

        public void CompleteLevel()
        {
            if (HasFailed)
            {
                return;
            }

            PrototypeLevelProgress.MarkCompleted(CurrentLevel);
            IsComplete = true;
            IsUnlockingDoor = false;
            IsGameMenuOpen = false;
        }

        public void ToggleGameMenu()
        {
            if (IsComplete || HasFailed || IsUnlockingDoor)
            {
                return;
            }

            IsGameMenuOpen = !IsGameMenuOpen;
        }

        public void CloseGameMenu()
        {
            IsGameMenuOpen = false;
        }

        public void FailLevel(MarioPrototypeBootstrap.FailureReason reason)
        {
            HasFailed = true;
            IsGameMenuOpen = false;
            FailureMessage = GetFailureMessage(reason);

            if (player == null)
            {
                return;
            }

            var body = player.GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
            }
        }

        private static string GetFailureMessage(MarioPrototypeBootstrap.FailureReason reason)
        {
            return reason switch
            {
                MarioPrototypeBootstrap.FailureReason.TimeUp => "时间耗尽",
                MarioPrototypeBootstrap.FailureReason.Spike => "触碰陷阱",
                MarioPrototypeBootstrap.FailureReason.Enemy => "挑战失败",
                MarioPrototypeBootstrap.FailureReason.Fall => "坠落深渊",
                _ => "你失败了"
            };
        }
    }
}
