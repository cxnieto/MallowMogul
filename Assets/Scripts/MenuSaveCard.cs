using System;
using TMPro;
using UnityEngine;

public class MenuSaveCard : MonoBehaviour
{
    [SerializeField] private GameObject card;
    [SerializeField] private TMP_Text marshmallowsText;
    [SerializeField] private TMP_Text buildingsText;
    [SerializeField] private TMP_Text savedAgoText;

    private void Start()
    {
        if (!SaveSystem.Exists())
        {
            card.SetActive(false);
            return;
        }

        SaveData data = SaveSystem.Load();

        int buildings = 0;
        if (data.buildingCounts != null)
            foreach (int count in data.buildingCounts)
                buildings += Mathf.Max(0, count);

        marshmallowsText.text = $"{NumberFormatter.Format(Math.Max(0, data.marshmallows))} malvas";
        buildingsText.text = buildings == 1 ? "1 edificio" : $"{buildings} edificios";
        savedAgoText.text = FormatAgo(data.lastSaveUtcTicks);
        card.SetActive(true);
    }

    private static string FormatAgo(long ticks)
    {
        if (ticks <= 0 || ticks > DateTime.UtcNow.Ticks) return "";

        TimeSpan ago = DateTime.UtcNow - new DateTime(ticks, DateTimeKind.Utc);
        if (ago.TotalDays >= 1) return $"Guardado hace {(int)ago.TotalDays} d";
        if (ago.TotalHours >= 1) return $"Guardado hace {(int)ago.TotalHours} h {ago.Minutes} min";
        if (ago.TotalMinutes >= 1) return $"Guardado hace {ago.Minutes} min";
        return "Guardado hace un momento";
    }
}
