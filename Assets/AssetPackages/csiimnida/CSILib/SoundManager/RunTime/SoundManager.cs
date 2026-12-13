using System.Collections;
using System.Collections.Generic;
using CSILib.SoundManager.RunTime;
using UnityEngine;
using UnityEngine.Audio;

namespace csiimnida.CSILib.SoundManager.RunTime
{
    public class SoundManager : MonoSingleton<SoundManager>
    {
        [SerializeField] private SoundListSo _soundListSo;
        [SerializeField] private AudioMixer _mixer;
        public AudioMixer Mixer => _mixer;

        private readonly List<AudioSource> effects = new();
        private readonly Dictionary<SoundSo, float> lastPlayed = new();
        private AudioMixerGroup musicGroup;
        private AudioMixerGroup effectsGroup;
        private AudioSource backgroundSource;
        private AudioSource fadingSource;
        private Coroutine musicTransition;
        private bool backgroundHighPassEnabled;

        private void Awake()
        {
            Debug.Assert(_soundListSo != null, "SoundListSo asset is null", this);
            if (_mixer == null) return;
            musicGroup = GetGroup("BGM");
            effectsGroup = GetGroup("SFX");
        }

        private AudioMixerGroup GetGroup(string groupName)
        {
            var groups = _mixer.FindMatchingGroups(groupName);
            return groups.Length > 0 ? groups[0] : null;
        }

        public void SetBackgroundHighPass(bool enabled)
        {
            backgroundHighPassEnabled = enabled;
            if (backgroundSource != null)
                backgroundSource.GetComponent<AudioHighPassFilter>().enabled = enabled;
            if (fadingSource != null)
                fadingSource.GetComponent<AudioHighPassFilter>().enabled = enabled;
        }

        public void PlaySound(string soundName)
        {
            if (_soundListSo == null || string.IsNullOrEmpty(soundName) ||
                !_soundListSo.SoundsDictionary.TryGetValue(soundName, out SoundSo so) ||
                so == null || so.clip == null)
                return;

            if (so.soundType == SoundType.BGM)
            {
                if (backgroundSource != null && backgroundSource.clip == so.clip && backgroundSource.isPlaying)
                    return;

                var music = CreateSource(soundName, musicGroup);
                var filter = music.gameObject.AddComponent<AudioHighPassFilter>();
                filter.cutoffFrequency = 850f;
                filter.enabled = backgroundHighPassEnabled;
                Play(music, so, 0f);
                TransitionTo(music, so.volume);
                return;
            }

            // 겹친 콜백이나 동시 타격으로 같은 소리가 여러 겹 쌓이지 않게 한다.
            float now = Time.unscaledTime;
            if (lastPlayed.TryGetValue(so, out float last) && now - last < 0.065f) return;
            lastPlayed[so] = now;

            foreach (var source in effects)
            {
                if (source.isPlaying) continue;
                Play(source, so, so.volume);
                return;
            }

            var effect = CreateSource("SFX", effectsGroup);
            effects.Add(effect);
            Play(effect, so, so.volume);
        }

        private AudioSource CreateSource(string label, AudioMixerGroup group)
        {
            var obj = new GameObject(label + " Sound");
            obj.transform.SetParent(transform, false);
            var source = obj.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.outputAudioMixerGroup = group;
            return source;
        }

        private static void Play(AudioSource source, SoundSo sound, float volume)
        {
            source.clip = sound.clip;
            source.loop = sound.loop;
            source.priority = sound.Priority;
            source.volume = volume;
            source.pitch = sound.RandomPitch ? Random.Range(sound.MinPitch, sound.MaxPitch) : sound.pitch;
            source.panStereo = sound.stereoPan;
            source.spatialBlend = sound.SpatialBlend;
            if (source.pitch < 0) source.timeSamples = sound.clip.samples - 1;
            source.Play();
        }

        public void StopBackgroundMusic() => TransitionTo(null, 0f);

        private void TransitionTo(AudioSource next, float volume)
        {
            if (musicTransition != null) StopCoroutine(musicTransition);
            if (fadingSource != null) Destroy(fadingSource.gameObject);
            fadingSource = backgroundSource;
            backgroundSource = next;
            musicTransition = StartCoroutine(FadeMusic(volume));
        }

        private IEnumerator FadeMusic(float targetVolume)
        {
            float from = fadingSource != null ? fadingSource.volume : 0f;
            float duration = backgroundSource == null ? 0.30f : 0.55f;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                float progress = Mathf.SmoothStep(0f, 1f, t / duration);
                if (fadingSource != null) fadingSource.volume = from * (1f - progress);
                if (backgroundSource != null) backgroundSource.volume = targetVolume * progress;
                yield return null;
            }
            if (fadingSource != null) Destroy(fadingSource.gameObject);
            fadingSource = null;
            if (backgroundSource != null) backgroundSource.volume = targetVolume;
            musicTransition = null;
        }
    }

    public enum SoundType
    {
        BGM,
        SFX
    }
}
