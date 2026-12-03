using UnityEngine;

namespace Game.Cameras
{
    /// <summary>카메라 화면이 지정한 콜라이더 영역 밖으로 나가지 않도록 위치를 제한한다.</summary>
    [RequireComponent(typeof(Camera))]
    [DefaultExecutionOrder(200)]
    public sealed class CameraBounds2D : MonoBehaviour
    {
        [SerializeField] private Collider2D bounds;

        private Camera cam;

        private void Awake()
        {
            cam = GetComponent<Camera>();
        }

        // 추적 스크립트와 Pixel Perfect Camera가 끝난 뒤 실행되도록 실행 순서를 늦춘다.
        private void LateUpdate()
        {
            if (bounds == null)
            {
                return;
            }

            Bounds area = bounds.bounds;
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;

            Vector3 position = transform.position;
            position.x = ClampAxis(position.x, area.min.x + halfWidth, area.max.x - halfWidth, area.center.x);
            position.y = ClampAxis(position.y, area.min.y + halfHeight, area.max.y - halfHeight, area.center.y);
            transform.position = position;
        }

        /// <summary>영역이 화면보다 좁으면 영역 중앙에 고정하고, 아니면 범위 안으로 제한한다.</summary>
        private static float ClampAxis(float value, float min, float max, float center)
        {
            return min > max ? center : Mathf.Clamp(value, min, max);
        }
    }
}
