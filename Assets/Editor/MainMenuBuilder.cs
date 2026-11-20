using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class MainMenuBuilder
{
    static readonly Color Amber      = new Color32(0xE0, 0xA6, 0x3A, 255);
    static readonly Color AmberLight = new Color32(0xF2, 0xC3, 0x6B, 255);
    static readonly Color Cream      = new Color32(0xD8, 0xD2, 0xC4, 255);
    static readonly Color Border     = new Color32(0x3A, 0x3A, 0x38, 255);
    static readonly Color Muted      = new Color32(0xA8, 0xA2, 0x94, 255);

    [MenuItem("Tools/Build Zombie Main Menu")]
    static void Build()
    {
        // Canvas
        var canvasGO = new GameObject("MainMenuCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(canvasGO, "Build Main Menu");
        canvasGO.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        Transform root = canvasGO.transform;

        Sprite circle = GetSoftCircle();

        // Background layers
        Stretch(MakeImage("Background", root, new Color32(0x16, 0x17, 0x15, 255)).rectTransform);
        TopLeft(MakeImage("LampGlow", root, new Color(1f, 0.69f, 0.28f, 0.30f), circle).rectTransform, 1250, -300, 900, 900);
        var blood = new Color(0.47f, 0.06f, 0.05f, 0.6f);
        TopLeft(MakeImage("Blood1", root, blood, circle).rectTransform, 1360, 560, 420, 300);
        TopLeft(MakeImage("Blood2", root, blood, circle).rectTransform, 1000, 180, 240, 160);
        TopLeft(MakeImage("Blood3", root, blood, circle).rectTransform, 1600, 220, 200, 140);
        TopLeft(MakeImage("LeftShade", root, new Color(0, 0, 0, 0.55f)).rectTransform, 0, 0, 1100, 1080);

        // Title (shadow first, then main text)
        var shadow = MakeText("TitleShadow", root, "DEAD\nSTREETS", 128, new Color32(0x7A, 0x15, 0x11, 255));
        TopLeft(shadow.rectTransform, 148, 138, 1000, 340);
        var title = MakeText("Title", root, "DEAD\nSTREETS", 128, new Color32(0xE8, 0xE2, 0xD2, 255));
        TopLeft(title.rectTransform, 140, 130, 1000, 340);

        // Buttons
        var menu = new GameObject("Buttons", typeof(RectTransform), typeof(VerticalLayoutGroup));
        menu.transform.SetParent(root, false);
        TopLeft((RectTransform)menu.transform, 140, 560, 560, 380);
        var vlg = menu.GetComponent<VerticalLayoutGroup>();
        vlg.spacing = 20;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = false;
        vlg.childForceExpandHeight = false;

        Button cont    = MakeButton("Continue", menu.transform);
        Button newGame = MakeButton("New Game", menu.transform);
        MakeButton("Options", menu.transform);
        Button quit    = MakeButton("Quit", menu.transform);

        // Footer
        var hint = MakeText("Hint", root, "UP / DOWN  SELECT     ENTER  CONFIRM", 20, Muted);
        BottomLeft(hint.rectTransform, 140, 56, 900, 40);
        var version = MakeText("Version", root, "v0.1.0", 20, Muted);
        version.alignment = TextAlignmentOptions.BottomRight;
        BottomRight(version.rectTransform, 80, 56, 300, 40);

        // Controller + button events
        var controller = new GameObject("MenuController").AddComponent<MainMenu>();
        UnityEventTools.AddPersistentListener(newGame.onClick, controller.NewGame);
        UnityEventTools.AddPersistentListener(quit.onClick, controller.Quit);

        // EventSystem
        var es = Object.FindFirstObjectByType<EventSystem>();
        if (es == null)
        {
            var esGO = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            esGO.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            esGO.AddComponent<StandaloneInputModule>();
#endif
            es = esGO.GetComponent<EventSystem>();
        }
        es.firstSelectedGameObject = cont.gameObject;

        Selection.activeGameObject = canvasGO;
    }

    static Button MakeButton(string label, Transform parent)
    {
        var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
        go.transform.SetParent(parent, false);

        var le = go.GetComponent<LayoutElement>();
        le.preferredWidth = 560;
        le.preferredHeight = 80;

        // Border = the button's own image, tinted by the Button colors
        var borderImg = go.GetComponent<Image>();
        borderImg.color = Color.white;

        var btn = go.GetComponent<Button>();
        btn.targetGraphic = borderImg;
        var colors = btn.colors;
        colors.normalColor      = Border;
        colors.highlightedColor = Amber;
        colors.selectedColor    = Amber;
        colors.pressedColor     = AmberLight;
        colors.fadeDuration     = 0.05f;
        btn.colors = colors;

        // Dark fill, inset 3px
        var fill = MakeImage("Fill", go.transform, new Color(0.04f, 0.04f, 0.04f, 0.7f));
        Stretch(fill.rectTransform);
        fill.rectTransform.offsetMin = new Vector2(3, 3);
        fill.rectTransform.offsetMax = new Vector2(-3, -3);

        // Label
        var text = MakeText("Label", go.transform, label.ToUpper(), 36, Cream);
        text.alignment = TextAlignmentOptions.MidlineLeft;
        Stretch(text.rectTransform);
        text.rectTransform.offsetMin = new Vector2(40, 0);
        text.rectTransform.offsetMax = new Vector2(-20, 0);

        return btn;
    }

    static Image MakeImage(string name, Transform parent, Color color, Sprite sprite = null)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    static Sprite GetSoftCircle()
{
    const string path = "Assets/Sprites/SoftCircle.png";
    var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
    if (existing != null) return existing;

    const int size = 256;
    var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
    var center = new Vector2(size / 2f, size / 2f);

    for (int y = 0; y < size; y++)
    {
        for (int x = 0; x < size; x++)
        {
            float d = Vector2.Distance(new Vector2(x, y), center) / (size / 2f);
            float a = Mathf.Clamp01(1f - d);
            a *= a; // smoother falloff
            tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
        }
    }
    tex.Apply();

    System.IO.Directory.CreateDirectory("Assets/Sprites");
    System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
    Object.DestroyImmediate(tex);

    AssetDatabase.ImportAsset(path);
    var importer = (TextureImporter)AssetImporter.GetAtPath(path);
    importer.textureType = TextureImporterType.Sprite;
    importer.alphaIsTransparency = true;
    importer.SaveAndReimport();

    return AssetDatabase.LoadAssetAtPath<Sprite>(path);
}

    static TextMeshProUGUI MakeText(string name, Transform parent, string text, float size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var t = go.GetComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = TextAlignmentOptions.TopLeft;
        t.raycastTarget = false;
        return t;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // x, y measured from the top-left corner (same as the mockup)
    static void TopLeft(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
    }

    static void BottomLeft(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0, 0);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);
    }

    static void BottomRight(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1, 0);
        rt.anchoredPosition = new Vector2(-x, y);
        rt.sizeDelta = new Vector2(w, h);
    }
}