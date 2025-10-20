using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;

public class MainMenuUIManager : MonoBehaviour
{
    private const string MapsTopButtonName = "Maps_TopButton";
    private const string TimesheetButtonName = "Timesheet_TopButton";
    private const string MapOptionsPanelName = "MapOptionsPanel";
    private const string TimesheetPanelName = "TimesheetPanel";
    private const string ExitButtonName = "ExitButton";
    private const string StartRootName = "PostStartRoot";

    private static readonly (string Label, string Url)[] MapShortcuts =
    {
        ("Πολυτεχνική Σχολή ΔΠΘ Κέντρο Ξάνθης", "https://www.google.com/maps/place/%CE%94%CE%B7%CE%BC%CE%BF%CE%BA%CF%81%CE%AF%CF%84%CE%B5%CE%B9%CE%BF+%CE%A0%CE%B1%CE%BD%CE%B5%CF%80%CE%B9%CF%83%CF%84%CE%AE%CE%BC%CE%B9%CE%BF+%CE%98%CF%81%CE%AC%CE%BA%CE%B7%CF%82+-+%CE%A0%CE%BF%CE%BB%CF%85%CF%84%CE%B5%CF%87%CE%BD%CE%B9%CE%BA%CE%AE+%CE%A3%CF%87%CE%BF%CE%BB%CE%AE+%CE%9E%CE%AC%CE%BD%CE%B8%CE%B7%CF%82/@41.1428909,24.8892654,3a,75y,133.03h,93.66t/data=!3m7!1e1!3m5!1s3PdK__yjCOq5Mwagt7sQYQ!2e0!6shttps:%2F%2Fstreetviewpixels-pa.googleapis.com%2Fv1%2Fthumbnail%3Fcb_client%3Dmaps_sv.tactile%26w%3D900%26h%3D600%26pitch%3D-3.6646852481342904%26panoid%3D3PdK__yjCOq5Mwagt7sQYQ%26yaw%3D133.0335246707247!7i16384!8i8192!4m6!3m5!1s0x14ac2d38dd73ff3d:0xad01f9bd0c7c6053!8m2!3d41.1427081!4d24.8894914!16s%2Fg%2F1264g81kl?entry=ttu&g_ep=EgoyMDI1MTAxNC4wIKXMDSoASAFQAw%3D%3D"),
        ("Πολυτεχνική Σχολή ΔΠΘ Κιμμέρια Ξάνθης", "https://www.google.com/maps/@41.140448845728855,24.914771948404876,18z"),
        ("Φοιτητική Λέσχη ΔΠΘ Κέντρο Ξάνθης", "https://www.google.com/maps/@41.1323091,24.892359,3a,75y,147.44h,78.57t/data=!3m7!1e1!3m5!1s97sZy65HqFnbiTRqR_N5rw!2e0!6shttps:%2F%2Fstreetviewpixels-pa.googleapis.com%2Fv1%2Fthumbnail%3Fcb_client%3Dmaps_sv.tactile%26w%3D900%26h%3D600%26pitch%3D11.42525279326857%26panoid%3D97sZy65HqFnbiTRqR_N5rw%26yaw%3D147.4446696365249!7i16384!8i8192?entry=ttu&g_ep=EgoyMDI1MTAxNC4wIKXMDSoASAFQAw%3D%3D"),
        ("Φοιτητικές Εστίες ΔΠΘ Ξάνθης", "https://www.google.com/maps/place/%CE%A6%CE%BF%CE%B9%CF%84%CE%B7%CF%84%CE%B9%CE%BA%CE%AD%CF%82+%CE%95%CF%83%CF%84%CE%AF%CE%B5%CF%82/@41.1457712,24.9115772,17.25z/data=!4m6!3m5!1s0x14add389dd00a2e3:0x7c0d0153120d4200!8m2!3d41.1458846!4d24.9154174!16s%2Fg%2F11h5ns517c?entry=ttu&g_ep=EgoyMDI1MTAxNC4wIKXMDSoASAFQAw%3D%3D"),
        ("Κτελ Ξάνθης", "https://www.google.com/maps/place/%CE%A5%CF%80%CE%B5%CF%81%CE%B1%CF%83%CF%84%CE%B9%CE%BA%CF%8C+%CE%9A%CE%A4%CE%95%CE%9B+%CE%9D.+%CE%9E%CE%AC%CE%BD%CE%B8%CE%B7%CF%82+%CE%91.%CE%95./@41.1339665,24.8921168,3a,75y,136.51h,99.87t/data=!3m7!1e1!3m5!1smB9PQAj3ovjzqN25-31Zvw!2e0!6shttps:%2F%2Fstreetviewpixels-pa.googleapis.com%2Fv1%2Fthumbnail%3Fcb_client%3Dmaps_sv.tactile%26w%3D900%26h%3D600%26pitch%3D-9.866359299169318%26panoid%3DmB9PQAj3ovjzqN25-31Zvw%26yaw%3D136.5061513543472!7i16384!8i8192!4m10!1m2!2m1!1zzpouzqQuzpUuzpsuIM6ezpHOnc6YzpfOoyDOkS7OlS4!3m6!1s0x14ac2d3aa9ef5a45:0xa0f0e2e1290c3b8f!8m2!3d41.1336966!4d24.8924384!15sCiDOmi7OpC7OlS7Omy4gzp7Okc6dzpjOl86jIM6RLs6VLlogIh7OuiDPhCDOtSDOuyDOvs6xzr3OuM63z4MgzrEgzrWSARZ0cmFuc3BvcnRhdGlvbl9zZXJ2aWNlmgEkQ2hkRFNVaE5NRzluUzBWSlEwRm5TVU53ZUhCdVNHZDNSUkFCqgF3CgovbS8waDU2OHEzEAEqIiIezrogz4QgzrUgzrsgzr7Osc69zrjOt8-DIM6xIM61KBIyHxABIhvfzY3PRbDC5r2guTJ0uk7IqJGk24DXwJvw4ZUyIhACIh7OuiDPhCDOtSDOuyDOvs6xzr3OuM63z4MgzrEgzrXgAQD6AQQIJBAx!16s%2Fg%2F1vc3kj23?hl=el&entry=ttu&g_ep=EgoyMDI1MTAxNC4wIKXMDSoASAFQAw%3D%3D"),

    };

