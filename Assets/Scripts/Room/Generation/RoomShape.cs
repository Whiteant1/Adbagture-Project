namespace Adbagture.Room.Generation
{
    // 연결된 문 개수/배치 패턴 카테고리. 프리팹 하나(기준 방향 North 고정)를 회전시켜
    // 실제 그래프 연결 방향에 맞추기 위한 분류 단위로 쓰인다.
    public enum RoomShape
    {
        DeadEnd,
        Straight,
        Corner,
        TJunction,
        Cross
    }
}
