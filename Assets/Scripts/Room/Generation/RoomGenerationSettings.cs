using System;

namespace Adbagture.Room.Generation
{
    [Serializable]
    public class RoomGenerationSettings
    {
        [UnityEngine.Tooltip("그리드 반경 (2 = 5x5 그리드, 좌표 -2~2)")]
        public int GridRadius = 2;

        [UnityEngine.Tooltip("Start/Boss/Tent를 포함한 총 목표 방 개수")]
        public int TargetRoomCount = 10;

        [UnityEngine.Tooltip("특수 방(Boss/Tent)이 분기 지점으로부터 떨어져야 하는 최소 칸 수")]
        public int MinSpecialRoomDistance = 2;

        [UnityEngine.Tooltip("Tent(텐트) 방 개수 (Boss는 항상 1개)")]
        public int TentRoomCount = 1;

        [UnityEngine.Tooltip("방과 방 사이의 거리(그리드 셀 간격, world unit). 방 프리팹 자체 크기보다 작으면 방끼리 겹침")]
        public float RoomSpacing = 26f;

        [UnityEngine.Tooltip("0이면 매번 랜덤 시드 사용")]
        public int Seed = 0;
    }
}
