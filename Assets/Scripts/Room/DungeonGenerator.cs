using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Adbagture.Common;
using Adbagture.Player;
using Adbagture.Room.Generation;
using Adbagture.UI;

namespace Adbagture.Room
{
    // RoomGraphGenerator가 만든 추상 그래프를 실제 씬 프리팹(방/문)으로 배치하는 역할.
    public class DungeonGenerator : Singleton<DungeonGenerator>
    {
        [SerializeField] private RoomGenerationSettings _settings = new RoomGenerationSettings();
        [SerializeField] private RoomShapePrefabSet _startRoomPrefabs;
        [SerializeField] private RoomShapePrefabSet _normalRoomPrefabs;
        [SerializeField, Tooltip("1층 보스방 프리팹")] private RoomController _floor1BossRoomPrefab;
        [SerializeField, Tooltip("2층 보스방 프리팹")] private RoomController _floor2BossRoomPrefab;
        [SerializeField, Tooltip("3층 보스방 프리팹")] private RoomController _floor3BossRoomPrefab;
        [SerializeField, Tooltip("4층(마지막 층) 보스방 프리팹 - 아주 큰 고정 보스방. 이 층은 절차적 생성 대신 시작 방 + 이 보스방만 고정 스폰됨")]
        private RoomController _floor4BossRoomPrefab;
        [SerializeField] private RoomController _tentRoomPrefab;
        [SerializeField] private Door _doorPrefab;
        [SerializeField] private PlayerController _player;
        [SerializeField] private GameObject _loadingScreen;
        [SerializeField] private float _minLoadingDuration = 1f;
        [SerializeField, Tooltip("보스를 해치우고 계단으로 나가면 게임 클리어 처리되는 마지막 층 번호(=4층, 시작 방+보스방만 고정 스폰되는 층)")]
        private int _totalFloors = 4;
        [SerializeField, Tooltip("게임 클리어/게임 오버 공용 결과 패널 - 텍스트만 바꿔서 재사용")]
        private GameResultPanelUI _resultPanel;
        [SerializeField] private PlayerHealth _playerHealth;

        // 게임 시작 시 1층부터 시작. Staircase가 GenerateNextDungeon()을 호출할 때마다 1씩 증가.
        public int CurrentFloor { get; private set; } = 1;
        public int TotalFloors => _totalFloors;

        private void Start()
        {
            StartCoroutine(GenerateWithLoadingScreen());
        }

        private void OnEnable()
        {
            if (_playerHealth != null)
            {
                _playerHealth.OnDied += HandlePlayerDied;
            }
        }

        private void OnDisable()
        {
            if (_playerHealth != null)
            {
                _playerHealth.OnDied -= HandlePlayerDied;
            }
        }

        // 계단 등 외부 트리거가 다음 던전으로 넘어갈 때 호출하는 공개 진입점.
        // 이미 마지막 층(_totalFloors)이면 다음 던전을 생성하는 대신 게임 클리어 처리로 대체함.
        // [ContextMenu]로도 노출해 플레이 모드에서 계단을 직접 밟지 않고도 층 전환을 바로 테스트할 수 있음
        // (Generate Dungeon과 동일한 관례 - 인스펙터에서 컴포넌트 우클릭/톱니바퀴 메뉴로 호출).
        [ContextMenu("Next Floor (Test)")]
        public void GenerateNextDungeon()
        {
            if (CurrentFloor >= _totalFloors)
            {
                TriggerGameClear();
                return;
            }

            CurrentFloor++;
            StartCoroutine(GenerateWithLoadingScreen());
        }

        private void TriggerGameClear()
        {
            if (_resultPanel != null)
            {
                _resultPanel.Show("GAME CLEAR");
            }
        }

        private void HandlePlayerDied()
        {
            if (_resultPanel != null)
            {
                _resultPanel.Show("GAME OVER");
            }
        }

