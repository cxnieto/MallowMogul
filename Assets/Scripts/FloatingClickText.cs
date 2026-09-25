using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class FloatingClickText : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private MarshmallowGame game;
    [SerializeField] private RectTransform layer;
    [SerializeField] private TMP_Text textPrefab;
    [SerializeField] private float riseDistance = 120f;
    [SerializeField, Min(0.05f)] private float duration = 0.8f;
    [SerializeField, Min(0f)] private float randomOffsetX = 30f;

    private readonly Stack<TMP_Text> pool = new Stack<TMP_Text>();

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(layer, eventData.position, eventData.pressEventCamera, out Vector2 local)) return;

        TMP_Text text = pool.Count > 0 ? pool.Pop() : Instantiate(textPrefab, layer);
        text.gameObject.SetActive(true);
        text.text = "+" + NumberFormatter.Format(game.ClickValue);

        Vector2 start = local + new Vector2(Random.Range(-randomOffsetX, randomOffsetX), 0f);
        StartCoroutine(Animate(text, start));
    }

    private IEnumerator Animate(TMP_Text text, Vector2 start)
    {
        RectTransform rect = text.rectTransform;

        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float k = t / duration;
            rect.localPosition = start + Vector2.up * (riseDistance * k);
            text.alpha = 1f - k * k;
            yield return null;
        }

        text.gameObject.SetActive(false);
        pool.Push(text);
    }
}
