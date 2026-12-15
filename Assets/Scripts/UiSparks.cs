using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UiSparks : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private RectTransform layer;
    [SerializeField] private Sprite sprite;
    [SerializeField] private Color[] colors = { new Color(1f, 0.79f, 0.29f), new Color(1f, 0.95f, 0.85f), new Color(1f, 0.54f, 0.24f) };
    [SerializeField, Min(1)] private int perClick = 14;
    [SerializeField] private Vector2 speedRange = new Vector2(250f, 650f);
    [SerializeField] private Vector2 sizeRange = new Vector2(22f, 48f);
    [SerializeField] private float gravity = 1400f;
    [SerializeField, Min(0.05f)] private float lifetime = 0.6f;

    private struct Spark
    {
        public RectTransform rect;
        public Image image;
        public Vector2 velocity;
        public float age;
        public float size;
    }

    private readonly List<Spark> live = new List<Spark>();
    private readonly Stack<Image> pool = new Stack<Image>();

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || layer == null) return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(layer, eventData.position, eventData.pressEventCamera, out Vector2 local)) return;
        Burst(local, perClick);
    }

    public void Burst(Vector2 local, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Image image = pool.Count > 0 ? pool.Pop() : Create();
            image.gameObject.SetActive(true);
            image.color = colors[Random.Range(0, colors.Length)];

            float angle = Random.Range(20f, 160f) * Mathf.Deg2Rad;
            var spark = new Spark
            {
                rect = image.rectTransform,
                image = image,
                velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(speedRange.x, speedRange.y),
                size = Random.Range(sizeRange.x, sizeRange.y)
            };
            spark.rect.anchoredPosition = local;
            live.Add(spark);
        }
    }

    private Image Create()
    {
        var go = new GameObject("Spark", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(layer, false);
        var image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = false;
        return image;
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;
        for (int i = live.Count - 1; i >= 0; i--)
        {
            Spark spark = live[i];
            spark.age += dt;
            float k = spark.age / lifetime;
            if (k >= 1f)
            {
                spark.image.gameObject.SetActive(false);
                pool.Push(spark.image);
                live.RemoveAt(i);
                continue;
            }

            spark.velocity.y -= gravity * dt;
            spark.rect.anchoredPosition += spark.velocity * dt;
            spark.rect.sizeDelta = Vector2.one * (spark.size * (1f - k * 0.6f));
            Color color = spark.image.color;
            color.a = 1f - k * k;
            spark.image.color = color;
            live[i] = spark;
        }
    }
}
