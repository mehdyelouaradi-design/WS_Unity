//COUSIN Pierre
#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class GameSpeedUIBuilder
{
    private static readonly Color BarColor = new Color(0.07f, 0.10f, 0.15f, 0.95f);
    private static readonly Color ButtonColor = new Color(0.16f, 0.20f, 0.27f, 1f);

    [MenuItem("GameObject/UI/Game Speed Panel", false, 2100)]
    private static void Create(MenuCommand command)
    {
        Transform parent = EnsureCanvas(command.context as GameObject);

        
        RectTransform root = NewRect("GameSpeedUI", parent);
        root.anchorMin = root.anchorMax = root.pivot = new Vector2(0f, 1f);
        root.anchoredPosition = new Vector2(20f, -20f);
        Setup(root.gameObject.AddComponent<VerticalLayoutGroup>(), 0, 8f, TextAnchor.UpperLeft);
        var fitter = root.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        
        RectTransform bar = NewRect("TopBar", root);
        bar.gameObject.AddComponent<Image>().color = BarColor;
        Setup(bar.gameObject.AddComponent<HorizontalLayoutGroup>(), 10, 8f, TextAnchor.MiddleLeft);

        TMP_Text timer = AddText(bar, "00:00", 24, TextAlignmentOptions.Left);
        var timerLayout = timer.gameObject.AddComponent<LayoutElement>();
        timerLayout.minWidth = timerLayout.preferredWidth = 80f;
        timerLayout.minHeight = timerLayout.preferredHeight = 40f;

        Button pause       = NewButton("Pause",       bar, "II", new Vector2(44, 40), out TMP_Text pauseLabel);
        Button speedMenu   = NewButton("SpeedMenu",   bar, "...", new Vector2(44, 40), out _);
        Button exit        = NewButton("Exit",        bar, "X",  new Vector2(44, 40), out _);

        // --- Panneau « Vitesse de jeu » ---
        RectTransform panel = NewRect("SpeedPanel", root);
        panel.gameObject.AddComponent<Image>().color = BarColor;
        Setup(panel.gameObject.AddComponent<VerticalLayoutGroup>(), 12, 8f, TextAnchor.UpperLeft);

        AddText(panel, "Vitesse de jeu", 22, TextAlignmentOptions.Left);

        RectTransform row = NewRect("SpeedButtons", panel);
        Setup(row.gameObject.AddComponent<HorizontalLayoutGroup>(), 0, 8f, TextAnchor.MiddleLeft);

        Vector2 speedSize = new Vector2(64, 40);
        Button half   = NewButton("Speed_Half",   row, "\u00D70.5", speedSize, out _);
        Button normal = NewButton("Speed_Normal", row, "\u00D71",   speedSize, out _);
        Button dbl    = NewButton("Speed_Double", row, "\u00D72",   speedSize, out _);
        Button max    = NewButton("Speed_Max",    row, "Max",       speedSize, out _);

       
        root.gameObject.AddComponent<GameSpeedController>();
        var ui = root.gameObject.AddComponent<GameSpeedUI>();

        var so = new SerializedObject(ui);
        Link(so, "timerText", timer);
        Link(so, "pauseButton", pause);
        Link(so, "pauseLabel", pauseLabel);
        Link(so, "speedPanelButton", speedMenu);
        Link(so, "exitButton", exit);
        Link(so, "speedPanel", panel.gameObject);
        Link(so, "halfButton", half);
        Link(so, "normalButton", normal);
        Link(so, "doubleButton", dbl);
        Link(so, "maxButton", max);
        so.ApplyModifiedProperties();

        Undo.RegisterCreatedObjectUndo(root.gameObject, "Create Game Speed Panel");
        Selection.activeGameObject = root.gameObject;
    }

   

    private static Transform EnsureCanvas(GameObject context)
    {
        if (context != null && context.GetComponentInParent<Canvas>() != null)
            return context.transform;

#if UNITY_2022_2_OR_NEWER
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        bool hasEventSystem = Object.FindFirstObjectByType<EventSystem>() != null;
#else
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        bool hasEventSystem = Object.FindObjectOfType<EventSystem>() != null;
#endif

        if (canvas == null)
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            Undo.RegisterCreatedObjectUndo(go, "Create Canvas");
        }

        if (!hasEventSystem && !EditorApplication.ExecuteMenuItem("GameObject/UI/Event System"))
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        return canvas.transform;
    }

    private static RectTransform NewRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    private static void Setup(HorizontalOrVerticalLayoutGroup group, int padding, float spacing, TextAnchor anchor)
    {
        group.padding = new RectOffset(padding, padding, padding, padding);
        group.spacing = spacing;
        group.childAlignment = anchor;
        group.childControlWidth = group.childControlHeight = true;
        group.childForceExpandWidth = group.childForceExpandHeight = false;
    }

    private static TMP_Text AddText(Transform parent, string text, float size, TextAlignmentOptions align)
    {
        RectTransform rt = NewRect("Text", parent);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.alignment = align;
        t.color = Color.white;
        t.raycastTarget = false;
        return t;
    }

    private static Button NewButton(string name, Transform parent, string label, Vector2 size, out TMP_Text labelText)
    {
        RectTransform rt = NewRect(name, parent);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = ButtonColor;

        var button = rt.gameObject.AddComponent<Button>();
        button.targetGraphic = img;

        var le = rt.gameObject.AddComponent<LayoutElement>();
        le.minWidth = le.preferredWidth = size.x;
        le.minHeight = le.preferredHeight = size.y;

        labelText = AddText(rt, label, 20, TextAlignmentOptions.Center);
        RectTransform lr = labelText.rectTransform;
        lr.anchorMin = Vector2.zero;
        lr.anchorMax = Vector2.one;
        lr.offsetMin = lr.offsetMax = Vector2.zero;

        return button;
    }

    private static void Link(SerializedObject so, string field, Object value)
    {
        SerializedProperty p = so.FindProperty(field);
        if (p != null) p.objectReferenceValue = value;
        else Debug.LogWarning($"GameSpeedUIBuilder : champ '{field}' introuvable.");
    }
}
#endif
