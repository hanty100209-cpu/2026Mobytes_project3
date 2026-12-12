using System.Collections;
using CSILib.SoundManager.RunTime;
using UnityEngine;
using UnityEngine.Audio;

namespace csiimnida.CSILib.SoundManager.RunTime
{
    public class SoundManager : MonoSingleton<SoundManager>
    {
    
        [SerializeField] private SoundListSo _soundListSo;
        [SerializeField] private AudioMixer _mixer;
        private AudioSource backgroundSource;
        private AudioHighPassFilter backgroundFilter;
        private bool backgroundHighPassEnabled;

        public void SetBackgroundHighPass(bool enabled)
        {
            backgroundHighPassEnabled = enabled;
            if (backgroundFilter != null)
                backgroundFilter.enabled = enabled;
        }

        private void Awake()
        {
            if (_soundListSo == null)
            {
                Debug.Assert(_soundListSo != null,$"SoundListSo asset is null");
            }
            if (_mixer == null)
            {
                Debug.LogError("AudioMixer가 할당되지 않았습니다. SoundManager를 사용하기 전에 할당해주세요.");
            }
        }
        public void PlaySound(string soundName)
        {
            if (_soundListSo == null ||
                !_soundListSo.SoundsDictionary.TryGetValue(soundName, out SoundSo so) ||
                so.clip == null)
                return;

            if (so.soundType == SoundType.BGM && backgroundSource != null)
            {
                if (backgroundSource.clip == so.clip && backgroundSource.isPlaying) return;

                backgroundSource.Stop();
                Destroy(backgroundSource.gameObject);
            }

            GameObject obj = new GameObject();
            obj.name = soundName + " Sound";
            obj.transform.SetParent(transform, false);
            AudioSource source = obj.AddComponent<AudioSource>();
            if (so.soundType == SoundType.BGM)
            {
                backgroundSource = source;
                backgroundFilter = obj.AddComponent<AudioHighPassFilter>();
                backgroundFilter.cutoffFrequency = 850f;
                backgroundFilter.enabled = backgroundHighPassEnabled;
            }
            if (_mixer == null)
            {
                Debug.LogWarning("Mixer가 할당되지 않았습니다. SoundManager를 사용하기 전에 할당해주세요.");
                SetAudio(source,so);
                return;
            }
            if(so.soundType == SoundType.SFX)
                source.outputAudioMixerGroup = _mixer.FindMatchingGroups("SFX")[0];
            else if(so.soundType == SoundType.BGM)
            {
                source.outputAudioMixerGroup = _mixer.FindMatchingGroups("BGM")[0];

                if (obj.name == "LobbyBGM Sound")
                    backgroundFilter.enabled = true;
            }
            else
            {
                Debug.LogWarning("Type이 없습니다");
                source.outputAudioMixerGroup = _mixer.FindMatchingGroups("Master")[0];

            }
            SetAudio(source,so);
        
        }

        private void SetAudio(AudioSource source,SoundSo sounds)
        {
            source.clip = sounds.clip;
            source.loop = sounds.loop;
            source.priority = sounds.Priority;
            source.volume = sounds.volume;
            source.pitch = sounds.pitch;
            source.panStereo = sounds.stereoPan;
            source.spatialBlend = sounds.SpatialBlend;
            if (sounds.RandomPitch)
            {
                sounds.pitch = Random.Range(sounds.MinPitch, sounds.MaxPitch);
            }
            if (sounds.pitch < 0)
            {
                source.time = 1;
            }
            source.Play();
            if (!sounds.loop) { StartCoroutine(DestroyCo(source.clip.length,source.gameObject)); }

        }

        IEnumerator DestroyCo(float endTime,GameObject obj)
        {
            yield return new WaitForSecondsRealtime(endTime);
            Destroy(obj);
        }
    }

    public enum SoundType
    {
        BGM,
        SFX
    }
}
