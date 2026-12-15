using System;
using System.Globalization;

public static class NumberFormatter
{
    private static readonly string[] Suffixes = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

    public static string Format(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value)) return "MAX";
        if (value < 1000) return Math.Floor(value).ToString("0", CultureInfo.InvariantCulture);

        int tier = (int)Math.Floor(Math.Log10(value) / 3);
        double scaled = value / Math.Pow(1000, tier);

        if (scaled >= 1000)
        {
            tier++;
            scaled /= 1000;
        }
        else if (scaled < 1)
        {
            tier--;
            scaled *= 1000;
        }

        if (tier >= Suffixes.Length) return value.ToString("0.00e+0", CultureInfo.InvariantCulture);

        double truncated = Math.Floor(scaled * 100) / 100;
        return truncated.ToString("0.##", CultureInfo.InvariantCulture) + Suffixes[tier];
    }
}
