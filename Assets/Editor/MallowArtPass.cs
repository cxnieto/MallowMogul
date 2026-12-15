using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

public static class MallowArtPass
{
    private const string UiPath = "Assets/Sprites/UI/";
    private const string ExtraGlyphs = "ÁÉÍÓÚáéíóúÑñÜü¿¡·×";

    private static readonly Color Ink = new Color(0.17f, 0.11f, 0.2f);
    private static readonly Color Cream = new Color(1f, 0.957f, 0.89f);
    private static readonly Color Ember = new Color(1f, 0.54f, 0.24f);
    private static readonly Color Gold = new Color(1f, 0.79f, 0.29f);
    private static readonly Color Card = new Color(0.29f, 0.19f, 0.38f, 0.97f);
    private static readonly Color Panel = new Color(0.11f, 0.07f, 0.16f, 0.82f);
    private static readonly Color Dim = new Color(0.05f, 0.03f, 0.08f, 0.72f);

    private static readonly string[] PrimaryButtons = { "PlayButton", "CloseButton" };
    private static readonly string[] TitleTexts = { "MarshmallowsText", "ShopTitle", "BuildingsTitle" };
    private static readonly string[] BuildingIcons = { "toaster", "campfire", "factory", "cloud", "portal" };
    private static readonly string[] BuiltinSprites = { "UISprite", "Background", "InputFieldBackground", "Knob", "UIMask" };

    [MenuItem("Mallow Mogul/Apply Art Pass")]
    public static void Apply()
    {
        ImportSprites();
        TMP_FontAsset title = FontAsset("Assets/Fonts/Fredoka-SemiBold.ttf", "Assets/Fonts/Fredoka SDF.asset");
        TMP_FontAsset body = FontAsset("Assets/Fonts/Nunito-Bold.ttf", "Assets/Fonts/Nunito SDF.asset");

        StyleRowPrefab(title, body);
        StyleFloatingText(title);
        StyleScene("Assets/Scenes/Menu.unity", title, body, true);
        StyleScene("Assets/Scenes/Game.unity", title, body, false);
        AssetDatabase.SaveAssets();
        Debug.Log("Mallow Mogul art pass applied");
    }

    private static T Ensure<T>(Component owner) where T : Component =>
        owner.TryGetComponent(out T existing) ? existing : owner.gameObject.AddComponent<T>();

    private static Sprite Ui(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(UiPath + name + ".png");

    private static void ImportSprites()
    {
        foreach (string name in new[] { "ui_panel", "ui_button", "soft_dot", "bg_night", "logo" })
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(UiPath + name + ".png");
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.spriteBorder = name.StartsWith("ui_") ? new Vector4(30, 30, 30, 30) : Vector4.zero;
            importer.SaveAndReimport();
        }
    }

    private static TMP_FontAsset FontAsset(string fontPath, string assetPath)
    {
        var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
        if (existing != null) return existing;

        var font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
        TMP_FontAsset asset = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic);
        asset.name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
        AssetDatabase.CreateAsset(asset, assetPath);

        asset.atlasTextures[0].name = asset.name + " Atlas";
        AssetDatabase.AddObjectToAsset(asset.atlasTextures[0], asset);
        asset.material.name = asset.name + " Material";
        AssetDatabase.AddObjectToAsset(asset.material, asset);

