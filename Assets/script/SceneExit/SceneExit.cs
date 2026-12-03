using Game.Player;
using UnityEngine;

namespace Game.SceneFlow
{
    /// <summary>플레이어가 닿으면 지정한 씬으로 이동시키는 트리거 오브젝트다.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class SceneExit : MonoBehaviour
    {
        // 도착 직후 겹친 트리거로 곧바로 되돌아가는 현상을 막는다.
        private const float IgnoreSecondsAfterLoad = 0.5f;

        [SerializeField] private string targetScene;
        [SerializeField] private string arrivalId;

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (Time.timeSinceLevelLoad < IgnoreSecondsAfterLoad || SceneLoader.IsLoading)
            {
                return;
            }

            PlayerControlLock player = other.GetComponentInParent<PlayerControlLock>();
            if (player == null)
            {
                return;
            }

            player.SetLocked(true);
            if (!SceneLoader.Load(targetScene, arrivalId))
            {
                player.SetLocked(false);
            }
        }
    }
}
