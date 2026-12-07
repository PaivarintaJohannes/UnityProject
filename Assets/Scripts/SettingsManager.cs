using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] Slider _mainSLider;
    [SerializeField] Slider _musicSLider;
    [SerializeField] Slider _sfxSLider;

    const float MAIN_DEFAULT_VOLUME = 0.5f;
    const float MUSIC_DEFAULT_VOLUME = 1f;
    const float SFX_DEFAULT_VOLUME = 1f;

    private void Start()
    {
        float mainVol = PlayerPrefs.GetFloat("Settings.MasterVolume", MAIN_DEFAULT_VOLUME);
        float musicVol = PlayerPrefs.GetFloat("Settings.MusicVolume", MUSIC_DEFAULT_VOLUME);
        float sfxVol = PlayerPrefs.GetFloat("Settings.SFXVolume", SFX_DEFAULT_VOLUME);

        _mainSLider.SetValueWithoutNotify(mainVol);
        _musicSLider.SetValueWithoutNotify(musicVol);
        _sfxSLider.SetValueWithoutNotify(sfxVol);

        ChangeMainVolume(mainVol);
        ChangeMusicVolume(musicVol);
        ChangeSFXVolume(sfxVol);
    }

    public void ChangeMainVolume(float newVol)
    {
        AudioManager.Instance.ChangeMasterVolume(newVol);
    }

    public void ChangeMusicVolume(float newVol)
    {
        AudioManager.Instance.ChangeMusicVolume(newVol);
    }

    public void ChangeSFXVolume(float newVol)
    {
        AudioManager.Instance.ChangeSFXVolume(newVol);
    }
}