        string glyphs = string.Concat(Enumerable.Range(32, 95).Select(c => (char)c)) + ExtraGlyphs;
        asset.TryAddCharacters(glyphs);
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        return asset;
    }

    private static bool IsUiSprite(Sprite sprite) =>
        sprite == null || BuiltinSprites.Contains(sprite.name) || sprite.name == "ui_panel" || sprite.name == "ui_button";

    private static void StyleButton(Button button, bool primary)
    {
        if (!(button.targetGraphic is Image image) || !IsUiSprite(image.sprite)) return;

        image.sprite = Ui("ui_button");
        image.type = Image.Type.Sliced;
        image.color = primary ? Ember : Card;

        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 0.93f, 0.85f);
        colors.pressedColor = new Color(0.82f, 0.78f, 0.82f);
        colors.selectedColor = Color.white;
        colors.disabledColor = new Color(0.55f, 0.52f, 0.6f, 0.6f);
        colors.fadeDuration = 0.08f;
        button.colors = colors;

        foreach (TMP_Text text in button.GetComponentsInChildren<TMP_Text>(true))
            text.color = text.name.Contains("Cost") && !primary ? Gold : primary ? Ink : Cream;
    }

    private static void StyleText(TMP_Text text, TMP_FontAsset title, TMP_FontAsset body)
    {
        bool big = text.fontSize >= 44f || TitleTexts.Contains(text.name);
        text.font = big ? title : body;
        text.fontSharedMaterial = text.font.material;
        if (text.GetComponentInParent<Button>(true) == null)
            text.color = text.name.Contains("Cost") ? Gold : Cream;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static RectTransform Child(Transform parent, string name, int siblingIndex)
    {
        Transform existing = parent.Find(name);
        if (existing != null) return (RectTransform)existing;

        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        go.transform.SetSiblingIndex(siblingIndex);
        return (RectTransform)go.transform;
    }

    private static void StyleScene(string path, TMP_FontAsset title, TMP_FontAsset body, bool menu)
    {
        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        Transform[] all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
        Transform Find(string name) => all.FirstOrDefault(t => t.name == name);

        Canvas canvas = all.Select(t => t.TryGetComponent(out Canvas c) ? c : null).First(c => c != null && c.isRootCanvas);
        if (Camera.main != null) Camera.main.backgroundColor = new Color(0.07f, 0.05f, 0.12f);

        Transform menuBackground = menu ? Find("Background") : null;
        RectTransform backdrop = menuBackground != null ? (RectTransform)menuBackground : Child(canvas.transform, "Backdrop", 0);
        Stretch(backdrop);
        Image backdropImage = Ensure<Image>(backdrop);
        backdropImage.sprite = Ui("bg_night");
        backdropImage.color = Color.white;
        backdropImage.type = Image.Type.Simple;
        backdropImage.raycastTarget = false;

        RectTransform embers = Child(canvas.transform, "Embers", backdrop.GetSiblingIndex() + 1);
        Stretch(embers);
        var field = Ensure<EmberField>(embers);
        var fieldSo = new SerializedObject(field);
        fieldSo.FindProperty("sprite").objectReferenceValue = Ui("soft_dot");
        fieldSo.ApplyModifiedPropertiesWithoutUndo();

        foreach (Button button in all.Select(t => t.TryGetComponent(out Button x) ? x : null).Where(b => b != null))
            StyleButton(button, PrimaryButtons.Contains(button.name));

        foreach (Image image in all.Select(t => t.TryGetComponent(out Image x) ? x : null).Where(i => i != null))
        {
            if (image.rectTransform == backdrop || image.TryGetComponent(out Button _) || image.GetComponentInParent<Button>(true) != null) continue;
            if (!IsUiSprite(image.sprite) || image.color.a < 0.05f) continue;
            if (image.GetComponentInParent<Slider>(true) != null || image.GetComponentInParent<Scrollbar>(true) != null) continue;

            RectTransform rect = image.rectTransform;
            if (rect.anchorMin == Vector2.zero && rect.anchorMax == Vector2.one && rect.parent == canvas.transform)
            {
                image.color = Dim;
                continue;
            }

            image.sprite = Ui("ui_panel");
            image.type = Image.Type.Sliced;
            image.color = Panel;
        }

        foreach (Slider slider in all.Select(t => t.TryGetComponent(out Slider x) ? x : null).Where(s => s != null))
        {
            foreach (Image image in slider.GetComponentsInChildren<Image>(true))
            {
                image.sprite = image.name == "Handle" ? Ui("soft_dot") : Ui("ui_button");
                image.type = image.name == "Handle" ? Image.Type.Simple : Image.Type.Sliced;
                image.color = image.name == "Fill" ? Ember : image.name == "Handle" ? Cream : Card;
            }
        }

        foreach (Scrollbar bar in all.Select(t => t.TryGetComponent(out Scrollbar x) ? x : null).Where(s => s != null))
        {
            if (bar.TryGetComponent(out Image track)) track.color = new Color(0, 0, 0, 0.25f);
            if (bar.handleRect != null && bar.handleRect.TryGetComponent(out Image handle))
            {
                handle.sprite = Ui("ui_button");
                handle.type = Image.Type.Sliced;
                handle.color = Card;
            }
        }

        foreach (TMP_Text text in all.Select(t => t.TryGetComponent(out TMP_Text x) ? x : null).Where(t => t != null))
            StyleText(text, title, body);

        foreach (Button button in all.Select(t => t.TryGetComponent(out Button x) ? x : null).Where(b => b != null))
        {
            Transform label = button.transform.Find("TitleText");
            if (label == null || !label.TryGetComponent(out TMP_Text text)) continue;
            text.enableAutoSizing = false;
            text.fontSize = 21f;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;
        }

        if (menu) PlaceLogo(Find("TitleText"));
        else WireGame(all, Find);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void PlaceLogo(Transform titleText)
    {
        if (titleText == null) return;

        RectTransform source = (RectTransform)titleText;
        RectTransform logo = Child(source.parent, "Logo", source.GetSiblingIndex());
        logo.anchorMin = source.anchorMin;
        logo.anchorMax = source.anchorMax;
        logo.pivot = source.pivot;
        logo.anchoredPosition = source.anchoredPosition + new Vector2(0f, 20f);
        logo.sizeDelta = new Vector2(820f, 820f * 320f / 1100f);

        Image image = Ensure<Image>(logo);
        image.sprite = Ui("logo");
        image.color = Color.white;
        image.preserveAspect = true;
        image.raycastTarget = false;
        titleText.gameObject.SetActive(false);
    }

    private static void WireGame(Transform[] all, System.Func<string, Transform> find)
    {
        MarshmallowGame game = all.Select(t => t.TryGetComponent(out MarshmallowGame x) ? x : null).First(g => g != null);
        var so = new SerializedObject(game);
        SerializedProperty buildings = so.FindProperty("buildings");
        for (int i = 0; i < buildings.arraySize && i < BuildingIcons.Length; i++)
        {
            buildings.GetArrayElementAtIndex(i).FindPropertyRelative("icon").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Sprites/{BuildingIcons[i]}.png");
        }
        so.ApplyModifiedPropertiesWithoutUndo();

        Transform button = find("MarshmallowButton");
        Transform layer = find("FloatingTextLayer");
        if (button == null || layer == null) return;

        var sparks = Ensure<UiSparks>(button);
        var sparksSo = new SerializedObject(sparks);
        sparksSo.FindProperty("layer").objectReferenceValue = layer;
        sparksSo.FindProperty("sprite").objectReferenceValue = Ui("soft_dot");
        sparksSo.FindProperty("perClick").intValue = 14;
        sparksSo.FindProperty("sizeRange").vector2Value = new Vector2(22f, 48f);
        sparksSo.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void StyleRowPrefab(TMP_FontAsset title, TMP_FontAsset body)
    {
        const string path = "Assets/Prefabs/BuildingRow.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);

        if (root.TryGetComponent(out Button button)) StyleButton(button, false);
        foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
        {
            text.font = text.name == "CountText" ? title : body;
            text.fontSharedMaterial = text.font.material;
            text.color = text.name == "CostText" ? Gold : text.name == "RateText" ? new Color(Cream.r, Cream.g, Cream.b, 0.7f) : Cream;
        }

        RectTransform icon = Child(root.transform, "Icon", 0);
        icon.anchorMin = icon.anchorMax = new Vector2(0f, 0.5f);
        icon.pivot = new Vector2(0f, 0.5f);
        icon.anchoredPosition = new Vector2(10f, 0f);
        icon.sizeDelta = new Vector2(66f, 66f);
        Image iconImage = Ensure<Image>(icon);
        iconImage.preserveAspect = true;
        iconImage.raycastTarget = false;

        Shift(root.transform, "NameText", 82f, 238f, 24f);
        Shift(root.transform, "CostText", 82f, 100f, 24f);
        Shift(root.transform, "RateText", 186f, 134f, 17f);

        var rowSo = new SerializedObject(root.GetComponent<BuildingRow>());
        rowSo.FindProperty("icon").objectReferenceValue = iconImage;
        rowSo.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }

    private static void Shift(Transform root, string name, float x, float width, float size)
    {
        Transform child = root.Find(name);
        if (child == null) return;

        var rect = (RectTransform)child;
        rect.anchoredPosition = new Vector2(x, rect.anchoredPosition.y);
        rect.sizeDelta = new Vector2(width, rect.sizeDelta.y);
        var text = child.GetComponent<TMP_Text>();
        text.fontSize = size;
        text.enableAutoSizing = false;
        text.overflowMode = TextOverflowModes.Ellipsis;
    }

    private static void StyleFloatingText(TMP_FontAsset title)
    {
        const string path = "Assets/Prefabs/FloatingText.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
        {
            text.font = title;
            text.fontSharedMaterial = title.material;
            text.color = Gold;
            text.fontSize = 52f;
        }
        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }
}
