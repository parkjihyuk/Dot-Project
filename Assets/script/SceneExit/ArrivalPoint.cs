using UnityEngine;

namespace Game.SceneFlow
{
    /// <summary>다른 씬에서 이 id로 이동해 왔을 때 플레이어가 나타날 위치를 표시한다.</summary>
    public sealed class ArrivalPoint : MonoBehaviour
    {
        [SerializeField] private string arrivalId;

        private void Awake()
        {
            if (SceneLoader.TryConsumeArrival(arrivalId))
            {
                ArrivalPlacer.Place(transform.position);
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, 0.3f);
        }
    }
}
