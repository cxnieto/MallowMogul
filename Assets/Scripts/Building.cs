using System;
using UnityEngine;

[Serializable]
public class Building
{
    [SerializeField] private string displayName;
    [SerializeField] private double basePerSecond;
    [SerializeField] private Upgrade upgrade;
    [SerializeField] private Sprite icon;

    public string DisplayName => displayName;
    public double BasePerSecond => basePerSecond;
    public Upgrade Upgrade => upgrade;
    public Sprite Icon => icon;

    public Building() : this("Edificio", 100, 1) { }

    public Building(string displayName, double baseCost, double basePerSecond)
    {
        this.displayName = displayName;
        this.basePerSecond = basePerSecond;
        upgrade = new Upgrade(baseCost, 1.15);
    }
}
