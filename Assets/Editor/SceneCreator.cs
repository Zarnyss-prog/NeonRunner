#if UNITY_EDITOR
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Patří do složky Assets/Editor/ (složku si vytvořte).
// V Unity pak: menu Tools -> "Vytvořit scénu Intro" a "Vytvořit scénu Kredity".
// Vyžaduje skript SceneButtons.cs v projektu.
public static class SceneCreator
{
    static readonly Color Cyan = new Color(0f, 0.9f, 1f);
    static readonly Color Magenta = new Color(1f, 0.2f, 0.7f);
    static readonly Color Dark = new Color(0.03f, 0.04f, 0.09f);

    // ------------------------------------------------------------------
    [MenuItem("Tools/Vytvořit scénu Intro")]
    public static void CreateIntro()
    {
        Transform canvas = SetupScene(out Scene scene, out SceneButtons handler);

        MakeText(canvas, "Titulek", "NEON RUNNER", 130, new Vector2(0, 280), Cyan);
        MakeText(canvas, "Podtitulek", "Útěk z jádra", 60, new Vector2(0, 180), Magenta);

        MakeButton(canvas, "START", new Vector2(0, 20), handler, "Level1");
        MakeButton(canvas, "KREDITY", new Vector2(0, -100), handler, "Kredity");
        MakeButton(canvas, "KONEC", new Vector2(0, -220), handler, null);

        MakeText(canvas, "Ovladani", "Mezerník = skok    ← / A = zpomalit    Esc = pauza",
                 32, new Vector2(0, -360), new Color(0.7f, 0.8f, 0.9f));

        SaveScene(scene, "Intro", true);
    }

    // ------------------------------------------------------------------
    [MenuItem("Tools/Vytvořit scénu Kredity")]
    public static void CreateCredits()
    {
        Transform canvas = SetupScene(out Scene scene, out SceneButtons handler);

        MakeText(canvas, "Titulek", "KREDITY", 100, new Vector2(0, 340), Cyan);

        // Upravte podle skutečných zdrojů!
        TMP_Text txt = MakeText(canvas, "Zdroje",
            "Autor: (vaše jméno)\n\n" +
            "Grafika: (název balíčku a autor, např. itch.io)\n" +
            "Postava a nepřítel: vygenerováno AI (nástroj)\n" +
            "Zvuky: (např. pixabay.com, freesound.org)\n" +
            "Kód: vlastní, Unity dokumentace, AI asistent (Claude)",
            44, new Vector2(0, 40), Color.white);
        txt.rectTransform.sizeDelta = new Vector2(1500, 500);
        txt.alignment = TextAlignmentOptions.Center;

        MakeButton(canvas, "ZPĚT", new Vector2(0, -330), handler, "Intro");

        SaveScene(scene, "Kredity", false);
    }

    // ------------------------------------------------------------------
    // Společný základ scény: kamera, EventSystem, Canvas
    static Transform SetupScene(out Scene scene, out SceneButtons handler)
    {
        scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // kamera
        GameObject camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        camGo.transform.position = new Vector3(0, 0, -10);
        Camera cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Dark;
        camGo.AddComponent<AudioListener>();

        // EventSystem (bez něj tlačítka nereagují)
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        // Canvas
        GameObject canvasGo = new GameObject("Canvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasGo.AddComponent<GraphicRaycaster>();
        handler = canvasGo.AddComponent<SceneButtons>();

        return canvasGo.transform;
    }

    static TMP_Text MakeText(Transform parent, string name, string text, float size,
                             Vector2 pos, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.alignment = TextAlignmentOptions.Center;
        t.color = color;

        RectTransform rt = t.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(1600, size * 1.4f);
        rt.anchoredPosition = pos;
        return t;
    }

    // sceneToLoad == null -> tlačítko ukončí hru
    static void MakeButton(Transform parent, string label, Vector2 pos,
                           SceneButtons handler, string sceneToLoad)
    {
        GameObject go = new GameObject(label + "_Button",
                                       typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);

        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(460, 90);
        rt.anchoredPosition = pos;

        Image img = go.GetComponent<Image>();
        img.color = new Color(0.05f, 0.12f, 0.2f, 0.95f);

        // neonový obrys
        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = Cyan;
        outline.effectDistance = new Vector2(3, -3);

        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        ColorBlock c = btn.colors;
        c.highlightedColor = new Color(0.4f, 1f, 1f);
        c.pressedColor = Magenta;
        btn.colors = c;

        // text uvnitř tlačítka
        TMP_Text t = MakeText(go.transform, "Text", label, 48, Vector2.zero, Color.white);
        t.rectTransform.anchorMin = Vector2.zero;
        t.rectTransform.anchorMax = Vector2.one;
        t.rectTransform.offsetMin = Vector2.zero;
        t.rectTransform.offsetMax = Vector2.zero;

        // napojení On Click
        if (sceneToLoad != null)
            UnityEventTools.AddStringPersistentListener(btn.onClick, handler.Load, sceneToLoad);
        else
            UnityEventTools.AddPersistentListener(btn.onClick, handler.Quit);
    }

    static void SaveScene(Scene scene, string name, bool makeFirst)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        string path = "Assets/Scenes/" + name + ".unity";
        EditorSceneManager.SaveScene(scene, path);

        // přidání do Build Profiles / Scene List
        List<EditorBuildSettingsScene> list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        list.RemoveAll(s => s.path == path);
        EditorBuildSettingsScene entry = new EditorBuildSettingsScene(path, true);
        if (makeFirst) list.Insert(0, entry); else list.Add(entry);
        EditorBuildSettings.scenes = list.ToArray();

        Debug.Log("Scéna vytvořena: " + path);
    }
}
#endif
