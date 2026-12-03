using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Elevator
{
    /// <summary>엘리베이터 목록에 표시할 층 하나의 식별자, 표시 이름, 씬 이름을 담는다.</summary>
    [Serializable]
    public sealed class FloorData
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private string sceneName;

        public string Id => id;
        public string DisplayName => displayName;
        public string SceneName => sceneName;
    }

    /// <summary>모든 층 정보를 목록 표시 순서대로 보관하는 설정 에셋이다.</summary>
    [CreateAssetMenu(fileName = "FloorDatabase", menuName = "Game/Elevator/Floor Database")]
    public sealed class FloorDatabase : ScriptableObject
    {
        [SerializeField] private List<FloorData> floors = new List<FloorData>();

        public IReadOnlyList<FloorData> Floors => floors;

        /// <summary>식별자로 층 정보를 찾는다.</summary>
        public bool TryGet(string id, out FloorData floor)
        {
            for (int i = 0; i < floors.Count; i++)
            {
                if (floors[i].Id == id)
                {
                    floor = floors[i];
                    return true;
                }
            }

            floor = null;
            return false;
        }
    }
}
