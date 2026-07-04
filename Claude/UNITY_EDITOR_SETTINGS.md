# Unity Editor Manual Setup Checklist

## Item 데이터 (Sword) 설정
- [ ] `Assets/ScriptableObjects/Items/Sword.asset` 선택 후 인스펙터에서 `Item Icon` 필드에 검 아이템 이미지(Sprite) 할당
- [ ] 새 아이템 추가 시: `Assets/Scripts/Item/`에 `ItemData`를 상속하는 클래스 추가 후, 우클릭 메뉴 `Create > Adbagture > Item > (아이템 이름) Item Data`로 애셋 생성

## ItemManager 씬 배치 (아이템 드롭에 필수)
- [ ] `GameScene`에 빈 GameObject 생성, 이름 `ItemManager`로 지정
- [ ] `ItemManager` 컴포넌트 추가 후 `Item Pickup Prefab` 필드에 `Assets/Prefabs/ItemPickup.prefab` 할당
- [ ] `EnemyDummy` 프리팹의 `Drop Item Data` 필드에 `Assets/ScriptableObjects/Items/Sword.asset`이 연결되어 있는지 확인 (코드에서 기본 연결해둠)
- [ ] Play 모드에서 `EnemyDummy`를 처치했을 때 검 아이템 픽업이 생성되고, Player가 다가가면(트리거 접촉 시) 콘솔에 획득 로그가 출력되며 픽업이 사라지는지 확인
