using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH.Sample_2._01_Scripts
{
    public class OptionUI : MonoBehaviour
    {
        //SOUND
        // + 버튼을 눌렀을 때 효과음 볼륨이 올라감. 텍스트 변경
        [SerializeField] private Btn btn;
        [SerializeField] private Btn bgmBtn;

        public TextMeshProUGUI volumeText;

        public TextMeshProUGUI bgmVolumeText;
        // - 버튼을 눌렀을 떄 효과음 볼륨이 내려감. 텍스트 변경

        private void Start()
        {
            btn.IncreaseBtn.onClick.AddListener(() =>
            {
                SoundManager.Instance.IncreaseVolume();
                UpdateSoundText();
            });

            btn.DecreaseBtn.onClick.AddListener(() =>
            {
                SoundManager.Instance.DecreaseVolume();
                UpdateSoundText();
            });

            bgmBtn.IncreaseBtn.onClick.AddListener(() =>
            {
                SoundManager.Instance.IncreaseBGMVolume();
                UpdateSoundText();
            });

            bgmBtn.DecreaseBtn.onClick.AddListener(() =>
            {
                SoundManager.Instance.DecreaseBGMVolume();
                UpdateSoundText();
            });

            gameObject.SetActive(false);
        }

        private void UpdateSoundText()
        {
            volumeText.SetText(Mathf.RoundToInt(SoundManager.Instance.GetVolume() * 10).ToString());
            bgmVolumeText.SetText(Mathf.RoundToInt(SoundManager.Instance.GetBGMVolume() * 10).ToString());
        }

        public void ToggleVisible()
        {
            gameObject.SetActive(!gameObject.activeSelf);

            Time.timeScale = gameObject.activeSelf ? 0 : 1;
        }
    }

    [Serializable]
    public struct Btn
    {
        public Button IncreaseBtn;
        public Button DecreaseBtn;
    }
}