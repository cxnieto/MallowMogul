using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class FallingMarshmallows : MonoBehaviour
{
    private struct Piece
    {
        public RectTransform rect;
        public float size;
        public float speed;
        public float spin;
    }

    [SerializeField] private Sprite sprite;
    [SerializeField, Min(1)] private int count = 14;
    [SerializeField] private Vector2 sizeRange = new Vector2(40f, 90f);
    [SerializeField] private Vector2 speedRange = new Vector2(30f, 70f);
    [SerializeField] private Vector2 spinRange = new Vector2(-40f, 40f);
    [SerializeField] private Color color = new Color(1f, 1f, 1f, 0.25f);

    private RectTransform area;
    private Piece[] pieces;
    private bool placed;

    private void Start()
    {
        area = (RectTransform)transform;
        pieces = new Piece[count];

        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("FallingMarshmallow", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(area, false);

            Image image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.preserveAspect = true;
            image.raycastTarget = false;

            pieces[i].rect = (RectTransform)go.transform;
        }
    }

    private void Update()
    {
        if (pieces == null) return;

        Rect r = area.rect;

        if (!placed)
        {
            if (r.width <= 0f || r.height <= 0f) return;
            for (int i = 0; i < pieces.Length; i++)
                Respawn(ref pieces[i], r, Random.Range(r.yMin, r.yMax));
            placed = true;
        }

        float dt = Time.deltaTime;
        for (int i = 0; i < pieces.Length; i++)
        {
            ref Piece p = ref pieces[i];
            Vector3 position = p.rect.localPosition;
            position.y -= p.speed * dt;

            if (position.y < r.yMin - p.size * 0.5f)
            {
                Respawn(ref p, r, r.yMax + p.size * 0.5f);
                continue;
            }

            p.rect.localPosition = position;
            p.rect.Rotate(0f, 0f, p.spin * dt);
        }
    }

    private void Respawn(ref Piece p, Rect r, float y)
    {
        p.size = Random.Range(sizeRange.x, sizeRange.y);
        p.speed = Random.Range(speedRange.x, speedRange.y);
        p.spin = Random.Range(spinRange.x, spinRange.y);
        p.rect.sizeDelta = new Vector2(p.size, p.size);
        p.rect.localPosition = new Vector3(Random.Range(r.xMin, r.xMax), y, 0f);
        p.rect.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
    }
}
