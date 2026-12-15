using UnityEngine;
using UnityEngine.UI;

public static class Affordance
{
    public static void Apply(Selectable selectable, bool affordable)
    {
        selectable.interactable = affordable;
        if (!selectable.TryGetComponent(out CanvasGroup group))
            group = selectable.gameObject.AddComponent<CanvasGroup>();
        group.alpha = affordable ? 1f : 0.5f;
    }
}
