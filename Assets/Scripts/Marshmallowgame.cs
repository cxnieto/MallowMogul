using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MarshmallowGame : MonoBehaviour
{
    [SerializeField] private string menuSceneName = "Menu";
    [SerializeField, Min(0.05f)] private float autoClickInterval = 1f;
    [SerializeField, Min(1f)] private float valueMultiplierPerLevel = 2f;
    [SerializeField] private Upgrade clickUpgrade = new Upgrade(15, 1.15);
    [SerializeField] private Upgrade autoClickerUpgrade = new Upgrade(100, 1.15);
    [SerializeField] private Upgrade valueUpgrade = new Upgrade(1000, 6);

    private float autoClickTimer;

    public event Action Changed;
    public event Action AutoClicked;
    public event Action<bool> Saved;

    public double Marshmallows { get; private set; }
    public Upgrade ClickUpgrade => clickUpgrade;
    public Upgrade AutoClickerUpgrade => autoClickerUpgrade;
    public Upgrade ValueUpgrade => valueUpgrade;

    public double ValueMultiplier => Math.Pow(valueMultiplierPerLevel, valueUpgrade.Level);
    public double ClickValue => (1 + clickUpgrade.Level) * ValueMultiplier;
    public double PerSecond => autoClickerUpgrade.Level * ClickValue / autoClickInterval;

    private void Awake()
    {
        SaveData data = SaveSystem.Load();
        Marshmallows = Math.Max(0, data.marshmallows);
        clickUpgrade.Level = Mathf.Max(0, data.clickLevel);
        autoClickerUpgrade.Level = Mathf.Max(0, data.autoClickerCount);
        valueUpgrade.Level = Mathf.Max(0, data.valueLevel);
    }

    private void Update()
    {
        if (autoClickerUpgrade.Level == 0)
        {
            autoClickTimer = 0f;
            return;
        }

        autoClickTimer += Time.deltaTime;
        if (autoClickTimer < autoClickInterval) return;

        int ticks = Mathf.FloorToInt(autoClickTimer / autoClickInterval);
        autoClickTimer -= ticks * autoClickInterval;
        AddMarshmallows(ticks * autoClickerUpgrade.Level * ClickValue);
        AutoClicked?.Invoke();
    }

    public void ClickMarshmallow() => AddMarshmallows(ClickValue);

    public void BuyClickUpgrade() => TryBuy(clickUpgrade);

    public void BuyAutoClicker() => TryBuy(autoClickerUpgrade);

    public void BuyValueUpgrade() => TryBuy(valueUpgrade);

    public bool CanAfford(Upgrade upgrade) => Marshmallows >= upgrade.Cost;

    public void SaveGame()
    {
        bool success = SaveSystem.Save(new SaveData
        {
            marshmallows = Marshmallows,
            clickLevel = clickUpgrade.Level,
            autoClickerCount = autoClickerUpgrade.Level,
            valueLevel = valueUpgrade.Level
        });
        Saved?.Invoke(success);
    }

    public void BackToMenu() => SceneManager.LoadScene(menuSceneName);

    private void TryBuy(Upgrade upgrade)
    {
        double cost = upgrade.Cost;
        if (Marshmallows < cost) return;

        Marshmallows -= cost;
        upgrade.Level++;
        Changed?.Invoke();
    }

    private void AddMarshmallows(double amount)
    {
        Marshmallows += amount;
        Changed?.Invoke();
    }
}
