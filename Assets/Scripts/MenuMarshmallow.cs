using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class MenuMarshmallow : MonoBehaviour
{
    private static readonly int GlowStrengthId = Shader.PropertyToID("_GlowStrength");
    private static readonly int GoldId = Shader.PropertyToID("_Gold");

    [SerializeField] private Material glowMaterial;
    [SerializeField, Range(0f, 1f)] private float baseStrength = 0.2f;
    [SerializeField, Range(0f, 1f)] private float strengthPerLevel = 0.15f;
    [SerializeField, Min(1)] private int goldFromLevel = 1;
    [SerializeField, Min(0f)] private float bobHeight = 12f;
    [SerializeField, Min(0f)] private float bobSpeed = 1.5f;

    private Material instance;
    private RectTransform rect;
    private Vector2 basePosition;

    private void Awake()
    {
        rect = (RectTransform)transform;
        instance = new Material(glowMaterial);
        GetComponent<Image>().material = instance;
    }

    private void Start()
    {
        int valueLevel = SaveSystem.Exists() ? Mathf.Max(0, SaveSystem.Load().valueLevel) : 0;
        instance.SetFloat(GlowStrengthId, Mathf.Clamp01(baseStrength + strengthPerLevel * valueLevel));
        instance.SetFloat(GoldId, valueLevel >= goldFromLevel ? 1f : 0f);
        basePosition = rect.anchoredPosition;
    }

    private void Update()
    {
        rect.anchoredPosition = basePosition + Vector2.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
    }

    private void OnDestroy()
    {
        if (instance != null) Destroy(instance);
    }
}
