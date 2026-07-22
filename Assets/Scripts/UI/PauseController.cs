using UnityEngine;
using UnityEngine.InputSystem;

namespace Adbagture.UI
{
    public class PauseController : MonoBehaviour
    {
        [SerializeField] private InputActionReference _pauseAction;
        [SerializeField] private SettingsPanelUI _settingsPanel;

        private bool _isPaused;

        private void OnEnable()
        {
            _pauseAction.action.Enable();
            _pauseAction.action.performed += OnPausePerformed;
        }

        private void OnDisable()
        {
            _pauseAction.action.performed -= OnPausePerformed;
            _pauseAction.action.Disable();
        }

        private void OnPausePerformed(InputAction.CallbackContext context)
        {
            if (_isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }

        // Panel_Settings의 Button_Close에서도 호출됨 - Close()만 부르면 Time.timeScale이 0으로 남아있게 됨.
        public void Resume()
        {
            _isPaused = false;
            Time.timeScale = 1f;
            _settingsPanel.Close();
        }

        private void Pause()
        {
            _isPaused = true;
            Time.timeScale = 0f;
            _settingsPanel.Open();
        }
    }
}