    // Placeholder entries for the local timesheet document database.
    private static readonly (string Label, string FileName)[] TimesheetDocuments =
    {
        ("Φοιτητικές Εστίες ΔΠΘ Ξάνθης","lesxi.pdf"),
        ("Ωρολόγιο Πρόγραμμα-Χειμερινού Εξ. ","subjects.pdf"),
        ("Χειμερινά Δρομολόγια Κτελ","ktel.pdf")
    };

    [SerializeField] private string startButtonName = "Start_Button";

    private Button startButton;
    private GameObject postStartRoot;
    private Button mapsTopButton;
    private Button timesheetTopButton;
    private GameObject mapOptionsPanel;
    private GameObject timesheetPanel;

    private void Awake()
    {
        startButton = FindButton(startButtonName);
        if (startButton != null)
        {
            startButton.onClick.RemoveListener(HandleStartClicked);
            startButton.onClick.AddListener(HandleStartClicked);
        }
        else
        {
            Debug.LogWarning($"Start button '{startButtonName}' not found in the scene.");
        }
    }

    private void HandleStartClicked()
    {
        if (startButton != null)
        {
            startButton.gameObject.SetActive(false);
        }

        EnsurePostStartRoot();
        if (postStartRoot != null)
        {
            postStartRoot.SetActive(true);
        }

        HideSubPanels();
    }

    private void HandleMapsTopButtonClicked()
    {
        if (mapOptionsPanel == null)
        {
            return;
        }

        ShowPanel(mapOptionsPanel);
    }

    private void HandleTimesheetTopButtonClicked()
    {
        if (timesheetPanel == null)
        {
            return;
        }

        ShowPanel(timesheetPanel);
    }

    private void EnsurePostStartRoot()
    {
        if (postStartRoot != null)
        {
            return;
        }

        postStartRoot = BuildPostStartRoot();
    }

    private GameObject BuildPostStartRoot()
    {
        var canvasRect = transform as RectTransform;
        if (canvasRect == null)
        {
            Debug.LogWarning("MainMenuUIManager must be attached to a Canvas hierarchy.");
            return null;
        }

        var root = new GameObject(StartRootName, typeof(RectTransform));
        var rootRect = root.GetComponent<RectTransform>();
        rootRect.SetParent(canvasRect, false);
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;
        root.SetActive(false);

        var topBar = new GameObject("TopBar", typeof(RectTransform));
        var topBarRect = topBar.GetComponent<RectTransform>();
        topBarRect.SetParent(rootRect, false);
        topBarRect.anchorMin = new Vector2(0f, 1f);
        topBarRect.anchorMax = new Vector2(1f, 1f);
        topBarRect.pivot = new Vector2(0.5f, 1f);
        topBarRect.offsetMin = new Vector2(40f, -140f);
        topBarRect.offsetMax = new Vector2(-40f, 0f);

        mapsTopButton = BuildTopButton(MapsTopButtonName, "Maps", topBarRect, new Vector2(0f, 0f), new Vector2(0.5f, 1f));
        timesheetTopButton = BuildTopButton(TimesheetButtonName, "Timesheet", topBarRect, new Vector2(0.5f, 0f), new Vector2(1f, 1f));

        if (mapsTopButton != null)
        {
            mapsTopButton.onClick.AddListener(HandleMapsTopButtonClicked);
        }

        if (timesheetTopButton != null)
        {
            timesheetTopButton.onClick.AddListener(HandleTimesheetTopButtonClicked);
        }

        mapOptionsPanel = BuildMapOptionsPanel(rootRect);
        timesheetPanel = BuildTimesheetPanel(rootRect);

        HideSubPanels();

        SetLayerRecursively(root, canvasRect.gameObject.layer);

        return root;
    }