        // Generate()가 코루틴 없이 한 프레임 안에 즉시 끝나기 때문에, 로딩화면을 켜고 같은 프레임에
        // 바로 꺼버리면 화면에 한 번도 표시되지 않고 사라짐. 그걸 막기 위해 최소 노출 시간을 보장함.
        private IEnumerator GenerateWithLoadingScreen()
        {
            if (_loadingScreen != null)
            {
                _loadingScreen.SetActive(true);
            }

            float startTime = Time.time;
            Generate();
            float remaining = _minLoadingDuration - (Time.time - startTime);

            if (remaining > 0f)
            {
                yield return new WaitForSeconds(remaining);
            }

            if (_loadingScreen != null)
            {
                _loadingScreen.SetActive(false);
            }
        }

        [ContextMenu("Generate Dungeon")]
        public void Generate()
        {
            ClearExistingDungeon();

            // 마지막 층(_totalFloors, 기본 4층)은 절차적 그래프 생성 대신 시작 방 + 아주 큰 보스방 하나만
            // 고정 배치한다(잡몹 방/텐트 없이 곧장 최종 보스로 진입하는 구조).
            Dictionary<Vector2Int, RoomNode> graph = CurrentFloor >= _totalFloors
                ? BuildFinalFloorGraph()
                : RoomGraphGenerator.Generate(_settings);
            Dictionary<Vector2Int, RoomController> rooms = new Dictionary<Vector2Int, RoomController>();
            Dictionary<Vector2Int, List<Door>> doorsByRoom = new Dictionary<Vector2Int, List<Door>>();
            Vector2Int startRoomPosition = Vector2Int.zero;
            // 마지막 층(4층)은 시작 방 문이 항상 북쪽, 보스 방 문이 항상 남쪽으로 고정된 프리팹을 그대로
            // 쓰므로(BuildFinalFloorGraph 참고) 회전 보정이 필요 없음 - 절차적 생성처럼 연결 방향에 맞춰
            // 프리팹을 돌리는 대신 항상 원본 방향(회전 0) 그대로 배치한다.
            bool isFinalFloor = CurrentFloor >= _totalFloors;

            foreach (KeyValuePair<Vector2Int, RoomNode> entry in graph)
            {
                if (entry.Value.Type == RoomType.Start)
                {
                    startRoomPosition = entry.Key;
                }

                if (!RoomShapeUtility.TryClassify(entry.Value.Connections, out RoomShape shape, out int rotationDegrees))
                {
                    throw new InvalidOperationException($"({entry.Key.x}, {entry.Key.y}) 방의 연결 패턴을 알려진 룸 셰이프로 분류할 수 없습니다.");
                }

                if (isFinalFloor)
                {
                    rotationDegrees = 0;
                }

                RoomController prefab = GetPrefab(entry.Value.Type, shape);
                Vector3 worldPosition = new Vector3(entry.Key.x * _settings.RoomSpacing, entry.Key.y * _settings.RoomSpacing, 0f);
                Quaternion rotation = Quaternion.Euler(0f, 0f, rotationDegrees);
                RoomController room = Instantiate(prefab, worldPosition, rotation, transform);

                // 바닥 타일은 방향성이 없어 방이 회전해도 화면상으로는 항상 정방향으로 보여야 하므로,
                // 방 회전과 반대로 되돌려 월드 회전을 0으로 고정한다. 문 위치가 걸린 벽 타일맵은 대상이 아니라
                // 방과 함께 그대로 회전해 실제 연결 방향과 일치하는 상태를 유지한다.
                if (room.FloorVisual != null)
                {
                    room.FloorVisual.rotation = Quaternion.identity;
                }

                // 계단도 바닥 타일과 동일하게 방향성 없는 아트라, 방이 회전해도 항상 정방향으로 보이도록
                // 회전만 되돌림(위치는 방의 자식이라 회전 배치된 자리에 그대로 유지됨).
                if (room.Stairs != null)
                {
                    room.Stairs.transform.rotation = Quaternion.identity;
                }

                rooms[entry.Key] = room;
                doorsByRoom[entry.Key] = new List<Door>();
            }

            // 인접한 두 방이 문 하나를 공유하므로, 같은 연결을 두 번 처리하지 않도록 엣지 단위로 중복 제거
            HashSet<(Vector2Int, Vector2Int)> processedEdges = new HashSet<(Vector2Int, Vector2Int)>();

            foreach (KeyValuePair<Vector2Int, RoomNode> entry in graph)
            {
                foreach (Direction direction in entry.Value.Connections)
                {
                    Vector2Int neighborPosition = entry.Key + direction.ToVector2Int();
                    (Vector2Int, Vector2Int) edgeKey = MakeEdgeKey(entry.Key, neighborPosition);

                    if (!processedEdges.Add(edgeKey))
                    {
                        continue;
                    }

                    Vector3 midpoint = Vector3.Lerp(
                        rooms[entry.Key].transform.position,
                        rooms[neighborPosition].transform.position,
                        0.5f);

                    bool isHorizontalConnection = direction == Direction.East || direction == Direction.West;
                    Quaternion rotation = isHorizontalConnection ? Quaternion.Euler(0f, 0f, 90f) : Quaternion.identity;

                    Door door = Instantiate(_doorPrefab, midpoint, rotation, transform);
                    doorsByRoom[entry.Key].Add(door);
                    doorsByRoom[neighborPosition].Add(door);
                }
            }

            foreach (KeyValuePair<Vector2Int, RoomController> entry in rooms)
            {
                entry.Value.Initialize(doorsByRoom[entry.Key].ToArray());
            }

            if (_player != null)
            {
                _player.Teleport(rooms[startRoomPosition].transform.position);
            }
        }

