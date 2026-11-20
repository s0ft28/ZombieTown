using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class PauseMenuBuilder
{
    static readonly Color Amber      = new Color32(0xE0, 0xA6, 0x3A, 255);
    static readonly Color AmberLight = new Color32(0xF2, 0xC3, 0x6B, 255);
    static readonly Color Cream      = new Color32(0xD8, 0xD2, 0xC4, 255);
    static readonly Color Border     = new Color32(0x3A, 0x3A, 0x38, 255);
    static readonly Color Muted      = new Color32(0xA8, 0xA2, 0x94, 255);

    [MenuItem("Tools/Build Zombie Pause Menu")]
    static void Build()
    {
        // Canvas (drawn on top of everything)
        var canvasGO = new GameObject("PauseCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(canvasGO, "Build Pause Menu");
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var pause = canvasGO.AddComponent<PauseMenu>();

        // Panel (this is what gets shown/hidden)
        var panel = new GameObject("Panel", typeof(RectTransform));
        panel.transform.SetParent(canvasGO.transform, false);
        Stretch((RectTransform)panel.transform);
        pause.panel = panel;

        // Dark overlay
        var dim = MakeImage("Dim", panel.transform, new Color(0.02f, 0.02f, 0.02f, 0.82f));
        Stretch(dim.rectTransform);

        // Title (shadow first, then main text)
        var shadow = MakeText("TitleShadow", panel.transform, "PAUSED", 96, new Color32(0x7A, 0x15, 0x11, 255));
        Center(shadow.rectTransform, 6, 316, 1000, 130);
        var title = MakeText("Title", panel.transform, "PAUSED", 96, new Color32(0xE8, 0xE2, 0xD2, 255));
        Center(title.rectTransform, 0, 322, 1000, 130);

        // Buttons
        var menu = new GameObject("Buttons", typeof(RectTransform), typeof(VerticalLayoutGroup));
        menu.transform.SetParent(panel.transform, false);
        Center((RectTransform)menu.transform, 0, -40, 560, 380);
        var vlg = menu.GetComponent<VerticalLayoutGroup>();
        vlg.spacing = 20;
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = false;
        vlg.childForceExpandHeight = false;

        Button resume  = MakeButton("Resume", menu.transform);
        Button restart = MakeButton("Restart", menu.transform);
        Button main    = MakeButton("Main Menu", menu.transform);
        Button quit    = MakeButton("Quit", menu.transform);
        pause.firstButton = resume;

        UnityEventTools.AddPersistentListener(resume.onClick, pause.Resume);
        UnityEventTools.AddPersistentListener(restart.onClick, pause.Restart);
        UnityEventTools.AddPersistentListener(main.onClick, pause.MainMenu);
        UnityEventTools.AddPersistentListener(quit.onClick, pause.Quit);

        // Hint
        var hint = MakeText("Hint", panel.transform, "ESC  RESUME", 20, Muted);
        hint.alignment = TextAlignmentOptions.Center;
        Center(hint.rectTransform, 0, -420, 600, 40);

        // EventSystem (only if the scene has none)
        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            var esGO = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            esGO.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            esGO.AddComponent<StandaloneInputModule>();
#endif
        }

        // Hidden by default, PauseMenu.Awake() also does this at runtime
        panel.SetActive(false);

        Selection.activeGameObject = canvasGO;
    }

    static Button MakeButton(string label, Transform parent)
    {
        var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
        go.transform.SetParent(parent, false);

        var le = go.GetComponent<LayoutElement>();
        le.preferredWidth = 560;
        le.preferredHeight = 80;

        var borderImg = go.GetComponent<Image>();
        borderImg.color = Color.white;

        var btn = go.GetComponent<Button>();
        btn.targetGraphic = borderImg;
        var colors = btn.colors;
        colors.normalColor      = Border;
        colors.highlightedColor = Amber;
        colors.selectedColor    = Amber;
        colors.pressedColor     = AmberLight;
        colors.fadeDuration     = 0f; // keep 0, the game is paused (timeScale 0)
        btn.colors = colors;

        var fill = MakeImage("Fill", go.transform, new Color(0.04f, 0.04f, 0.04f, 0.9f));
        Stretch(fill.rectTransform);
        fill.rectTransform.offsetMin = new Vector2(3, 3);
        fill.rectTransform.offsetMax = new Vector2(-3, -3);

        var text = MakeText("Label", go.transform, label.ToUpper(), 36, Cream);
        text.alignment = TextAlignmentOptions.MidlineLeft;
        Stretch(text.rectTransform);
        text.rectTransform.offsetMin = new Vector2(40, 0);
        text.rectTransform.offsetMax = new Vector2(-20, 0);

        return btn;
    }

    static Image MakeImage(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    static TextMeshProUGUI MakeText(string name, Transform parent, string text, float size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var t = go.GetComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = TextAlignmentOptions.Center;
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

    // x, y measured from the screen center
    static void Center(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);
    }
}