    private Button BuildTopButton(string name, string label, RectTransform parent, Vector2 anchorMin, Vector2 anchorMax)
    {
        var buttonObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        var rect = buttonObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = new Vector2(10f, 0f);
        rect.offsetMax = new Vector2(-10f, 0f);

        var image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.16f, 0.32f, 0.52f, 1f);
        image.type = Image.Type.Sliced;
        image.sprite = Resources.GetBuiltinResource<Sprite>("UI/Skin/UISprite.psd");

        var button = buttonObject.GetComponent<Button>();
        button.transition = Selectable.Transition.ColorTint;

        BuildButtonLabel(buttonObject.transform, label);

        return button;
    }

    private GameObject BuildMapOptionsPanel(RectTransform parent)
    {
        var panelObject = BuildOverlayPanel(MapOptionsPanelName, parent, out var contentRect);

        var layout = contentRect.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.spacing = 24f;
        layout.padding = new RectOffset(0, 0, 10, 90);

        foreach (var shortcut in MapShortcuts)
        {
            BuildMapOptionButton(contentRect.transform, shortcut.Label, () => OpenGoogleMaps(shortcut.Url));
        }

        BuildExitButton(panelObject.transform, () => mapOptionsPanel?.SetActive(false));

        return panelObject;
    }

    private GameObject BuildTimesheetPanel(RectTransform parent)
    {
        var panelObject = BuildOverlayPanel(TimesheetPanelName, parent, out var contentRect);

        var layout = contentRect.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.spacing = 32f;
        layout.padding = new RectOffset(0, 0, 10, 120);

        foreach (var document in TimesheetDocuments)
        {
            BuildTimesheetButton(contentRect.transform, document.Label, document.FileName);
        }

        BuildExitButton(panelObject.transform, () => timesheetPanel?.SetActive(false));

        return panelObject;
    }

    private void BuildMapOptionButton(Transform parent, string label, System.Action onClick)
    {
        BuildOptionButton(parent, label, onClick);
    }

    private void BuildTimesheetButton(Transform parent, string label, string fileName)
    {
        BuildOptionButton(parent, label, () => OpenLocalDocument(fileName));
    }

    private void BuildOptionButton(Transform parent, string label, System.Action onClick)
    {
        var buttonObject = new GameObject($"{label.Replace(" ", string.Empty)}_Button", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        var rect = buttonObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.sizeDelta = new Vector2(0f, 110f);

        var layoutElement = buttonObject.AddComponent<UnityEngine.UI.LayoutElement>();
        layoutElement.preferredHeight = 110f;
        layoutElement.minHeight = 100f;

        var image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.16f, 0.32f, 0.52f, 1f);
        image.type = Image.Type.Sliced;
        image.sprite = Resources.GetBuiltinResource<Sprite>("UI/Skin/UISprite.psd");

        var button = buttonObject.GetComponent<Button>();
        button.transition = Selectable.Transition.ColorTint;
        button.onClick.AddListener(() => onClick?.Invoke());

        BuildButtonLabel(buttonObject.transform, label);
    }

    private void BuildButtonLabel(Transform parent, string label)
    {
        var labelObject = new GameObject("Text (TMP)", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        var labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.SetParent(parent, false);
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        var tmp = labelObject.GetComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 64f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.enableWordWrapping = false;
    }

    private GameObject BuildOverlayPanel(string name, RectTransform parent, out RectTransform contentRect)
    {
        var panelObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var panelRect = panelObject.GetComponent<RectTransform>();
        panelRect.SetParent(parent, false);
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(780f, 560f);

        var background = panelObject.GetComponent<Image>();
        background.color = new Color(0.07f, 0.11f, 0.18f, 0.92f);
        background.type = Image.Type.Sliced;
        background.sprite = Resources.GetBuiltinResource<Sprite>("UI/Skin/UISprite.psd");

        var contentObject = new GameObject("Content", typeof(RectTransform));
        contentRect = contentObject.GetComponent<RectTransform>();
        contentRect.SetParent(panelRect, false);
        contentRect.anchorMin = Vector2.zero;
        contentRect.anchorMax = Vector2.one;
        contentRect.offsetMin = new Vector2(48f, 48f);
        contentRect.offsetMax = new Vector2(-48f, -48f);

        return panelObject;
    }

    private void BuildExitButton(Transform panel, System.Action onClick)
    {
        var buttonObject = new GameObject(ExitButtonName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        var rect = buttonObject.GetComponent<RectTransform>();
        rect.SetParent(panel, false);
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(1f, 0f);
        rect.anchoredPosition = new Vector2(-36f, 36f);
        rect.sizeDelta = new Vector2(92f, 92f);

        var image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.2f, 0.42f, 0.64f, 1f);
        image.type = Image.Type.Sliced;
        image.sprite = Resources.GetBuiltinResource<Sprite>("UI/Skin/UISprite.psd");

        var button = buttonObject.GetComponent<Button>();
        button.transition = Selectable.Transition.ColorTint;
        button.onClick.AddListener(() => onClick?.Invoke());
        button.onClick.AddListener(HideSubPanels);

        BuildButtonLabel(buttonObject.transform, "←");

        var label = buttonObject.GetComponentInChildren<TextMeshProUGUI>();
        if (label != null)
        {
            label.fontSize = 72f;
        }
    }

    private void HideSubPanels()
    {
        mapOptionsPanel?.SetActive(false);
        timesheetPanel?.SetActive(false);
    }

    private void OpenGoogleMaps(string url)
    {
        if (!string.IsNullOrEmpty(url))
        {
            Application.OpenURL(url);
        }
    }

    private void OpenLocalDocument(string fileName)
    {
        if (string.IsNullOrEmpty(fileName)) return;
        StartCoroutine(OpenLocalDocumentCoroutine(fileName));
    }

    private System.Collections.IEnumerator OpenLocalDocumentCoroutine(string fileName)
    {
        string sourcePath = Path.Combine(Application.streamingAssetsPath, "TimesheetDocs", fileName);

#if UNITY_ANDROID && !UNITY_EDITOR
        // On Android, we need to use UnityWebRequest to access StreamingAssets
        using (var request = UnityWebRequest.Get(sourcePath))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"Failed to load document: {request.error}");
                yield break;
            }

            string targetDir = Path.Combine(Application.persistentDataPath, "TimesheetDocs");
            Directory.CreateDirectory(targetDir);
            string targetPath = Path.Combine(targetDir, fileName);
            File.WriteAllBytes(targetPath, request.downloadHandler.data);

            // Use Android's native intent system to open PDF
            try
            {
                using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                using (AndroidJavaObject intent = new AndroidJavaObject("android.content.Intent"))
                {
                    intent.Call<AndroidJavaObject>("setAction", "android.intent.action.VIEW");
                    
                    // Create a content URI using FileProvider
                    using (AndroidJavaClass uriClass = new AndroidJavaClass("android.net.Uri"))
                    using (AndroidJavaClass fileProvider = new AndroidJavaClass("androidx.core.content.FileProvider"))
                    {
                        string authority = Application.identifier + ".fileprovider";
                        using (AndroidJavaObject file = new AndroidJavaObject("java.io.File", targetPath))
                        {
                            AndroidJavaObject uri = fileProvider.CallStatic<AndroidJavaObject>("getUriForFile", currentActivity, authority, file);
                            intent.Call<AndroidJavaObject>("setDataAndType", uri, "application/pdf");
                            intent.Call<AndroidJavaObject>("addFlags", 1); // FLAG_GRANT_READ_URI_PERMISSION
                            currentActivity.Call("startActivity", intent);
                        }
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error opening PDF: {e.Message}");
                // Fallback to the old method if the native intent fails
                Application.OpenURL($"file://{targetPath}");
            }
        }
#else
        // On other platforms, we can access the file directly
        if (!File.Exists(sourcePath))
        {
            Debug.LogWarning($"Document not found: {sourcePath}");
            yield break;
        }

        Application.OpenURL($"file://{sourcePath}");
        yield return null;
#endif
    }

    private void ShowPanel(GameObject panel)
    {
        if (panel == null)
        {
            return;
        }

        HideSubPanels();
        panel.SetActive(true);
    }

    private Button FindButton(string name)
    {
        return GetComponentsInChildren<Button>(true).FirstOrDefault(button => button.gameObject.name == name);
    }

    private static void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, layer);
        }
    }
}