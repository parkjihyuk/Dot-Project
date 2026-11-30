using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// 고정 물리 업데이트에서 수평 이동, 중력, 점프와 코요테 타임을 처리한다.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(PlayerInputReader), typeof(GroundChecker))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        private const float InputDeadZone = 0.01f;
        private const float GroundedVelocityLimit = 0.15f;

        [SerializeField] private PlayerMovementConfig config;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private bool defaultFacingRight = true;

        private Rigidbody2D body;
        private PlayerInputReader input;
        private GroundChecker groundChecker;
        private PhysicsMaterial2D noFrictionMaterial;
        private float lastGroundedTime = float.NegativeInfinity;
        private float lastJumpTime = float.NegativeInfinity;

        public int FacingDirection { get; private set; } = 1;
        public Vector2 Velocity => body != null ? body.linearVelocity : Vector2.zero;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            input = GetComponent<PlayerInputReader>();
            groundChecker = GetComponent<GroundChecker>();

            if (spriteRenderer == null)
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();

            if (config == null)
            {
                Debug.LogError("PlayerMotor: PlayerMovementConfig가 지정되지 않았습니다.", this);
                enabled = false;
                return;
            }

            if (body.bodyType != RigidbodyType2D.Dynamic)
            {
                Debug.LogError("PlayerMotor: Rigidbody2D의 Body Type은 Dynamic이어야 합니다.", this);
                enabled = false;
                return;
            }

            ConfigureBody();
            ApplyFacingVisual();
        }

        private void OnDestroy()
        {
            if (noFrictionMaterial != null)
            {
                Destroy(noFrictionMaterial);
                noFrictionMaterial = null;
            }
        }

        private void ConfigureBody()
        {
            body.gravityScale = 0f;
            body.linearDamping = 0f;
            body.constraints |= RigidbodyConstraints2D.FreezeRotation;
            body.interpolation = RigidbodyInterpolation2D.None;
            body.collisionDetectionMode = CollisionDetectionMode2D.Discrete;

            noFrictionMaterial = new PhysicsMaterial2D("PlayerNoFriction")
            {
                friction = 0f,
                bounciness = 0f
            };
            body.sharedMaterial = noFrictionMaterial;
        }

        private void FixedUpdate()
        {
            Vector2 velocity = body.linearVelocity;
            bool grounded = groundChecker.Refresh();

            if (grounded && velocity.y <= GroundedVelocityLimit)
                lastGroundedTime = Time.time;

            velocity.x = ApplyHorizontal(velocity.x, grounded);
            velocity.y = ApplyGravity(velocity.y, grounded);
            velocity.y = ApplyJump(velocity.y);
            body.linearVelocity = velocity;

            UpdateFacing();
        }

        private float ApplyHorizontal(float currentVelocity, bool grounded)
        {
            float targetVelocity = input.MoveX * config.MoveSpeed;
            float acceleration = grounded
                ? (Mathf.Abs(targetVelocity) > InputDeadZone
                    ? config.GroundAcceleration
                    : config.GroundDeceleration)
                : config.AirAcceleration;

            return Mathf.MoveTowards(currentVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
        }

        private float ApplyGravity(float currentVelocity, bool grounded)
        {
            if (grounded && currentVelocity <= 0f)
                return 0f;

            float gravity = config.Gravity;
            if (currentVelocity < 0f)
                gravity *= config.FallGravityMultiplier;
            else if (currentVelocity > 0f && !input.JumpHeld)
                gravity *= config.JumpCutMultiplier;

            return Mathf.Max(currentVelocity - gravity * Time.fixedDeltaTime, -config.MaxFallSpeed);
        }

        private float ApplyJump(float currentVelocity)
        {
            bool hasBufferedJump = Time.time - input.LastJumpPressTime <= config.JumpBufferTime;
            bool canCoyoteJump = Time.time - lastGroundedTime <= config.CoyoteTime;
            bool cooldownReady = Time.time - lastJumpTime >= config.JumpCooldown;

            if (!hasBufferedJump || !canCoyoteJump || !cooldownReady)
                return currentVelocity;

            input.ConsumeJump();
            lastGroundedTime = float.NegativeInfinity;
            lastJumpTime = Time.time;
            return config.JumpVelocity;
        }

        private void UpdateFacing()
        {
            if (input.MoveX > InputDeadZone)
                FacingDirection = 1;
            else if (input.MoveX < -InputDeadZone)
                FacingDirection = -1;

            ApplyFacingVisual();
        }

        private void ApplyFacingVisual()
        {
            if (spriteRenderer == null)
                return;

            bool faceRight = FacingDirection > 0;
            spriteRenderer.flipX = defaultFacingRight ? !faceRight : faceRight;
        }
    }
}