using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Adbagture.Item;

namespace Adbagture.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerHotbar : MonoBehaviour
    {
        // 숫자키 1~6(FrontPocketManager._capacity와 동일한 개수)을 에디터에서 순서대로 연결(인덱스 = 앞주머니 슬롯 번호)
        [SerializeField] private InputActionReference[] _slotActions;

        private PlayerController _player;
        private Action<InputAction.CallbackContext>[] _handlers;

        private void Awake()
        {
            _player = GetComponent<PlayerController>();

            _handlers = new Action<InputAction.CallbackContext>[_slotActions.Length];
            for (int i = 0; i < _slotActions.Length; i++)
            {
                int slotIndex = i;
                _handlers[i] = _ => FrontPocketManager.Instance.UseSlot(slotIndex, _player);
            }
        }

        private void OnEnable()
        {
            for (int i = 0; i < _slotActions.Length; i++)
            {
                _slotActions[i].action.Enable();
                _slotActions[i].action.performed += _handlers[i];
            }
        }

        private void OnDisable()
        {
            for (int i = 0; i < _slotActions.Length; i++)
            {
                _slotActions[i].action.performed -= _handlers[i];
                _slotActions[i].action.Disable();
            }
        }
    }
}
