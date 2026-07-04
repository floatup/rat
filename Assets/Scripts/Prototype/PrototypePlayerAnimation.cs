using UnityEngine;

namespace RatGame.Prototype
{
    public sealed class PrototypePlayerAnimation : MonoBehaviour
    {
        public PrototypePlayerController Controller;
        public SpriteRenderer Renderer;
        public float WalkFramesPerSecond = 9f;

        private float walkTime;

        private void Start()
        {
            ShowSprite(PrototypeCharacterSpriteLibrary.Idle);
        }

        private void Update()
        {
            if (Controller == null || Renderer == null)
            {
                return;
            }

            if (!Controller.IsGrounded)
            {
                walkTime = 0f;
                ShowSprite(PrototypeCharacterSpriteLibrary.Jump);
                return;
            }

            var walkFrames = PrototypeCharacterSpriteLibrary.Walk;
            if (Mathf.Abs(Controller.HorizontalVelocity) > 0.12f && walkFrames.Length > 0)
            {
                walkTime += Time.deltaTime * WalkFramesPerSecond;
                ShowSprite(walkFrames[Mathf.FloorToInt(walkTime) % walkFrames.Length]);
                return;
            }

            walkTime = 0f;
            ShowSprite(PrototypeCharacterSpriteLibrary.Idle);
        }

        private void ShowSprite(Sprite sprite)
        {
            if (Renderer != null && sprite != null)
            {
                Renderer.sprite = sprite;
            }
        }
    }

    public static class PrototypeCharacterSpriteLibrary
    {
        private static Sprite idle;
        private static Sprite jump;
        private static Sprite[] walk;

        public static Sprite Idle => idle != null ? idle : idle = Resources.Load<Sprite>("Character/Idle");
        public static Sprite Jump => jump != null ? jump : jump = Resources.Load<Sprite>("Character/Jump");

        public static Sprite[] Walk
        {
            get
            {
                if (walk != null)
                {
                    return walk;
                }

                walk = new[]
                {
                    Resources.Load<Sprite>("Character/Walk01"),
                    Resources.Load<Sprite>("Character/Walk02"),
                    Resources.Load<Sprite>("Character/Walk03"),
                    Resources.Load<Sprite>("Character/Walk04"),
                    Resources.Load<Sprite>("Character/Walk05")
                };
                return walk;
            }
        }
    }
}
