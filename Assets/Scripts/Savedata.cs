using System;

[Serializable]
public class SaveData
{
    public double marshmallows;
    public int clickLevel;
    public int autoClickerCount;
    public int valueLevel;
    public int[] buildingCounts = new int[0];
    public long lastSaveUtcTicks;
}
