using UnityEngine;
using Adbagture.Common;

namespace Adbagture.Manager
{
    public class AudioManager : Singleton<AudioManager>
    {
        private const string BgmVolumeKey = "BgmVolume";
        private const string SfxVolumeKey = "SfxVolume";

        [SerializeField] private AudioSource _bgmSource;
        [SerializeField] private AudioSource _sfxSource;

        private float _bgmVolume = 1f;
        private float _sfxVolume = 1f;

        public float BgmVolume
        {
            get => _bgmVolume;
            set
            {
                _bgmVolume = Mathf.Clamp01(value);
                _bgmSource.volume = _bgmVolume;
                PlayerPrefs.SetFloat(BgmVolumeKey, _bgmVolume);
                PlayerPrefs.Save();
            }
        }

        // SFX는 소스 자체의 volume이 아니라 PlayOneShot의 volumeScale로 매 재생마다 적용됨(아래 PlaySfx 참고).
        public float SfxVolume
        {
            get => _sfxVolume;
            set
            {
                _sfxVolume = Mathf.Clamp01(value);
                PlayerPrefs.SetFloat(SfxVolumeKey, _sfxVolume);
                PlayerPrefs.Save();
            }
        }

        protected override void Awake()
        {
            base.Awake();

            if (Instance != this)
            {
                return;
            }

            // MainScene -> GameScene 전환에도 살아남아야 볼륨/재생 상태가 끊기지 않음.
            // GameScene을 곧바로 Play해도 동작하도록 GameScene에도 동일한 AudioManager를 배치해두면,
            // 이 경우엔 그게 살아남은 인스턴스가 되어 정상 동작함.
            DontDestroyOnLoad(gameObject);

            _bgmVolume = PlayerPrefs.GetFloat(BgmVolumeKey, 1f);
            _sfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, 1f);
            _bgmSource.volume = _bgmVolume;
        }

        public void PlayBgm(AudioClip clip, bool loop = true)
        {
            if (clip == null || _bgmSource.clip == clip)
            {
                return;
            }

            _bgmSource.clip = clip;
            _bgmSource.loop = loop;
            _bgmSource.volume = _bgmVolume;
            _bgmSource.Play();
        }

        public void PlaySfx(AudioClip clip)
        {
            if (clip == null)
            {
                return;
            }

            _sfxSource.PlayOneShot(clip, _sfxVolume);
        }
    }
}
