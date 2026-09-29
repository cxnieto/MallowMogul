using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class MarshmallowGlow : MonoBehaviour
{
    private static readonly int GlowStrengthId = Shader.PropertyToID("_GlowStrength");
    private static readonly int GoldId = Shader.PropertyToID("_Gold");

    [SerializeField] private MarshmallowGame game;
    [SerializeField] private Material glowMaterial;
    [SerializeField, Range(0f, 1f)] private float baseStrength = 0.2f;
    [SerializeField, Range(0f, 1f)] private float strengthPerLevel = 0.15f;
    [SerializeField, Min(1)] private int goldFromLevel = 1;
    [SerializeField, Min(0.01f)] private float goldFadeDuration = 0.6f;

    private Material instance;
    private float gold;
    private float goldTarget;
    private Coroutine goldRoutine;

    private void Awake()
    {
        instance = new Material(glowMaterial);
        GetComponent<Image>().material = instance;
    }

    private void OnEnable() => game.Changed += Refresh;

    private void OnDisable() => game.Changed -= Refresh;

    private void Start()
    {
        goldTarget = TargetGold();
        gold = goldTarget;
        instance.SetFloat(GoldId, gold);
        Refresh();
    }

    private void OnDestroy()
    {
        if (instance != null) Destroy(instance);
    }

    private float TargetGold() => game.ValueUpgrade.Level >= goldFromLevel ? 1f : 0f;

    private void Refresh()
    {
        float strength = Mathf.Clamp01(baseStrength + strengthPerLevel * game.ValueUpgrade.Level);
        instance.SetFloat(GlowStrengthId, strength);

        float target = TargetGold();
        if (Mathf.Approximately(target, goldTarget)) return;

        goldTarget = target;
        if (goldRoutine != null) StopCoroutine(goldRoutine);
        goldRoutine = StartCoroutine(FadeGold(target));
    }

    private IEnumerator FadeGold(float target)
    {
        float start = gold;

        for (float t = 0f; t < goldFadeDuration; t += Time.deltaTime)
        {
            gold = Mathf.Lerp(start, target, t / goldFadeDuration);
            instance.SetFloat(GoldId, gold);
            yield return null;
        }

        gold = target;
        instance.SetFloat(GoldId, gold);
        goldRoutine = null;
    }
}
