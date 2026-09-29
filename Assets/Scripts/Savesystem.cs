using System;
using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private const string FileName = "savefile.json";

    public static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

    public static bool Exists() => File.Exists(FilePath);

    public static bool Save(SaveData data)
    {
        try
        {
            File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public static SaveData Load()
    {
        if (!Exists()) return new SaveData();

        try
        {
            SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
            return data ?? new SaveData();
        }
        catch (Exception)
        {
            return new SaveData();
        }
    }

    public static void Delete()
    {
        if (Exists()) File.Delete(FilePath);
    }
}
