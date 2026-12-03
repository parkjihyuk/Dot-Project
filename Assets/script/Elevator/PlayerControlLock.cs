using UnityEngine;

namespace Game.Player
{
    /// <summary>메뉴나 연출 중 플레이어의 입력과 이동을 잠그고 푼다.</summary>
    [RequireComponent(typeof(PlayerMotor))]
    public sealed class PlayerControlLock : MonoBehaviour
    {
        private Behaviour[] targets;
        private Rigidbody2D body;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            targets = new Behaviour[]
            {
                GetComponentInChildren<PlayerInputReader>(),
                GetComponent<PlayerMotor>()
            };
        }

        /// <summary>true면 속도를 0으로 만들고 입력과 이동 컴포넌트를 끈다.</summary>
        public void SetLocked(bool locked)
        {
            if (locked && body != null)
            {
                body.linearVelocity = Vector2.zero;
            }

            foreach (Behaviour target in targets)
            {
                if (target != null)
                {
                    target.enabled = !locked;
                }
            }
        }
    }
}
