using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// 플레이어 콜라이더를 아래로 캐스팅해 바닥 접촉 여부를 검사한다.
    /// </summary>
    [RequireComponent(typeof(Collider2D), typeof(Rigidbody2D))]
    public sealed class GroundChecker : MonoBehaviour
    {
        [SerializeField] private LayerMask groundMask;
        [SerializeField, Min(0.001f)] private float checkDistance = 0.08f;
        [SerializeField, Range(0f, 1f)] private float minimumGroundNormalY = 0.5f;

        private Collider2D bodyCollider;
        private ContactFilter2D contactFilter;
        private readonly RaycastHit2D[] hitBuffer = new RaycastHit2D[8];

        public bool IsGrounded { get; private set; }

        private void Awake()
        {
            bodyCollider = GetComponent<Collider2D>();
            contactFilter = new ContactFilter2D();
            contactFilter.SetLayerMask(groundMask);
            contactFilter.useTriggers = false;

            if (groundMask.value == 0)
            {
                Debug.LogError("GroundChecker: Ground Mask가 비어 있습니다.", this);
            }
        }

        public bool Refresh()
        {
            if (bodyCollider == null || groundMask.value == 0)
            {
                IsGrounded = false;
                return false;
            }

            int hitCount = bodyCollider.Cast(
                Vector2.down,
                contactFilter,
                hitBuffer,
                checkDistance,
                true
            );

            IsGrounded = false;

            for (int i = 0; i < hitCount; i++)
            {
                if (hitBuffer[i].normal.y >= minimumGroundNormalY)
                {
                    IsGrounded = true;
                    break;
                }
            }

            return IsGrounded;
        }

        private void OnDrawGizmosSelected()
        {
            Collider2D source = bodyCollider != null
                ? bodyCollider
                : GetComponent<Collider2D>();

            if (source == null)
                return;

            Bounds bounds = source.bounds;
            Vector3 center = new Vector3(
                bounds.center.x,
                bounds.min.y - checkDistance * 0.5f,
                bounds.center.z
            );

            Gizmos.color = IsGrounded ? Color.green : Color.red;
            Gizmos.DrawWireCube(
                center,
                new Vector3(bounds.size.x, checkDistance, 0.01f)
            );
        }

        private void OnValidate()
        {
            checkDistance = Mathf.Max(0.001f, checkDistance);
        }
    }
}
