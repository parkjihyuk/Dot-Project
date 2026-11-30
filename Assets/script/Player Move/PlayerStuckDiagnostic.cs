using System.Text;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// 이동 입력이 있는데 캐릭터가 멈춰 있으면 접촉 중인 콜라이더 정보를 한 번 로그로 남기는 임시 진단 모듈이다.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(PlayerInputReader), typeof(GroundChecker))]
    public sealed class PlayerStuckDiagnostic : MonoBehaviour
    {
        private const float InputThreshold = 0.01f;
        private const float MinStepDistance = 0.001f;
        private const float StuckSeconds = 0.2f;
        private const int MaxContacts = 8;

        private readonly ContactPoint2D[] contacts = new ContactPoint2D[MaxContacts];

        private Rigidbody2D body;
        private PlayerInputReader input;
        private GroundChecker groundChecker;
        private float lastPositionX;
        private float stuckTimer;
        private bool reported;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            input = GetComponent<PlayerInputReader>();
            groundChecker = GetComponent<GroundChecker>();
        }

        private void Start()
        {
            lastPositionX = body.position.x;
        }

        // 위치 변화량으로 정지를 판정해 다른 스크립트의 실행 순서와 무관하게 동작한다.
        private void FixedUpdate()
        {
            float movedX = Mathf.Abs(body.position.x - lastPositionX);
            lastPositionX = body.position.x;

            bool blocked = Mathf.Abs(input.MoveX) > InputThreshold && movedX < MinStepDistance;

            if (!blocked)
            {
                stuckTimer = 0f;
                reported = false;
                return;
            }

            stuckTimer += Time.fixedDeltaTime;

            if (stuckTimer < StuckSeconds || reported)
                return;

            reported = true;
            Report();
        }

        // 정지 순간의 입력, 속도, 접지 여부와 접촉 중인 콜라이더 목록을 로그로 출력한다.
        private void Report()
        {
            int count = body.GetContacts(contacts);
            StringBuilder builder = new StringBuilder();

            builder.AppendLine(
                $"[Stuck] moveX={input.MoveX} grounded={groundChecker.IsGrounded} " +
                $"velocity={body.linearVelocity} position={body.position} contacts={count}");

            for (int i = 0; i < count; i++)
            {
                ContactPoint2D contact = contacts[i];
                builder.AppendLine(
                    $"  [{i}] collider={contact.collider.name}({contact.collider.GetType().Name}) " +
                    $"other={contact.otherCollider.name}({contact.otherCollider.GetType().Name}) " +
                    $"normal={contact.normal} point={contact.point} separation={contact.separation}");
            }

            Debug.Log(builder.ToString(), this);
        }
    }
}
