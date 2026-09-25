using System;
using System.IO;
using UnityEngine;

public static class SettingsSystem
{
    private const string FileName = "settings.json";

    public static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

    public static bool Save(SettingsData data)
    {
        try
        {
            File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"No se pudo guardar la configuración en {FilePath}: {e.Message}");
            return false;
        }
    }

    public static SettingsData Load()
    {
        if (!File.Exists(FilePath)) return new SettingsData();

        try
        {
            SettingsData data = JsonUtility.FromJson<SettingsData>(File.ReadAllText(FilePath));
            if (data == null) return new SettingsData();
            data.musicVolume = Mathf.Clamp01(data.musicVolume);
            data.sfxVolume = Mathf.Clamp01(data.sfxVolume);
            return data;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"settings.json corrupto, se usan valores por defecto: {e.Message}");
            return new SettingsData();
        }
    }
}
