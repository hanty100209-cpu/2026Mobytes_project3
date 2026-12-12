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
    
        private void Start()
        {
            float defaultVolume = 0.3f;
            float defaultBGM = 0.3f;          
    
            float bgmVol = PlayerPrefs.GetFloat("BGMVolume", defaultBGM);
            float sfxVol = PlayerPrefs.GetFloat("SFXVolume", defaultVolume);

            // 예전에 저장된 0.0001은 0으로 돌려서 슬라이더가 끝까지 내려가 보이게 한다
            if (bgmVol <= MuteThreshold) bgmVol = 0f;
            if (sfxVol <= MuteThreshold) sfxVol = 0f;
    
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

            // 볼륨 적용 + 아이콘 상태도 여기서 함께 맞춰진다
            SetBGMVolume(bgmVol);
            SetSFXVolume(sfxVol);
        }
    
        public void SetBGMVolume(float volume)
        {
            UpdateIcon(bgmIcon, volume, bgmOnSprite, bgmOffSprite);
            PlayerPrefs.SetFloat("BGMVolume", volume);

            if (volume <= 0) volume = MuteThreshold;
            audioMixer.SetFloat("BGMVol", Mathf.Log10(volume) * 20 + 10f);
        }
    
        public void SetSFXVolume(float volume)
        {
            UpdateIcon(sfxIcon, volume, sfxOnSprite, sfxOffSprite);
            PlayerPrefs.SetFloat("SFXVolume", volume);

            if (volume <= 0) volume = MuteThreshold;
            audioMixer.SetFloat("SoundVol", Mathf.Log10(volume) * 20 + 20f);
        }

        // 슬라이더 값이 0이면 꺼짐 아이콘, 0보다 크면 켜짐 아이콘으로 바꾼다
        private void UpdateIcon(Image icon, float volume, Sprite onSprite, Sprite offSprite)
        {
            if (icon == null) return;

            Sprite target = volume <= MuteThreshold ? offSprite : onSprite;
            if (target != null) icon.sprite = target;
        }
}
