using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioMixer _mixer;
    AudioMixerGroup _musicGroup;
    AudioMixerGroup _sfxGroup;
    AudioMixerGroup _masterGroup;

    const string MUSIC_GROUP_NAME = "Music";
    const string SFX_GROUP_NAME = "SFX";
    const string MASTER_GROUP_NAME = "Master";
    const string MASTER_VOLUME_NAME = "MasterVolume";
    const string MUSIC_VOLUME_NAME = "MusicVolume";
    const string SFX_VOLUME_NAME = "SFXVolume";

    [SerializeField] AudioClip _music;

    public static AudioManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        Init();
    }

    void Init()
    {
        _musicGroup = _mixer.FindMatchingGroups(MUSIC_GROUP_NAME)[0];
        _sfxGroup = _mixer.FindMatchingGroups(SFX_GROUP_NAME)[0];
        _masterGroup = _mixer.FindMatchingGroups(MASTER_GROUP_NAME)[0];

        if (_music != null)
        {
            PlayAudio(_music, SoundType.Music, 1.0f, true);
        }
    }

    private void Start()
    {
        // Load saved volumes (or defaults: 0.5 for Master, 1.0 for Music & SFX) on startup
        ChangeMasterVolume(PlayerPrefs.GetFloat("Settings.MasterVolume", 0.5f));
        ChangeMusicVolume(PlayerPrefs.GetFloat("Settings.MusicVolume", 1f));
        ChangeSFXVolume(PlayerPrefs.GetFloat("Settings.SFXVolume", 1f));
    }

    public void ChangeMasterVolume(float volume)
    {
        volume = Mathf.Clamp(volume, 0.0001f, 1f);
        _mixer.SetFloat(MASTER_VOLUME_NAME, Mathf.Log10(volume) * 20f);
        PlayerPrefs.SetFloat("Settings.MasterVolume", volume);
        PlayerPrefs.Save();
    }

    public void ChangeMusicVolume(float volume)
    {
        volume = Mathf.Clamp(volume, 0.0001f, 1f);
        _mixer.SetFloat(MUSIC_VOLUME_NAME, Mathf.Log10(volume) * 20f);
        PlayerPrefs.SetFloat("Settings.MusicVolume", volume);
        PlayerPrefs.Save();
    }

    public void ChangeSFXVolume(float volume)
    {
        volume = Mathf.Clamp(volume, 0.0001f, 1f);
        _mixer.SetFloat(SFX_VOLUME_NAME, Mathf.Log10(volume) * 20f);
        PlayerPrefs.SetFloat("Settings.SFXVolume", volume);
        PlayerPrefs.Save();
    }

    public enum SoundType
    {
        SFX,
        Music
    }

    public void PlayAudio(AudioClip audioClip, SoundType soundType, float volume, bool loop)
    {
        if (audioClip == null) return;

        GameObject newAudioSource = new(audioClip.name + " Source");
        AudioSource audioSource = newAudioSource.AddComponent<AudioSource>();
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.loop = loop;
        audioSource.spatialBlend = 0f; // Force 2D sound so distance from camera never silences it

        switch (soundType)
        {
            case SoundType.SFX:
                audioSource.outputAudioMixerGroup = Instance._sfxGroup;
                break;
            case SoundType.Music:
                audioSource.outputAudioMixerGroup = Instance._musicGroup;
                break;
        }

        audioSource.Play();

        if (!loop)
        {
            Destroy(audioSource.gameObject, audioClip.length);
        }
    }
}
