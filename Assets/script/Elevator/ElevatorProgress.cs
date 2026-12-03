using System.Collections.Generic;
using UnityEngine;

namespace Game.Elevator
{
    /// <summary>활성화된 엘리베이터 층 목록을 씬 이동과 무관하게 유지한다.</summary>
    public static class ElevatorProgress
    {
        private static readonly HashSet<string> Activated = new HashSet<string>();

        public static bool IsActivated(string floorId) => Activated.Contains(floorId);

        /// <summary>층을 활성화하고 새로 활성화됐으면 true를 반환한다.</summary>
        public static bool Activate(string floorId) => Activated.Add(floorId);

        public static void Clear() => Activated.Clear();

        /// <summary>활성화된 층 id를 쉼표로 이어 로그 출력용 문자열로 만든다.</summary>
        public static string Describe() => string.Join(", ", Activated);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay() => Activated.Clear();
    }
}
