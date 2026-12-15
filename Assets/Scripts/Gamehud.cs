using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    [Serializable]
    private class UpgradeView
    {
        public UnityEngine.UI.Button button;
        public TMP_Text levelText;
        public TMP_Text costText;
    }

    [SerializeField] private MarshmallowGame game;
    [SerializeField] private UnityEngine.UI.Button marshmallowButton;
    [SerializeField] private UnityEngine.UI.Button saveButton;
    [SerializeField] private UnityEngine.UI.Button menuButton;
    [SerializeField] private TMP_Text marshmallowsText;
    [SerializeField] private TMP_Text statsText;
    [SerializeField] private TMP_Text saveStatusText;
    [SerializeField, Min(0.1f)] private float saveStatusDuration = 2f;
    [SerializeField] private UpgradeView clickUpgradeView;
    [SerializeField] private UpgradeView autoClickerView;
    [SerializeField] private UpgradeView valueUpgradeView;

    private Coroutine saveStatusRoutine;
    private double shownMarshmallows;

    private void Awake()
    {
        marshmallowButton.onClick.AddListener(game.ClickMarshmallow);
        saveButton.onClick.AddListener(game.SaveGame);
        if (menuButton != null) menuButton.onClick.AddListener(game.BackToMenu);

        clickUpgradeView.button.onClick.AddListener(game.BuyClickUpgrade);
        autoClickerView.button.onClick.AddListener(game.BuyAutoClicker);
        valueUpgradeView.button.onClick.AddListener(game.BuyValueUpgrade);

        saveStatusText.text = string.Empty;
    }

    private void OnEnable()
    {
        game.Changed += Refresh;
        game.Saved += ShowSaveStatus;
    }

    private void OnDisable()
    {
        game.Changed -= Refresh;
        game.Saved -= ShowSaveStatus;
    }

    private void Start()
    {
        shownMarshmallows = game.Marshmallows;
        marshmallowsText.text = $"{NumberFormatter.Format(shownMarshmallows)} malvas";
        Refresh();
    }

    private void Update()
    {
        double target = game.Marshmallows;
        if (shownMarshmallows == target) return;

        double step = (target - shownMarshmallows) * Math.Min(1.0, Time.unscaledDeltaTime * 12.0);
        shownMarshmallows = Math.Abs(target - shownMarshmallows) < 1 ? target : shownMarshmallows + step;
        marshmallowsText.text = $"{NumberFormatter.Format(shownMarshmallows)} malvas";
    }

    private void Refresh()
    {
        statsText.text = $"Por click: {NumberFormatter.Format(game.ClickValue)}    Por segundo: {NumberFormatter.Format(game.PerSecond)}";

        RefreshUpgrade(clickUpgradeView, game.ClickUpgrade);
        RefreshUpgrade(autoClickerView, game.AutoClickerUpgrade);
        RefreshUpgrade(valueUpgradeView, game.ValueUpgrade);
    }

    private void RefreshUpgrade(UpgradeView view, Upgrade upgrade)
    {
        Affordance.Apply(view.button, game.CanAfford(upgrade));
        view.levelText.text = $"Nv. {upgrade.Level}";
        view.costText.text = $"{NumberFormatter.Format(upgrade.Cost)} malvas";
    }

    private void ShowSaveStatus(bool success)
    {
        if (saveStatusRoutine != null) StopCoroutine(saveStatusRoutine);
        saveStatusRoutine = StartCoroutine(SaveStatusRoutine(success ? "Partida guardada" : "Error al guardar"));
    }

    private IEnumerator SaveStatusRoutine(string message)
    {
        saveStatusText.text = message;
        yield return new WaitForSeconds(saveStatusDuration);
        saveStatusText.text = string.Empty;
        saveStatusRoutine = null;
    }
}
