using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Adbagture.Manager;

namespace Adbagture.UI
{
    public class SettingsPanelUI : MonoBehaviour
    {
        private const string ResolutionWidthKey = "ResolutionWidth";
        private const string ResolutionHeightKey = "ResolutionHeight";

        [SerializeField] private Slider _bgmSlider;
        [SerializeField] private Slider _sfxSlider;
        [SerializeField] private TextMeshProUGUI _resolutionValueText;

        private List<Resolution> _resolutions;
        private int _currentResolutionIndex;

        private void Awake()
        {
            BuildResolutionOptions();
        }

        private void OnEnable()
        {
            _bgmSlider.SetValueWithoutNotify(AudioManager.Instance.BgmVolume);
            _sfxSlider.SetValueWithoutNotify(AudioManager.Instance.SfxVolume);
        }

        public void Open()
        {
            gameObject.SetActive(true);
        }

        public void Close()
        {
            gameObject.SetActive(false);
        }

        public void OnBgmSliderChanged(float value)
        {
            AudioManager.Instance.BgmVolume = value;
        }

        public void OnSfxSliderChanged(float value)
        {
            AudioManager.Instance.SfxVolume = value;
        }

        public void OnResolutionPrevClicked()
        {
            _currentResolutionIndex = (_currentResolutionIndex - 1 + _resolutions.Count) % _resolutions.Count;
            ApplyCurrentResolution();
        }

        public void OnResolutionNextClicked()
        {
            _currentResolutionIndex = (_currentResolutionIndex + 1) % _resolutions.Count;
            ApplyCurrentResolution();
        }

        // 중복 해상도(주사율만 다른 항목)를 지운 뒤 해상도가 큰 순으로 목록을 구성.
        private void BuildResolutionOptions()
        {
            _resolutions = Screen.resolutions
                .GroupBy(resolution => (resolution.width, resolution.height))
                .Select(group => group.First())
                .OrderByDescending(resolution => resolution.width * resolution.height)
                .ToList();

            int savedWidth = PlayerPrefs.GetInt(ResolutionWidthKey, Screen.width);
            int savedHeight = PlayerPrefs.GetInt(ResolutionHeightKey, Screen.height);
            int savedIndex = _resolutions.FindIndex(resolution =>
                resolution.width == savedWidth && resolution.height == savedHeight);
            _currentResolutionIndex = savedIndex >= 0 ? savedIndex : 0;

            UpdateResolutionText();
        }

        private void ApplyCurrentResolution()
        {
            Resolution resolution = _resolutions[_currentResolutionIndex];
            Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
            PlayerPrefs.SetInt(ResolutionWidthKey, resolution.width);
            PlayerPrefs.SetInt(ResolutionHeightKey, resolution.height);
            PlayerPrefs.Save();

            UpdateResolutionText();
        }

        private void UpdateResolutionText()
        {
            Resolution resolution = _resolutions[_currentResolutionIndex];
            _resolutionValueText.text = $"{resolution.width} x {resolution.height}";
        }
    }
}
