using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class EmberField : MonoBehaviour
{
    [SerializeField] private Sprite sprite;
    [SerializeField, Min(1)] private int count = 28;
    [SerializeField] private Color colorA = new Color(1f, 0.6f, 0.25f, 0.8f);
    [SerializeField] private Color colorB = new Color(1f, 0.85f, 0.5f, 0.6f);
    [SerializeField] private Vector2 sizeRange = new Vector2(6f, 16f);
    [SerializeField] private Vector2 riseRange = new Vector2(25f, 70f);
    [SerializeField, Range(0f, 1f)] private float originX = 0.35f;
    [SerializeField, Min(0f)] private float spreadX = 0.35f;

    private RectTransform area;
    private RectTransform[] embers;
    private Image[] images;
    private float[] speed;
    private float[] phase;

    private void Start()
    {
        area = (RectTransform)transform;
        embers = new RectTransform[count];
        images = new Image[count];
        speed = new float[count];
        phase = new float[count];

        for (int i = 0; i < count; i++)
        {
            var go = new GameObject("Ember", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            embers[i] = (RectTransform)go.transform;
            embers[i].anchorMin = embers[i].anchorMax = Vector2.zero;
            images[i] = go.GetComponent<Image>();
            images[i].sprite = sprite;
            images[i].raycastTarget = false;
            Respawn(i, Random.value);
        }
    }

    private void Respawn(int i, float height)
    {
        Rect rect = area.rect;
        float x = rect.width * Mathf.Clamp01(originX + (Random.value - 0.5f) * 2f * spreadX);
        embers[i].anchoredPosition = new Vector2(x, rect.height * height * 0.8f);
        embers[i].sizeDelta = Vector2.one * Random.Range(sizeRange.x, sizeRange.y);
        images[i].color = Color.Lerp(colorA, colorB, Random.value);
        speed[i] = Random.Range(riseRange.x, riseRange.y);
        phase[i] = Random.value * 10f;
    }

    private void Update()
    {
        if (embers == null) return;
        float h = area.rect.height;
        float dt = Time.unscaledDeltaTime;

        for (int i = 0; i < embers.Length; i++)
        {
            Vector2 p = embers[i].anchoredPosition;
            p.y += speed[i] * dt;
            p.x += Mathf.Sin(Time.unscaledTime * 1.3f + phase[i]) * 12f * dt;
            embers[i].anchoredPosition = p;

            float k = p.y / (h * 0.8f);
            Color c = images[i].color;
            c.a = Mathf.Clamp01(1f - k) * 0.9f;
            images[i].color = c;
            if (k >= 1f) Respawn(i, 0f);
        }
    }
}
