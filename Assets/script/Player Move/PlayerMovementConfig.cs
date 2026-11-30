using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// 플레이어 이동과 점프의 조정값을 ScriptableObject로 관리한다.
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerMovementConfig", menuName = "Game/Player/Movement Config")]
    public sealed class PlayerMovementConfig : ScriptableObject
    {
        [Header("Horizontal")]
        [SerializeField, Min(0f)] private float moveSpeed = 6f;
        [SerializeField, Min(0f)] private float groundAcceleration = 90f;
        [SerializeField, Min(0f)] private float groundDeceleration = 110f;
        [SerializeField, Min(0f)] private float airAcceleration = 60f;

        [Header("Jump")]
        [SerializeField, Min(0.01f)] private float jumpHeight = 0.38f;
        [SerializeField, Min(0.05f)] private float timeToApex = 2.8f;
        [SerializeField, Min(0f)] private float jumpCooldown = 0.02f;
        [SerializeField, Min(0.01f)] private float fallGravityMultiplier = 1.5f;
        [SerializeField, Min(0.01f)] private float jumpCutMultiplier = 2.5f;
        [SerializeField, Min(0.1f)] private float maxFallSpeed = 10f;
        [SerializeField, Min(0f)] private float coyoteTime = 0.08f;
        [SerializeField, Min(0f)] private float jumpBufferTime = 0.08f;

        public float MoveSpeed => moveSpeed;
        public float GroundAcceleration => groundAcceleration;
        public float GroundDeceleration => groundDeceleration;
        public float AirAcceleration => airAcceleration;
        public float JumpCooldown => jumpCooldown;
        public float FallGravityMultiplier => fallGravityMultiplier;
        public float JumpCutMultiplier => jumpCutMultiplier;
        public float MaxFallSpeed => maxFallSpeed;
        public float CoyoteTime => coyoteTime;
        public float JumpBufferTime => jumpBufferTime;

        public float Gravity => 2f * jumpHeight / (timeToApex * timeToApex);
        public float JumpVelocity => 2f * jumpHeight / timeToApex;

        private void OnValidate()
        {
            moveSpeed = Mathf.Max(0f, moveSpeed);
            groundAcceleration = Mathf.Max(0f, groundAcceleration);
            groundDeceleration = Mathf.Max(0f, groundDeceleration);
            airAcceleration = Mathf.Max(0f, airAcceleration);

            jumpHeight = Mathf.Max(0.01f, jumpHeight);
            timeToApex = Mathf.Max(0.05f, timeToApex);
            jumpCooldown = Mathf.Max(0f, jumpCooldown);
            fallGravityMultiplier = Mathf.Max(0.01f, fallGravityMultiplier);
            jumpCutMultiplier = Mathf.Max(0.01f, jumpCutMultiplier);
            maxFallSpeed = Mathf.Max(0.1f, maxFallSpeed);
            coyoteTime = Mathf.Max(0f, coyoteTime);
            jumpBufferTime = Mathf.Max(0f, jumpBufferTime);
        }
    }
}