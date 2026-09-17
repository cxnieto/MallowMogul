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
        catch (Exception e)
        {
            Debug.LogError($"No se pudo guardar en {FilePath}: {e.Message}");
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
        catch (Exception e)
        {
            Debug.LogWarning($"Save corrupto, se empieza de 0: {e.Message}");
            return new SaveData();
        }
    }

    public static void Delete()
    {
        if (Exists()) File.Delete(FilePath);
    }
}
