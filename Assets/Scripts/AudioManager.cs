using UnityEngine;

public enum Sfx
{
    Click,
    Buy,
    Save,
    Offline,
    Button
}

public class AudioManager : MonoBehaviour
{
    private const string ResourcePath = "AudioManager";

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip music;
    [SerializeField] private AudioClip click;
    [SerializeField] private AudioClip buy;
    [SerializeField] private AudioClip save;
    [SerializeField] private AudioClip offline;
    [SerializeField] private AudioClip button;

    public static AudioManager Instance { get; private set; }

    public SettingsData Settings { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;

        AudioManager prefab = Resources.Load<AudioManager>(ResourcePath);
        if (prefab == null)
        {
            return;
        }

        Instantiate(prefab);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Settings = SettingsSystem.Load();
        musicSource.volume = Settings.musicVolume;
        sfxSource.volume = Settings.sfxVolume;

        musicSource.clip = music;
        musicSource.loop = true;
        if (music != null) musicSource.Play();
    }

    public void SetMusicVolume(float volume)
    {
        Settings.musicVolume = Mathf.Clamp01(volume);
        musicSource.volume = Settings.musicVolume;
    }

    public void SetSfxVolume(float volume)
    {
        Settings.sfxVolume = Mathf.Clamp01(volume);
        sfxSource.volume = Settings.sfxVolume;
    }

    public void SaveSettings() => SettingsSystem.Save(Settings);

    public void Play(Sfx sfx)
    {
        AudioClip clip = sfx switch
        {
            Sfx.Click => click,
            Sfx.Buy => buy,
            Sfx.Save => save,
            Sfx.Offline => offline,
            _ => button
        };

        if (clip != null) sfxSource.PlayOneShot(clip);
    }

    public static void TryPlay(Sfx sfx)
    {
        if (Instance != null) Instance.Play(sfx);
    }
}
