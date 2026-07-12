using System;
using UnityEngine;
using Adbagture.Room.Generation;

namespace Adbagture.Room
{
    // RoomShape 카테고리별 프리팹 후보군. 같은 카테고리에 여러 프리팹을 등록하면 그중 무작위로 선택된다.
    // 각 프리팹은 기준 방향(North 시작, RoomShapeUtility 참고)으로 문이 배치된 상태로 제작하면
    // DungeonGenerator가 실제 연결 방향에 맞춰 자동으로 회전시켜 배치한다.
    [Serializable]
    public class RoomShapePrefabSet
    {
        [SerializeField] private RoomController[] _deadEndPrefabs;
        [SerializeField] private RoomController[] _straightPrefabs;
        [SerializeField] private RoomController[] _cornerPrefabs;
        [SerializeField] private RoomController[] _tJunctionPrefabs;
        [SerializeField] private RoomController[] _crossPrefabs;

        public RoomController GetRandomPrefab(RoomShape shape)
        {
            RoomController[] candidates = GetCandidates(shape);
            return candidates[UnityEngine.Random.Range(0, candidates.Length)];
        }

        private RoomController[] GetCandidates(RoomShape shape)
        {
            switch (shape)
            {
                case RoomShape.DeadEnd: return _deadEndPrefabs;
                case RoomShape.Straight: return _straightPrefabs;
                case RoomShape.Corner: return _cornerPrefabs;
                case RoomShape.TJunction: return _tJunctionPrefabs;
                default: return _crossPrefabs;
            }
        }
    }
}
