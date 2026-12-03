using UnityEngine;

namespace Game.SceneFlow
{
    /// <summary>페이드를 거친 씬 이동을 요청하고 도착 지점 식별자를 다음 씬에 전달한다.</summary>
    public static class SceneLoader
    {
        public static bool IsLoading { get; internal set; }
        public static string PendingArrivalId { get; internal set; }

        /// <summary>씬 이동을 시작하고, 이미 이동 중이거나 씬이 빌드에 없으면 false를 반환한다.</summary>
        public static bool Load(string sceneName, string arrivalId)
        {
            if (IsLoading)
            {
                return false;
            }

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"SceneLoader: 빌드 목록에 없는 씬이다 - {sceneName}");
                return false;
            }

            IsLoading = true;
            PendingArrivalId = arrivalId;
            SceneTransitionRunner.Instance.Begin(sceneName);
            return true;
        }

        /// <summary>대기 중인 도착 식별자가 일치하면 소비하고 true를 반환한다.</summary>
        public static bool TryConsumeArrival(string arrivalId)
        {
            if (string.IsNullOrEmpty(PendingArrivalId) || PendingArrivalId != arrivalId)
            {
                return false;
            }

            PendingArrivalId = null;
            return true;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            IsLoading = false;
            PendingArrivalId = null;
        }
    }
}
