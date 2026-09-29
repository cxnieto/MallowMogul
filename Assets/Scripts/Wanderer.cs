using System.Collections;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class Wanderer : MonoBehaviour
{
    [SerializeField] private RectTransform area;
    [SerializeField] private Vector2 margin = new Vector2(80f, 100f);
    [SerializeField, Min(1f)] private float speed = 120f;
    [SerializeField] private Vector2 waitRange = new Vector2(0.5f, 2.5f);
    [SerializeField, Min(0f)] private float bobHeight = 10f;
    [SerializeField, Min(0f)] private float bobFrequency = 8f;
    [SerializeField, Min(0f)] private float tiltAngle = 6f;
    [SerializeField] private bool spriteFacesRight = true;

    private RectTransform rect;
    private float baseScaleX;

    private IEnumerator Start()
    {
        rect = (RectTransform)transform;
        baseScaleX = Mathf.Abs(rect.localScale.x);
        Vector2 position = rect.localPosition;

        while (true)
        {
            Vector2 target = RandomPoint();
            Face(target.x - position.x);

            for (float t = 0f; (target - position).sqrMagnitude > 1f; t += Time.deltaTime)
            {
                position = Vector2.MoveTowards(position, target, speed * Time.deltaTime);
                float wave = Mathf.Sin(t * bobFrequency);
                rect.localPosition = position + Vector2.up * (Mathf.Abs(wave) * bobHeight);
                rect.localRotation = Quaternion.Euler(0f, 0f, wave * tiltAngle);
                yield return null;
            }

            rect.localPosition = position;
            rect.localRotation = Quaternion.identity;
            yield return new WaitForSeconds(Random.Range(waitRange.x, waitRange.y));
        }
    }

    private Vector2 RandomPoint()
    {
        Rect r = area.rect;
        float x = Random.Range(r.xMin + margin.x, Mathf.Max(r.xMin + margin.x, r.xMax - margin.x));
        float y = Random.Range(r.yMin + margin.y, Mathf.Max(r.yMin + margin.y, r.yMax - margin.y));
        return new Vector2(x, y);
    }

    private void Face(float directionX)
    {
        if (Mathf.Approximately(directionX, 0f)) return;

        bool goingRight = directionX > 0f;
        float sign = goingRight == spriteFacesRight ? 1f : -1f;
        Vector3 scale = rect.localScale;
        rect.localScale = new Vector3(baseScaleX * sign, scale.y, scale.z);
    }
}
