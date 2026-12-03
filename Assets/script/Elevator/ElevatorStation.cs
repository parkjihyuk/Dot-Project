using System.Collections.Generic;
using Game.Common;
using Game.Player;
using Game.SceneFlow;
using UnityEngine;

namespace Game.Elevator
{
    /// <summary>한 층의 엘리베이터로, 첫 상호작용에서 활성화되고 이후에는 층 이동 메뉴를 연다.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class ElevatorStation : MonoBehaviour
    {
        private const string TitlePrefix = "엘리베이터";
        private const string ActivatedMessage = "비상 차단이 해제되었다";
        private const string NoDestinationMessage = "이동할 수 있는 층이 없다";
        private const float MessageSeconds = 2.7f;

        [SerializeField] private string floorId;
        [SerializeField] private FloorDatabase database;
        [SerializeField] private ElevatorMenuUI menu;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private bool activatedAtStart;
        [Tooltip("테스트용: 씬 시작 시 함께 활성화할 다른 층 id. 정식 빌드 전에는 비워둔다.")]
        [SerializeField] private string[] testUnlockFloorIds = new string[0];
        [SerializeField] private GameObject inactiveVisual;
        [SerializeField] private GameObject activeVisual;
        [SerializeField] private GameObject promptVisual;

        private readonly List<FloorData> destinations = new List<FloorData>();
        private PlayerControlLock player;
        private int insideCount;
        private bool busy;

        private bool IsActivated => ElevatorProgress.IsActivated(floorId);

        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void Awake()
        {
            if (menu == null)
            {
                menu = GetComponent<ElevatorMenuUI>();
            }

            if (string.IsNullOrEmpty(floorId) || database == null || menu == null)
            {
                Debug.LogError("ElevatorStation: floorId, database, menu 설정이 필요하다.", this);
                enabled = false;
                return;
            }

            if (activatedAtStart)
            {
                ElevatorProgress.Activate(floorId);
            }

            foreach (string testFloorId in testUnlockFloorIds)
            {
                ElevatorProgress.Activate(testFloorId);
            }

            PlacePlayerOnArrival();
            RefreshVisuals();
            SetPrompt(false);
        }

        private void Update()
        {
            if (player == null || busy || menu.IsOpen || !GameKeys.InteractPressed)
            {
                return;
            }

            if (IsActivated)
            {
                OpenMenu();
            }
            else
            {
                Activate();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerControlLock found = other.GetComponentInParent<PlayerControlLock>();
            if (found == null)
            {
                return;
            }

            player = found;
            insideCount++;
            SetPrompt(true);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerControlLock>() == null)
            {
                return;
            }

            insideCount = Mathf.Max(0, insideCount - 1);
            if (insideCount == 0)
            {
                player = null;
                SetPrompt(false);
            }
        }

        private void Activate()
        {
            ElevatorProgress.Activate(floorId);
            RefreshVisuals();
            menu.ShowMessage(ActivatedMessage, MessageSeconds);
        }

        private void OpenMenu()
        {
            destinations.Clear();
            foreach (FloorData floor in database.Floors)
            {
                if (floor.Id != floorId && ElevatorProgress.IsActivated(floor.Id))
                {
                    destinations.Add(floor);
                }
            }

            if (destinations.Count == 0)
            {
                Debug.Log($"ElevatorStation: 이동 가능한 층이 없다. 현재 층 [{floorId}], 활성화된 층 [{ElevatorProgress.Describe()}], 데이터베이스 [{database.name}] 항목 수 {database.Floors.Count}", this);
                menu.ShowMessage(NoDestinationMessage, MessageSeconds);
                return;
            }

            string title = database.TryGet(floorId, out FloorData current)
                ? $"{TitlePrefix}  {current.DisplayName}"
                : TitlePrefix;

            player.SetLocked(true);
            menu.Open(title, destinations, OnFloorSelected, OnMenuCancelled);
        }

        private void OnFloorSelected(FloorData floor)
        {
            busy = true;
            SetPrompt(false);

            if (!SceneLoader.Load(floor.SceneName, floor.Id))
            {
                busy = false;
                player.SetLocked(false);
            }
        }

        private void OnMenuCancelled()
        {
            player.SetLocked(false);
        }

        /// <summary>이 씬이 엘리베이터로 도착한 씬이면 플레이어와 카메라를 이 층의 출구 위치로 옮긴다.</summary>
        private void PlacePlayerOnArrival()
        {
            if (SceneLoader.TryConsumeArrival(floorId))
            {
                ArrivalPlacer.Place((spawnPoint != null ? spawnPoint : transform).position);
            }
        }

        private void RefreshVisuals()
        {
            bool active = IsActivated;
            if (inactiveVisual != null) inactiveVisual.SetActive(!active);
            if (activeVisual != null) activeVisual.SetActive(active);
        }

        private void SetPrompt(bool visible)
        {
            if (promptVisual != null) promptVisual.SetActive(visible);
        }
    }
}
