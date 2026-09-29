using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class BuildingShowcase : MonoBehaviour
{
    [Serializable]
    private class Slot
    {
        public RectTransform root;
        public TMP_Text countText;
    }

    [SerializeField] private MarshmallowGame game;
    [SerializeField] private Slot[] slots;
    [SerializeField, Min(1f)] private float popScale = 1.25f;
    [SerializeField, Min(0.01f)] private float popDuration = 0.25f;

    private int[] shownLevels;

    private void OnEnable() => game.Changed += Refresh;

    private void OnDisable() => game.Changed -= Refresh;

    private void Start()
    {
        shownLevels = new int[slots.Length];
        for (int i = 0; i < slots.Length; i++)
        {
            shownLevels[i] = LevelAt(i);
            Apply(i);
        }
    }

    private void Refresh()
    {
        if (shownLevels == null) return;

        for (int i = 0; i < slots.Length; i++)
        {
            int level = LevelAt(i);
            if (level == shownLevels[i]) continue;

            bool bought = level > shownLevels[i];
            shownLevels[i] = level;
            Apply(i);
            if (bought) StartCoroutine(Pop(slots[i].root));
        }
    }

    private int LevelAt(int index) => index < game.Buildings.Count ? game.Buildings[index].Upgrade.Level : 0;

    private void Apply(int index)
    {
        Slot slot = slots[index];
        slot.root.gameObject.SetActive(shownLevels[index] > 0);
        if (slot.countText != null) slot.countText.text = $"x{shownLevels[index]}";
    }

    private IEnumerator Pop(RectTransform target)
    {
        for (float t = 0f; t < popDuration; t += Time.deltaTime)
        {
            float k = Mathf.Sin(t / popDuration * Mathf.PI);
            target.localScale = Vector3.one * Mathf.Lerp(1f, popScale, k);
            yield return null;
        }

        target.localScale = Vector3.one;
    }
}
