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
        [SerializeField] private TMP_Dropdown _resolutionDropdown;

        private List<Resolution> _resolutions;

        private void Awake()
        {
            BuildResolutionOptions();
        }

        private void OnEnable()
        {
            _bgmSlider.SetValueWithoutNotify(AudioManager.Instance.BgmVolume);
            _sfxSlider.SetValueWithoutNotify(AudioManager.Instance.SfxVolume);
        }

        // 중복 해상도(주사율만 다른 항목)를 지운 뒤 해상도가 큰 순으로 드롭다운 목록을 구성.
        private void BuildResolutionOptions()
        {
            _resolutions = Screen.resolutions
                .GroupBy(resolution => (resolution.width, resolution.height))
                .Select(group => group.First())
                .OrderByDescending(resolution => resolution.width * resolution.height)
                .ToList();

            _resolutionDropdown.ClearOptions();
            _resolutionDropdown.AddOptions(_resolutions
                .Select(resolution => $"{resolution.width} x {resolution.height}")
                .ToList());

            int savedWidth = PlayerPrefs.GetInt(ResolutionWidthKey, Screen.width);
            int savedHeight = PlayerPrefs.GetInt(ResolutionHeightKey, Screen.height);
            int currentIndex = _resolutions.FindIndex(resolution =>
                resolution.width == savedWidth && resolution.height == savedHeight);
            _resolutionDropdown.SetValueWithoutNotify(currentIndex >= 0 ? currentIndex : 0);
        }

        public void OnBgmSliderChanged(float value)
        {
            AudioManager.Instance.BgmVolume = value;
        }

        public void OnSfxSliderChanged(float value)
        {
            AudioManager.Instance.SfxVolume = value;
        }

        public void OnResolutionChanged(int index)
        {
            Resolution resolution = _resolutions[index];
            Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
            PlayerPrefs.SetInt(ResolutionWidthKey, resolution.width);
            PlayerPrefs.SetInt(ResolutionHeightKey, resolution.height);
            PlayerPrefs.Save();
        }
    }
}
