using System;
using System.Collections;
using UnityEngine;

public class SoundEffectManager : MonoBehaviour
{
    private static SoundEffectManager Instance;

    private static AudioSource audioSource;
    private static AudioSource randomPitchAudioSource;
    private static SoundEffectLibrary soundEffectLibrary;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            AudioSource[] audioSources = GetComponents<AudioSource>();
            audioSource = audioSources[0];
            randomPitchAudioSource = audioSources[1];
            soundEffectLibrary = GetComponent<SoundEffectLibrary>();
        } else
        {
            Destroy(gameObject);
        }
    }

    public static void Play(string soundName, bool pitchUp = false)
    {
        AudioClip audioClip = soundEffectLibrary.GetRandomClip(soundName);
        if (audioClip != null)
        {
            if (pitchUp)
            {

                randomPitchAudioSource.pitch += 0.1f;
                randomPitchAudioSource.pitch = Mathf.Clamp(randomPitchAudioSource.pitch, 1f, 2f);
                randomPitchAudioSource.PlayOneShot(audioClip);
            }
            else
            {
                audioSource.PlayOneShot(audioClip);
                randomPitchAudioSource.pitch = 0.9f;
            }
        }
    }
}
