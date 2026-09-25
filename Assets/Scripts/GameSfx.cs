using UnityEngine;

public class GameSfx : MonoBehaviour
{
    [SerializeField] private MarshmallowGame game;

    private void OnEnable()
    {
        game.Clicked += OnClicked;
        game.Purchased += OnPurchased;
        game.Saved += OnSaved;
    }

    private void OnDisable()
    {
        game.Clicked -= OnClicked;
        game.Purchased -= OnPurchased;
        game.Saved -= OnSaved;
    }

    private void Start()
    {
        if (game.OfflineEarnings >= 1) AudioManager.TryPlay(Sfx.Offline);
    }

    private static void OnClicked() => AudioManager.TryPlay(Sfx.Click);

    private static void OnPurchased() => AudioManager.TryPlay(Sfx.Buy);

    private static void OnSaved(bool success)
    {
        if (success) AudioManager.TryPlay(Sfx.Save);
    }
}
