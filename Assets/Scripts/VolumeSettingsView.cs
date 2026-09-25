using UnityEngine;
using UnityEngine.UI;

public class VolumeSettingsView : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Start()
    {
        AudioManager audio = AudioManager.Instance;
        if (audio == null)
        {
            gameObject.SetActive(false);
            return;
        }

        musicSlider.SetValueWithoutNotify(audio.Settings.musicVolume);
        sfxSlider.SetValueWithoutNotify(audio.Settings.sfxVolume);
        musicSlider.onValueChanged.AddListener(audio.SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(audio.SetSfxVolume);
    }

    private void OnDisable()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SaveSettings();
    }
}
