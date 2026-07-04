using UnityEngine;
using UnityEngine.InputSystem;

namespace RatGame.Prototype
{
    public sealed class PrototypePlayerController : MonoBehaviour
    {
        public LayerMask GroundMask;

        [SerializeField] private float moveSpeed = 7.2f;
        [SerializeField] private float acceleration = 42f;
        [SerializeField] private float jumpVelocity = 12f;
        [SerializeField] private float coyoteTime = 0.11f;
        [SerializeField] private float jumpBuffer = 0.12f;

        public SpriteRenderer VisualRenderer;

        private Rigidbody2D body;
        private BoxCollider2D boxCollider;
        private float moveInput;
        private float coyoteCounter;
        private float jumpBufferCounter;
        private bool grounded;

        public float VerticalVelocity => body != null ? body.linearVelocity.y : 0f;
        public float HorizontalVelocity => body != null ? body.linearVelocity.x : 0f;
        public bool IsGrounded => grounded;
        public float FacingDirection { get; private set; } = 1f;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            boxCollider = GetComponent<BoxCollider2D>();
        }

        private void Update()
        {
            ReadInput();
            var jumpPressed = WasJumpPressed();

            if (WasRestartPressed())
            {
                MarioPrototypeBootstrap.Instance?.RestartCurrentLevel();
                return;
            }

            if (WasMenuPressed())
            {
                PrototypeGameState.Instance?.ToggleGameMenu();
                return;
            }

            if (PrototypeGameState.Instance != null && (PrototypeGameState.Instance.IsComplete || PrototypeGameState.Instance.HasFailed || PrototypeGameState.Instance.IsGameMenuOpen || PrototypeGameState.Instance.IsUnlockingDoor))
            {
                moveInput = 0f;
                return;
            }

            if (Mathf.Abs(moveInput) > 0.01f || jumpPressed)
            {
                PrototypeGameState.Instance?.BeginTimer();
            }

            grounded = CheckGrounded();
            if (grounded)
            {
                coyoteCounter = coyoteTime;
            }
            else
            {
                coyoteCounter -= Time.deltaTime;
            }

            if (jumpPressed)
            {
                jumpBufferCounter = jumpBuffer;
            }
            else
            {
                jumpBufferCounter -= Time.deltaTime;
            }

            var fallDeathY = PrototypeGameState.Instance != null ? PrototypeGameState.Instance.FallDeathY : -8f;
            if (transform.position.y < fallDeathY)
            {
                Die(MarioPrototypeBootstrap.FailureReason.Fall);
            }
        }

        private void FixedUpdate()
        {
            var velocity = body.linearVelocity;
            velocity.x = Mathf.MoveTowards(velocity.x, moveInput * moveSpeed, acceleration * Time.fixedDeltaTime);

            if (jumpBufferCounter > 0f && coyoteCounter > 0f)
            {
                velocity.y = jumpVelocity;
                jumpBufferCounter = 0f;
                coyoteCounter = 0f;
            }

            body.linearVelocity = velocity;
        }

        public void Die(MarioPrototypeBootstrap.FailureReason reason)
        {
            PrototypeGameState.Instance?.FailLevel(reason);
        }

        public void BounceFromEnemy()
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpVelocity * 0.78f);
        }

        private void ReadInput()
        {
            moveInput = 0f;

            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                {
                    moveInput -= 1f;
                }

                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                {
                    moveInput += 1f;
                }
            }

            var gamepad = Gamepad.current;
            if (gamepad != null)
            {
                var stick = gamepad.leftStick.ReadValue().x;
                if (Mathf.Abs(stick) > 0.2f)
                {
                    moveInput = Mathf.Clamp(stick, -1f, 1f);
                }
            }

            if (Mathf.Abs(moveInput) > 0.01f)
            {
                FacingDirection = Mathf.Sign(moveInput);
                if (VisualRenderer != null)
                {
                    VisualRenderer.flipX = FacingDirection < 0f;
                }
            }
        }

        private bool WasJumpPressed()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame))
            {
                return true;
            }

            var gamepad = Gamepad.current;
            return gamepad != null && gamepad.buttonSouth.wasPressedThisFrame;
        }

        private bool WasRestartPressed()
        {
            var keyboard = Keyboard.current;
            return keyboard != null && keyboard.rKey.wasPressedThisFrame;
        }

        private bool WasMenuPressed()
        {
            var keyboard = Keyboard.current;
            return keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
        }

        private bool CheckGrounded()
        {
            var bounds = boxCollider.bounds;
            var origin = new Vector2(bounds.center.x, bounds.min.y - 0.03f);
            var size = new Vector2(bounds.size.x * 0.85f, 0.08f);
            return Physics2D.OverlapBox(origin, size, 0f, GroundMask) != null;
        }
    }
}
