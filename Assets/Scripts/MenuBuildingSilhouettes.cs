using UnityEngine;

public class MenuBuildingSilhouettes : MonoBehaviour
{
    [SerializeField] private GameObject[] slots;

    private void Start()
    {
        int[] counts = SaveSystem.Exists() ? SaveSystem.Load().buildingCounts : null;

        for (int i = 0; i < slots.Length; i++)
            slots[i].SetActive(counts != null && i < counts.Length && counts[i] > 0);
    }
}
