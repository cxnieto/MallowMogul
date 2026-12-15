using System.Collections.Generic;
using UnityEngine;

public class BuildingShopView : MonoBehaviour
{
    [SerializeField] private MarshmallowGame game;
    [SerializeField] private BuildingRow rowPrefab;
    [SerializeField] private Transform content;

    private readonly List<BuildingRow> rows = new List<BuildingRow>();

    private void OnEnable() => game.Changed += Refresh;

    private void OnDisable() => game.Changed -= Refresh;

    private void Start()
    {
        for (int i = 0; i < game.Buildings.Count; i++)
        {
            BuildingRow row = Instantiate(rowPrefab, content);
            int index = i;
            row.Button.onClick.AddListener(() => game.BuyBuilding(index));
            rows.Add(row);
        }

        Refresh();
    }

    private void Refresh()
    {
        for (int i = 0; i < rows.Count; i++)
        {
            Building building = game.Buildings[i];
            rows[i].Show(
                building.DisplayName,
                building.Upgrade.Level,
                NumberFormatter.Format(building.Upgrade.Cost),
                NumberFormatter.Format(building.BasePerSecond * game.ValueMultiplier),
                game.CanAfford(building.Upgrade),
                building.Icon);
        }
    }
}
