using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuildingRow : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text countText;
    [SerializeField] private TMP_Text costText;
    [SerializeField] private TMP_Text rateText;

    public Button Button => button;

    public void Show(string displayName, int count, string cost, string rate, bool affordable)
    {
        nameText.text = displayName;
        countText.text = count.ToString();
        costText.text = $"{cost} malvas";
        rateText.text = $"+{rate}/s c/u";
        button.interactable = affordable;
    }
}
