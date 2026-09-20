using System.Collections;
using UnityEngine;

[RequireComponent(typeof(UnityEngine.UI.Button))]
public class PunchScale : MonoBehaviour
{
    [SerializeField, Range(0.5f, 1f)] private float pressedScale = 0.92f;
    [SerializeField, Min(0.01f)] private float duration = 0.1f;

    private Vector3 originalScale;
    private Coroutine routine;

    private void Awake()
    {
        originalScale = transform.localScale;
        GetComponent<UnityEngine.UI.Button>().onClick.AddListener(Play);
    }

    private void Play()
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(PlayRoutine());
    }

    private IEnumerator PlayRoutine()
    {
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float k = Mathf.Sin(t / duration * Mathf.PI);
            transform.localScale = originalScale * Mathf.Lerp(1f, pressedScale, k);
            yield return null;
        }

        transform.localScale = originalScale;
        routine = null;
    }
}
