using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoClickerView : MonoBehaviour
{
    [SerializeField] private MarshmallowGame game;
    [SerializeField] private RectTransform cursorPrefab;
    [SerializeField, Min(1f)] private float radius = 220f;
    [SerializeField] private float rotationSpeed = 12f;
    [SerializeField, Min(1)] private int maxVisibleCursors = 40;
    [SerializeField] private float pokeDistance = 25f;
    [SerializeField, Min(0.01f)] private float pokeDuration = 0.15f;

    private readonly List<RectTransform> cursors = new List<RectTransform>();
    private readonly List<Vector2> basePositions = new List<Vector2>();
    private Coroutine pokeRoutine;

    private void OnEnable()
    {
        game.Changed += SyncCursors;
        game.AutoClicked += Poke;
    }

    private void OnDisable()
    {
        game.Changed -= SyncCursors;
        game.AutoClicked -= Poke;
    }

    private void Start() => SyncCursors();

    private void Update()
    {
        transform.Rotate(0f, 0f, -rotationSpeed * Time.deltaTime);
    }

    private void SyncCursors()
    {
        int target = Mathf.Min(game.AutoClickerUpgrade.Level, maxVisibleCursors);
        if (target <= cursors.Count) return;

        while (cursors.Count < target)
            cursors.Add(Instantiate(cursorPrefab, transform));

        Layout();
    }

    private void Layout()
    {
        basePositions.Clear();

        for (int i = 0; i < cursors.Count; i++)
        {
            float angle = 360f * i / cursors.Count;
            float rad = angle * Mathf.Deg2Rad;
            Vector2 position = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * radius;

            cursors[i].anchoredPosition = position;
            cursors[i].localRotation = Quaternion.Euler(0f, 0f, angle + 90f);
            basePositions.Add(position);
        }
    }

    private void Poke()
    {
        if (cursors.Count == 0) return;
        if (pokeRoutine != null) StopCoroutine(pokeRoutine);
        pokeRoutine = StartCoroutine(PokeRoutine());
    }

    private IEnumerator PokeRoutine()
    {
        for (float t = 0f; t < pokeDuration; t += Time.deltaTime)
        {
            SetInset(Mathf.Sin(t / pokeDuration * Mathf.PI) * pokeDistance);
            yield return null;
        }

        SetInset(0f);
        pokeRoutine = null;
    }

    private void SetInset(float inset)
    {
        float scale = (radius - inset) / radius;

        for (int i = 0; i < cursors.Count; i++)
            cursors[i].anchoredPosition = basePositions[i] * scale;
    }
}
