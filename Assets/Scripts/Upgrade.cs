using System;
using UnityEngine;

[Serializable]
public class Upgrade
{
    [SerializeField] private double baseCost;
    [SerializeField] private double costGrowth;

    public int Level { get; set; }

    public double Cost => Math.Ceiling(baseCost * Math.Pow(costGrowth, Level));

    public Upgrade() : this(10, 1.15) { }

    public Upgrade(double baseCost, double costGrowth)
    {
        this.baseCost = baseCost;
        this.costGrowth = costGrowth;
    }
}
