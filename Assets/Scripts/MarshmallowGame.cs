using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MarshmallowGame : MonoBehaviour
{
    [SerializeField] private string menuSceneName = "Menu";
    [SerializeField, Min(0.05f)] private float autoClickInterval = 1f;
    [SerializeField, Min(1f)] private float valueMultiplierPerLevel = 2f;
    [SerializeField, Min(0f)] private float maxOfflineHours = 8f;
    [SerializeField, Min(5f)] private float autoSaveInterval = 30f;
    [SerializeField] private Upgrade clickUpgrade = new Upgrade(15, 1.15);
    [SerializeField] private Upgrade autoClickerUpgrade = new Upgrade(100, 1.15);
    [SerializeField] private Upgrade valueUpgrade = new Upgrade(1000, 6);
    [SerializeField]
    private Building[] buildings =
    {
        new Building("Tostador", 500, 3),
        new Building("Fogata", 5000, 20),
        new Building("Fábrica de malvas", 60000, 150),
        new Building("Nube de malva", 700000, 1000),
        new Building("Portal malva", 8000000, 7000)
    };

    private float tickTimer;
    private float autoSaveTimer;

    public event Action Changed;
    public event Action AutoClicked;
    public event Action Clicked;
    public event Action Purchased;
    public event Action<bool> Saved;

    [SerializeField] public double Marshmallows;
    public double OfflineEarnings { get; private set; }
    public TimeSpan OfflineTime { get; private set; }

    public Upgrade ClickUpgrade => clickUpgrade;
    public Upgrade AutoClickerUpgrade => autoClickerUpgrade;
    public Upgrade ValueUpgrade => valueUpgrade;
    public IReadOnlyList<Building> Buildings => buildings;

    public double ValueMultiplier => Math.Pow(valueMultiplierPerLevel, valueUpgrade.Level);
    public double ClickValue => (1 + clickUpgrade.Level) * ValueMultiplier;

    public double BuildingsPerSecond
    {
        get
        {
            double total = 0;
            foreach (Building building in buildings)
                total += building.Upgrade.Level * building.BasePerSecond;
            return total * ValueMultiplier;
        }
    }

    public double PerSecond => autoClickerUpgrade.Level * ClickValue / autoClickInterval + BuildingsPerSecond;

    private void Awake()
    {
        SaveData data = SaveSystem.Load();
        Marshmallows = Math.Max(0, data.marshmallows);
        clickUpgrade.Level = Mathf.Max(0, data.clickLevel);
        autoClickerUpgrade.Level = Mathf.Max(0, data.autoClickerCount);
        valueUpgrade.Level = Mathf.Max(0, data.valueLevel);

        int[] counts = data.buildingCounts ?? Array.Empty<int>();
        for (int i = 0; i < buildings.Length; i++)
            buildings[i].Upgrade.Level = i < counts.Length ? Mathf.Max(0, counts[i]) : 0;

        ApplyOfflineEarnings(data.lastSaveUtcTicks);
    }

    private void Update()
    {
        autoSaveTimer += Time.unscaledDeltaTime;
        if (autoSaveTimer >= autoSaveInterval)
        {
            autoSaveTimer = 0f;
            Persist();
        }

        if (PerSecond <= 0)
        {
            tickTimer = 0f;
            return;
        }

        tickTimer += Time.deltaTime;
        if (tickTimer < autoClickInterval) return;

        int ticks = Mathf.FloorToInt(tickTimer / autoClickInterval);
        tickTimer -= ticks * autoClickInterval;
        AddMarshmallows(ticks * autoClickInterval * PerSecond);

        if (autoClickerUpgrade.Level > 0) AutoClicked?.Invoke();
    }

    public void ClickMarshmallow()
    {
        AddMarshmallows(ClickValue);
        Clicked?.Invoke();
    }

    public void BuyClickUpgrade() => TryBuy(clickUpgrade);

    public void BuyAutoClicker() => TryBuy(autoClickerUpgrade);

    public void BuyValueUpgrade() => TryBuy(valueUpgrade);

    public void BuyBuilding(int index)
    {
        if (index < 0 || index >= buildings.Length) return;
        TryBuy(buildings[index].Upgrade);
    }

    public bool CanAfford(Upgrade upgrade) => Marshmallows >= upgrade.Cost;

    public void SaveGame() => Saved?.Invoke(Persist());

    private void OnApplicationPause(bool paused)
    {
        if (paused) Persist();
    }

    private void OnApplicationQuit() => Persist();

    private bool Persist()
    {
        int[] counts = new int[buildings.Length];
        for (int i = 0; i < buildings.Length; i++)
            counts[i] = buildings[i].Upgrade.Level;

        return SaveSystem.Save(new SaveData
        {
            marshmallows = Marshmallows,
            clickLevel = clickUpgrade.Level,
            autoClickerCount = autoClickerUpgrade.Level,
            valueLevel = valueUpgrade.Level,
            buildingCounts = counts,
            lastSaveUtcTicks = DateTime.UtcNow.Ticks
        });
    }

    public void BackToMenu()
    {
        Persist();
        SceneManager.LoadScene(menuSceneName);
    }

    private void ApplyOfflineEarnings(long savedTicks)
    {
        if (savedTicks <= 0 || savedTicks > DateTime.UtcNow.Ticks) return;

        TimeSpan elapsed = DateTime.UtcNow - new DateTime(savedTicks, DateTimeKind.Utc);
        TimeSpan cap = TimeSpan.FromHours(maxOfflineHours);
        if (elapsed > cap) elapsed = cap;

        OfflineTime = elapsed;
        OfflineEarnings = elapsed.TotalSeconds * PerSecond;
        Marshmallows += OfflineEarnings;
    }

    private void TryBuy(Upgrade upgrade)
    {
        double cost = upgrade.Cost;
        if (Marshmallows < cost) return;

        Marshmallows -= cost;
        upgrade.Level++;
        Purchased?.Invoke();
        Changed?.Invoke();
    }

    private void AddMarshmallows(double amount)
    {
        Marshmallows += amount;
        Changed?.Invoke();
    }
}
