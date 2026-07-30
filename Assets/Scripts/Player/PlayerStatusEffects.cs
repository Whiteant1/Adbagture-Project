using UnityEngine;
using Adbagture.Item;
using Adbagture.Room;

namespace Adbagture.Player
{
    // 플레이어의 상태이상(Wet/ZipperTangle/Torn/Dirty)을 관리. 각 상태이상은 지속시간만 갱신되고
    // 스택은 쌓이지 않음(같은 상태이상을 다시 걸어도 지속시간이 늘어나는 게 아니라 새로 시작됨).
    [RequireComponent(typeof(PlayerController), typeof(PlayerCombatStats))]
    public class PlayerStatusEffects : MonoBehaviour
    {
        [Header("Wet(젖음, 물병) - 공격속도 감소")]
        [SerializeField] private float _wetDuration = 3f;
        [SerializeField, Range(0f, 1f)] private float _wetAttackSpeedMultiplier = 0.7f;

        [Header("Dirty(더러움, 분필/지우개) - 이동속도 감소")]
        [SerializeField] private float _dirtyDuration = 3f;
        [SerializeField, Range(0f, 1f)] private float _dirtyMoveSpeedMultiplier = 0.7f;

        [Header("Zipper Tangle(지퍼 엉킴, 축구공) - 메인 인벤토리(Compartment) 랜덤 칸 수만큼 사용 불가")]
        [SerializeField] private float _zipperTangleDuration = 5f;
        [SerializeField, Tooltip("잠기는 슬롯 개수의 최솟값(포함)")] private int _zipperTangleLockedSlotCountMin = 2;
        [SerializeField, Tooltip("잠기는 슬롯 개수의 최댓값(포함)")] private int _zipperTangleLockedSlotCountMax = 5;

        [Header("Torn(찢어짐, 가위) - 지속되는 동안 방을 이동할 때마다 앞주머니 아이템 1개 분실")]
        [SerializeField] private float _tornDuration = 10f;

        private PlayerController _playerController;
        private PlayerCombatStats _combatStats;

        private float _wetEndTime = float.NegativeInfinity;
        private float _dirtyEndTime = float.NegativeInfinity;
        private float _zipperTangleEndTime = float.NegativeInfinity;
        private float _tornEndTime = float.NegativeInfinity;
        private bool _isZipperTangleActive;

        private void Awake()
        {
            _playerController = GetComponent<PlayerController>();
            _combatStats = GetComponent<PlayerCombatStats>();
        }

        private void OnEnable()
        {
            RoomManager.Instance.OnRoomEntered += HandleRoomEntered;
        }

        private void OnDisable()
        {
            if (RoomManager.Instance != null)
            {
                RoomManager.Instance.OnRoomEntered -= HandleRoomEntered;
            }
        }

        private void Update()
        {
            _combatStats.AttackSpeedMultiplier = Time.time < _wetEndTime ? _wetAttackSpeedMultiplier : 1f;
            _playerController.MoveSpeedMultiplier = Time.time < _dirtyEndTime ? _dirtyMoveSpeedMultiplier : 1f;

            UpdateZipperTangle();
        }

        // 잠금/해제는 매 프레임이 아니라 "걸림 <-> 풀림" 전환 시점에 한 번만 일어나야 하므로
        // _isZipperTangleActive로 경계를 감지함(매 프레임 LockRandomSlots를 부르면 안 됨).
        private void UpdateZipperTangle()
        {
            bool isActiveNow = Time.time < _zipperTangleEndTime;

            if (isActiveNow == _isZipperTangleActive)
            {
                return;
            }

            _isZipperTangleActive = isActiveNow;

            if (!isActiveNow)
            {
                CompartmentManager.Instance.UnlockAllSlots();
            }
        }

        // 찢어짐(Torn)이 걸려있는 동안 새 방에 진입할 때마다 호출됨(RoomManager.OnRoomEntered 참고)
        private void HandleRoomEntered()
        {
            if (Time.time >= _tornEndTime)
            {
                return;
            }

            if (FrontPocketManager.Instance.RemoveRandomItem())
            {
                Debug.Log("찢어짐 효과로 방 이동 중 앞주머니 아이템이 사라짐");
            }
        }

        // 몬스터 공격 등 외부에서 상태이상을 걸 때 호출하는 진입점
        public void ApplyStatusEffect(StatusEffectType type)
        {
            switch (type)
            {
                case StatusEffectType.Wet:
                    _wetEndTime = Time.time + _wetDuration;
                    break;

                case StatusEffectType.Dirty:
                    _dirtyEndTime = Time.time + _dirtyDuration;
                    break;

                case StatusEffectType.ZipperTangle:
                    // 이미 걸려있는 도중 다시 걸리면 지속시간만 늘리고 잠긴 슬롯은 다시 뽑지 않음
                    // (플레이 중 잠긴 칸이 매번 바뀌면 혼란스러우므로 "걸림 -> 걸림" 갱신은 그대로 유지).
                    if (Time.time >= _zipperTangleEndTime)
                    {
                        int count = Random.Range(_zipperTangleLockedSlotCountMin, _zipperTangleLockedSlotCountMax + 1);
                        CompartmentManager.Instance.LockRandomSlots(count);
                        _isZipperTangleActive = true;
                    }
                    _zipperTangleEndTime = Time.time + _zipperTangleDuration;
                    break;

                case StatusEffectType.Torn:
                    _tornEndTime = Time.time + _tornDuration;
                    break;
            }

            Debug.Log($"{type} 상태이상 적용됨");
        }

        // StatusEffectBarUI 등이 매 프레임 폴링해 UI를 갱신할 때 사용(0 이하면 비활성 상태)
        public float GetRemainingDuration(StatusEffectType type)
        {
            float endTime = type switch
            {
                StatusEffectType.Wet => _wetEndTime,
                StatusEffectType.Dirty => _dirtyEndTime,
                StatusEffectType.ZipperTangle => _zipperTangleEndTime,
                StatusEffectType.Torn => _tornEndTime,
                _ => float.NegativeInfinity
            };

            return Mathf.Max(0f, endTime - Time.time);
        }
    }
}