        // 이전 던전의 방/문(자신의 자식)과, 자식으로 묶이지 않고 씬 루트에 스폰되는 몬스터/아이템 드롭까지
        // 정리해야 다음 층에 이전 층에서 안 들어간 방의 몬스터/아이템이 남아있지 않음.
        private void ClearExistingDungeon()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Destroy(transform.GetChild(i).gameObject);
            }

            foreach (Adbagture.Enemy.Enemy enemy in FindObjectsByType<Adbagture.Enemy.Enemy>(FindObjectsSortMode.None))
            {
                Destroy(enemy.gameObject);
            }

            foreach (Adbagture.Item.ItemPickup itemPickup in FindObjectsByType<Adbagture.Item.ItemPickup>(FindObjectsSortMode.None))
            {
                Destroy(itemPickup.gameObject);
            }
        }

        // 시작 방 하나(North로 보스방과 연결)와 보스방 하나(South로 시작 방과 연결)만 있는 고정 그래프.
        // RoomGraphGenerator의 절차적 생성을 거치지 않으므로 _settings(TargetRoomCount 등)는 무시된다.
        private Dictionary<Vector2Int, RoomNode> BuildFinalFloorGraph()
        {
            Vector2Int startPosition = Vector2Int.zero;
            Vector2Int bossPosition = startPosition + Direction.North.ToVector2Int();

            RoomNode startNode = new RoomNode(startPosition, RoomType.Start);
            RoomNode bossNode = new RoomNode(bossPosition, RoomType.Boss);
            startNode.Connect(Direction.North);
            bossNode.Connect(Direction.South);

            return new Dictionary<Vector2Int, RoomNode>
            {
                { startPosition, startNode },
                { bossPosition, bossNode }
            };
        }

        private RoomController GetPrefab(RoomType type, RoomShape shape)
        {
            switch (type)
            {
                case RoomType.Start: return _startRoomPrefabs.GetRandomPrefab(shape);
                case RoomType.Boss: return GetBossRoomPrefab(CurrentFloor);
                case RoomType.Tent: return _tentRoomPrefab;
                default: return _normalRoomPrefabs.GetRandomPrefab(shape);
            }
        }

        // 층마다 보스방 프리팹을 따로 지정할 수 있도록 층 번호로 분기. _totalFloors(마지막 층) 이후로는
        // 값이 없으므로 마지막으로 설정된 4층 보스방 프리팹을 그대로 재사용한다.
        private RoomController GetBossRoomPrefab(int floor)
        {
            switch (floor)
            {
                case 1: return _floor1BossRoomPrefab;
                case 2: return _floor2BossRoomPrefab;
                case 3: return _floor3BossRoomPrefab;
                default: return _floor4BossRoomPrefab;
            }
        }

        private static (Vector2Int, Vector2Int) MakeEdgeKey(Vector2Int a, Vector2Int b)
        {
            if (a.x < b.x || (a.x == b.x && a.y < b.y))
            {
                return (a, b);
            }

            return (b, a);
        }
    }
}
