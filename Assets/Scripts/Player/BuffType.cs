namespace Adbagture.Player
{
    // "다음 방 한정" 버프 아이템(아령/책·노트북/가위)이 PlayerCombatStats에 가산하는 스탯 종류 +
    // 지속시간이 있는 아이템 버프(축구공/시계)가 PlayerItemBuffs에 적용하는 스탯 종류.
    // StatusEffectType(디버프)과 동일한 역할로, StatusEffectBarUI가 같은 아이콘 영역에 함께 표시하는 데 사용.
    public enum BuffType
    {
        AttackPower,
        AttackSpeed,
        CritChance,
        AttackRange,
        MoveSpeed,
        // 기존 값들의 정수 인덱스가 씬(GameScene.unity)에 직렬화되어 있어 순서를 바꾸지 않고 끝에 추가함
        MaxHealth
    }
}
