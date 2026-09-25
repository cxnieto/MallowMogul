using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class MarshmallowGlow : MonoBehaviour
{
    private static readonly int GlowStrengthId = Shader.PropertyToID("_GlowStrength");

    [SerializeField] private MarshmallowGame game;
    [SerializeField] private Material glowMaterial;
    [SerializeField, Range(0f, 1f)] private float baseStrength = 0.2f;
    [SerializeField, Range(0f, 1f)] private float strengthPerLevel = 0.15f;

    private Material instance;

    private void Awake()
    {
        instance = new Material(glowMaterial);
        GetComponent<Image>().material = instance;
    }

    private void OnEnable() => game.Changed += Refresh;

    private void OnDisable() => game.Changed -= Refresh;

    private void Start() => Refresh();

    private void OnDestroy()
    {
        if (instance != null) Destroy(instance);
    }

    private void Refresh()
    {
        float strength = Mathf.Clamp01(baseStrength + strengthPerLevel * game.ValueUpgrade.Level);
        instance.SetFloat(GlowStrengthId, strength);
    }
}
