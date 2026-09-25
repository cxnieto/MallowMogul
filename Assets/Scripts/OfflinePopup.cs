using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OfflinePopup : MonoBehaviour
{
    [SerializeField] private MarshmallowGame game;
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Button closeButton;

    private void Awake()
    {
        closeButton.onClick.AddListener(() => panel.SetActive(false));
        panel.SetActive(false);
    }

    private void Start()
    {
        if (game.OfflineEarnings < 1) return;

        messageText.text = $"Mientras no estabas ({FormatTime(game.OfflineTime)})\nganaste {NumberFormatter.Format(game.OfflineEarnings)} malvas";
        panel.SetActive(true);
    }

    private static string FormatTime(TimeSpan time)
    {
        if (time.TotalHours >= 1) return $"{(int)time.TotalHours} h {time.Minutes} min";
        if (time.TotalMinutes >= 1) return $"{time.Minutes} min {time.Seconds} s";
        return $"{time.Seconds} s";
    }
}
