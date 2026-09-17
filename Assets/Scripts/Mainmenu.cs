using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Game";
    [SerializeField] private UnityEngine.UI.Button playButton;
    [SerializeField] private UnityEngine.UI.Button newGameButton;
    [SerializeField] private UnityEngine.UI.Button quitButton;
    [SerializeField, Range(0f, 1f)] private float disabledAlpha = 0.4f;

    private void Awake()
    {
        playButton.onClick.AddListener(Play);
        newGameButton.onClick.AddListener(NewGame);
        quitButton.onClick.AddListener(Quit);
    }

    private void Start()
    {
        bool hasSave = SaveSystem.Exists();
        playButton.interactable = hasSave;

        if (!playButton.TryGetComponent(out CanvasGroup group))
            group = playButton.gameObject.AddComponent<CanvasGroup>();

        group.alpha = hasSave ? 1f : disabledAlpha;
    }

    private void Play()
    {
        if (!SaveSystem.Exists()) return;
        SceneManager.LoadScene(gameSceneName);
    }

    private void NewGame()
    {
        SaveSystem.Delete();
        SceneManager.LoadScene(gameSceneName);
    }

    private void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
