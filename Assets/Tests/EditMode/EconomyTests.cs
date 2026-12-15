using NUnit.Framework;

public class EconomyTests
{
    [Test]
    public void UpgradeCostStartsAtBase()
    {
        Assert.AreEqual(15, new Upgrade(15, 1.15).Cost);
    }

    [Test]
    public void UpgradeCostGrowsAndRoundsUp()
    {
        var upgrade = new Upgrade(15, 1.15) { Level = 1 };
        Assert.AreEqual(18, upgrade.Cost);
        upgrade.Level = 10;
        Assert.AreEqual(61, upgrade.Cost);
    }

    [TestCase(0, "0")]
    [TestCase(999.9, "999")]
    [TestCase(1000, "1K")]
    [TestCase(1550, "1.55K")]
    [TestCase(2_500_000, "2.5M")]
    [TestCase(7e12, "7T")]
    public void FormatsWithSuffixes(double value, string expected)
    {
        Assert.AreEqual(expected, NumberFormatter.Format(value));
    }

    [Test]
    public void FormatHandlesInfinity()
    {
        Assert.AreEqual("MAX", NumberFormatter.Format(double.PositiveInfinity));
    }
}
