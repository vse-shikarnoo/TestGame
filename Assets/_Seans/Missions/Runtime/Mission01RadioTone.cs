using System.Collections.Generic;
using UnityEngine;

namespace Seans.Missions
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class Mission01RadioTone : MonoBehaviour
    {
        public float volume = 0.35f;

        private readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();
        private AudioSource _source;

        private static readonly Dictionary<string, float> Frequencies = new Dictionary<string, float>
        {
            { "C", 261.63f },
            { "D", 293.66f },
            { "E", 329.63f },
            { "F", 349.23f },
            { "G", 392.00f },
            { "A", 440.00f },
            { "B", 493.88f },
            { "C5", 523.25f }
        };

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 1f;
            _source.minDistance = 1f;
            _source.maxDistance = 9f;
            _source.volume = 1f;
        }

        public void Play(string note)
        {
            if (_source == null)
            {
                _source = GetComponent<AudioSource>();
            }

            AudioClip clip;
            if (!_clips.TryGetValue(note, out clip))
            {
                clip = BuildTone(note);
                if (clip == null)
                {
                    return;
                }

                _clips.Add(note, clip);
            }

            _source.PlayOneShot(clip, volume);
        }

        private static AudioClip BuildTone(string note)
        {
            float frequency;
            if (!Frequencies.TryGetValue(note, out frequency))
            {
                return null;
            }

            const int sampleRate = 44100;
            const float duration = 0.45f;
            int sampleCount = Mathf.RoundToInt(sampleRate * duration);
            float[] samples = new float[sampleCount];
            for (int i = 0; i < sampleCount; i++)
            {
                float time = i / (float)sampleRate;
                float envelope = Mathf.Clamp01(time / 0.02f) *
                                 Mathf.Clamp01((duration - time) / 0.12f);
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * time) * envelope * 0.6f;
            }

            AudioClip clip = AudioClip.Create("SeansTone_" + note, sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void OnDestroy()
        {
            foreach (AudioClip clip in _clips.Values)
            {
                if (clip != null)
                {
                    Destroy(clip);
                }
            }

            _clips.Clear();
        }
    }
}
