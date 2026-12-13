using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioControler_JCY : MonoBehaviour
{
        [Header("[ 오디오 믹서 연결 ]")]
        [SerializeField] private AudioMixer audioMixer;
    
        [Header("[ UI 슬라이더 연결 ]")]
        [SerializeField] private Slider masterSlider;
        [SerializeField] private Slider bgmSlider;
        [SerializeField] private Slider sfxSlider;

        [Header("[ 음악 아이콘 (슬라이더가 0이면 꺼짐 아이콘) ]")]
        [SerializeField] private Image bgmIcon;
        [SerializeField] private Sprite bgmOnSprite;   // Icon_PictoIcon_Music_on
        [SerializeField] private Sprite bgmOffSprite;  // Icon_PictoIcon_Music_off

        [Header("[ 효과음 아이콘 (슬라이더가 0이면 꺼짐 아이콘) ]")]
        [SerializeField] private Image sfxIcon;
        [SerializeField] private Sprite sfxOnSprite;   // Icon_PictoIcon_Sound_on
        [SerializeField] private Sprite sfxOffSprite;  // Icon_PictoIcon_Sound_off

        // 예전 코드는 0을 0.0001로 바꿔 저장했기 때문에, 이 값 이하도 0(꺼짐)으로 본다
        private const float MuteThreshold = 0.0001f;
        private static float BgmVolume => ReadVolume("BGMVolume", 0.60f);
        private static float SfxVolume => ReadVolume("SFXVolume", 0.75f);

        private static float ReadVolume(string key, float initial)
        {
            float value = PlayerPrefs.GetFloat(key, initial);
            return value <= MuteThreshold ? 0f : Mathf.Clamp01(value);
        }

        // 프로필 창을 열기 전에도 타이틀과 전투에서 저장된 설정을 적용한다.
        public static void ApplySavedVolumes(AudioMixer mixer)
        {
            ApplyVolume(mixer, "BGMVol", "BGM", BgmVolume);
            ApplyVolume(mixer, "SoundVol", "SFX", SfxVolume);
        }

        private static void ApplyVolume(AudioMixer mixer, string lobbyKey, string sceneKey, float volume)
        {
            if (mixer == null) return;
            string key = mixer.GetFloat(lobbyKey, out _) ? lobbyKey : sceneKey;
            float db = volume <= MuteThreshold ? -80f : 20f * Mathf.Log10(Mathf.Clamp01(volume));
            mixer.SetFloat(key, db);
        }
    
        private void Start()
        {
            float bgmVol = BgmVolume;
            float sfxVol = SfxVolume;
    
            // 슬라이더를 움직이면 바로 볼륨이 바뀌도록 코드에서 직접 연결
            // (Inspector의 On Value Changed에 따로 연결하지 않아도 된다)
            if (bgmSlider != null)
            {
                bgmSlider.SetValueWithoutNotify(bgmVol);
                bgmSlider.onValueChanged.AddListener(SetBGMVolume);
            }
            if (sfxSlider != null)
            {
                sfxSlider.SetValueWithoutNotify(sfxVol);
                sfxSlider.onValueChanged.AddListener(SetSFXVolume);
            }

            ApplySavedVolumes(audioMixer);
            UpdateIcon(bgmIcon, bgmVol, bgmOnSprite, bgmOffSprite);
            UpdateIcon(sfxIcon, sfxVol, sfxOnSprite, sfxOffSprite);
        }

        private void OnDestroy()
        {
            if (bgmSlider != null) bgmSlider.onValueChanged.RemoveListener(SetBGMVolume);
            if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(SetSFXVolume);
        }
    
        public void SetBGMVolume(float volume)
        {
            UpdateIcon(bgmIcon, volume, bgmOnSprite, bgmOffSprite);
            PlayerPrefs.SetFloat("BGMVolume", volume);

            ApplyVolume(audioMixer, "BGMVol", "BGM", volume);
        }
    
        public void SetSFXVolume(float volume)
        {
            UpdateIcon(sfxIcon, volume, sfxOnSprite, sfxOffSprite);
            PlayerPrefs.SetFloat("SFXVolume", volume);

            ApplyVolume(audioMixer, "SoundVol", "SFX", volume);
        }

        // 슬라이더 값이 0이면 꺼짐 아이콘, 0보다 크면 켜짐 아이콘으로 바꾼다
        private void UpdateIcon(Image icon, float volume, Sprite onSprite, Sprite offSprite)
        {
            if (icon == null) return;

            Sprite target = volume <= MuteThreshold ? offSprite : onSprite;
            if (target != null) icon.sprite = target;
        }
}
