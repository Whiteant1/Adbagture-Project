namespace Adbagture.Enemy
{
    // 분필 몬스터 - RangedEnemy의 기본 직선 투사체 공격을 그대로 사용(EnemyProteinScoop과 동일 구조).
    // 발사할 때마다 스프라이트가 달라지는 연출은 EnemyProjectile._randomSprites에서 담당하므로,
    // 이 클래스는 별도 오버라이드 없이 전용 프리팹(_projectilePrefab에 랜덤 스프라이트가 등록된 투사체 연결)만 필요.
    public class EnemyChalk : RangedEnemy
    {
    }
}
