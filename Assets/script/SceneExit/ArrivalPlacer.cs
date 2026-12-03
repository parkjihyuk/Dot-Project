using Game.Player;
using UnityEngine;

namespace Game.SceneFlow
{
    /// <summary>도착한 씬에서 플레이어와 카메라를 지정한 위치로 옮기는 공용 처리다.</summary>
    public static class ArrivalPlacer
    {
        /// <summary>플레이어와 메인 카메라를 position으로 즉시 옮기고 플레이어 속도를 0으로 만든다.</summary>
        public static void Place(Vector3 position)
        {
            PlayerControlLock player = Object.FindFirstObjectByType<PlayerControlLock>();
            if (player == null)
            {
                Debug.LogError("ArrivalPlacer: 씬에 PlayerControlLock이 붙은 플레이어가 없다.");
                return;
            }

            player.transform.position = new Vector3(position.x, position.y, player.transform.position.z);

            if (player.TryGetComponent(out Rigidbody2D body))
            {
                body.position = position;
                body.linearVelocity = Vector2.zero;
            }

            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                mainCamera.transform.position = new Vector3(position.x, position.y, mainCamera.transform.position.z);
            }
        }
    }
}
