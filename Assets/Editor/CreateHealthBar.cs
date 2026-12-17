#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// À placer dans un dossier Assets/Editor
public static class CreateHealthBar
{
    [MenuItem("Tools/Créer la barre de vie")]
    private static void Create()
    {
        PlayerHealthPoint player = Object.FindFirstObjectByType<PlayerHealthPoint>();
        if (player == null)
        {
            Debug.LogError("Aucun objet avec PlayerHealthPoint dans la scène.");
            return;
        }

        SerializedObject data = new SerializedObject(player);
        SerializedProperty sliderField = data.FindProperty("healthSlider");
        if (sliderField == null)
        {
            Debug.LogError("Mets d'abord à jour PlayerHealthPoint.cs (champ healthSlider).");
            return;
        }
        if (sliderField.objectReferenceValue != null)
        {
            Debug.LogWarning("Un slider est déjà relié au joueur.");
            Selection.activeObject = sliderField.objectReferenceValue;
            return;
        }

        // Utilise AliveCanva s'il contient une UI, sinon crée un Canvas
        GameObject alive = data.FindProperty("AliveCanva").objectReferenceValue as GameObject;
        Transform parent;
        if (alive != null && alive.GetComponentInParent<Canvas>(true) != null)
        {
            parent = alive.transform;
        }
        else
        {
            GameObject canvasObject = new GameObject("CanvasVie",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            Undo.RegisterCreatedObjectUndo(canvasObject, "Créer la barre de vie");
            parent = canvasObject.transform;
        }

        // Barre en haut à gauche de l'écran
        GameObject bar = new GameObject("BarreDeVie", typeof(RectTransform), typeof(Slider));
        bar.transform.SetParent(parent, false);
        RectTransform rect = bar.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(30, -30);
        rect.sizeDelta = new Vector2(400, 35);

        CreateImage("Fond", rect, new Color(0.15f, 0.15f, 0.15f, 0.85f));
        RectTransform fill = CreateImage("Remplissage", rect, new Color(0.85f, 0.15f, 0.15f));

        Slider slider = bar.GetComponent<Slider>();
        slider.fillRect = fill;
        slider.interactable = false;
        slider.transition = Selectable.Transition.None;
        slider.value = 1;

        sliderField.objectReferenceValue = slider;
        data.ApplyModifiedProperties();

        Undo.RegisterCreatedObjectUndo(bar, "Créer la barre de vie");
        EditorSceneManager.MarkSceneDirty(bar.scene);
        Selection.activeGameObject = bar;
    }

    private static RectTransform CreateImage(string name, Transform parent, Color color)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        obj.GetComponent<Image>().color = color;

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }
}
#endif