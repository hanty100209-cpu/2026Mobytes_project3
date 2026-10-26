using System;
using System.Collections.Generic;
using UnityEngine;

namespace _KTH.Sample_2._01_Scripts
{
    public enum SoundType
    {
        BuildingDamaged,
        BuildingDestroyed,
        BuildingPlaced,
        EnemyDie,
        EnemyWaveStarting,
        GameOver
    }

    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance;

        [SerializeField] private AudioSource bgmSource;

        private readonly Dictionary<SoundType, AudioClip> SoundDict = new();
        private float _bgmvolume = 0.5f;
        private float _volume = 0.5f;
        private AudioSource audioSource;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;

            else if (Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            audioSource = GetComponent<AudioSource>();
            SetSoundDict();
        }


        private void SetSoundDict()
        {
            foreach (SoundType sound in Enum.GetValues(typeof(SoundType)))
                SoundDict.Add(sound, UnityEngine.Resources.Load<AudioClip>(sound.ToString()));
        }

        public void PlaySound(SoundType soundType)
        {
            if (!isActiveAndEnabled || audioSource == null)
                return;

            if (SoundDict.TryGetValue(soundType, out var clip) && clip != null)
                audioSource.PlayOneShot(clip);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void IncreaseVolume()
        {
            _volume += 0.1f;
            _volume = Mathf.Clamp01(_volume);
            audioSource.volume = _volume;
        }

        public void IncreaseBGMVolume()
        {
            _bgmvolume += 0.1f;
            _bgmvolume = Mathf.Clamp01(_bgmvolume);
            bgmSource.volume = _bgmvolume;
        }

        public void DecreaseVolume()
        {
            _volume -= 0.1f;
            _volume = Mathf.Clamp01(_volume);
            audioSource.volume = _volume;
        }

        public void DecreaseBGMVolume()
        {
            _bgmvolume -= 0.1f;
            _bgmvolume = Mathf.Clamp01(_bgmvolume);
            bgmSource.volume = _bgmvolume;
        }

        public float GetVolume()
        {
            return _volume;
        }

        public float GetBGMVolume()
        {
            return _bgmvolume;
        }
    }
}
