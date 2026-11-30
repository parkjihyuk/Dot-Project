using UnityEngine;

namespace Game.Cameras
{
    /// <summary>
    /// LateUpdate에서 대상을 부드럽게 추적하며 픽셀 정렬은 Pixel Perfect Camera에 맡긴다.
    /// </summary>
    public sealed class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector2 offset = new Vector2(0f, 1f);
        [SerializeField, Min(0f)] private float smoothTime = 0.12f;

        private Vector3 smoothedPosition;
        private Vector3 velocity;

        private void Start()
        {
            if (target == null)
            {
                Debug.LogWarning("CameraFollow2D: 추적 대상이 지정되지 않았습니다.", this);
                enabled = false;
                return;
            }

            smoothedPosition = GetGoalPosition();
            transform.position = smoothedPosition;
        }

        private void LateUpdate()
        {
            Vector3 goal = GetGoalPosition();

            if (smoothTime <= 0f)
            {
                smoothedPosition = goal;
                transform.position = goal;
                velocity = Vector3.zero;
                return;
            }

            smoothedPosition = Vector3.SmoothDamp(
                smoothedPosition,
                goal,
                ref velocity,
                smoothTime
            );

            transform.position = smoothedPosition;
        }

        private Vector3 GetGoalPosition()
        {
            return new Vector3(
                target.position.x + offset.x,
                target.position.y + offset.y,
                transform.position.z
            );
        }

        private void OnValidate()
        {
            smoothTime = Mathf.Max(0f, smoothTime);
        }
    }
}
