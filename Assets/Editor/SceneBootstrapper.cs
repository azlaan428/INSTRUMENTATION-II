using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// One-click scene builder. In the Unity menu bar: DvXR > Build Remaining Scene.
// Safe to run more than once, it skips anything that already exists by name.
public static class SceneBootstrapper
{
    [MenuItem("DvXR/Build Remaining Scene")]
    public static void BuildScene()
    {
        var canvas = GameObject.Find("Canvas");
        if (canvas == null)
        {
            Debug.LogError("SceneBootstrapper: no GameObject named 'Canvas' found. Aborting.");
            return;
        }

        BuildInstrumentStations();
        BuildSharedResultText(canvas.transform, "InstrumentResult", new Vector2(0, 400));
        BuildInteractPrompt(canvas.transform);
        BuildClientPanel(canvas.transform, "MentorTester", "Mentor", new Vector2(-700, 300));
        BuildClientPanel(canvas.transform, "DiagnosisTester", "Diagnosis", new Vector2(400, 300));

        Debug.Log("DvXR scene bootstrap complete.");
    }

    private static void BuildInstrumentStations()
    {
        string[] names = { "Spectrophotometer", "Microscope", "Haematology", "Centrifuge" };
        Vector3[] positions =
        {
            new Vector3(3f, 0.5f, 0f),
            new Vector3(-3f, 0.5f, 0f),
            new Vector3(0f, 0.5f, 3f),
            new Vector3(0f, 0.5f, -3f)
        };

        for (int i = 0; i < names.Length; i++)
        {
            string stationName = "Station_" + names[i];
            if (GameObject.Find(stationName) != null) continue;

            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = stationName;
            cube.transform.position = positions[i];

            var station = cube.AddComponent<InstrumentStation>();
            station.promptText = "Use " + names[i];
            station.instrumentName = names[i];
        }
    }

    private static void BuildSharedResultText(Transform canvasT, string objName, Vector2 anchoredPos)
    {
        if (GameObject.Find(objName) != null) return;

        GameObject go = new GameObject(objName, typeof(RectTransform));
        go.transform.SetParent(canvasT, false);
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(500, 60);
        rt.anchoredPosition = anchoredPos;
        var text = go.AddComponent<TextMeshProUGUI>();
        text.alignment = TextAlignmentOptions.Center;
        text.fontSize = 22;
        text.color = Color.white;
        text.text = "";
    }

    private static void BuildInteractPrompt(Transform canvasT)
    {
        const string objName = "InteractPrompt";
        if (GameObject.Find(objName) != null) return;

        GameObject go = new GameObject(objName, typeof(RectTransform));
        go.transform.SetParent(canvasT, false);
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(400, 40);
        rt.anchoredPosition = new Vector2(0, -250);
        var text = go.AddComponent<TextMeshProUGUI>();
        text.alignment = TextAlignmentOptions.Center;
        text.fontSize = 20;
        text.color = Color.white;
        text.text = "";
        go.SetActive(false);

        var interactor = Object.FindFirstObjectByType<PlayerInteractor>();
        if (interactor != null)
        {
            var so = new SerializedObject(interactor);
            so.FindProperty("promptText").objectReferenceValue = text;
            so.ApplyModifiedProperties();
        }
        else
        {
            Debug.LogWarning("SceneBootstrapper: no PlayerInteractor found in scene, prompt text left unwired.");
        }
    }

    private static void BuildClientPanel(Transform canvasT, string objName, string kind, Vector2 anchoredPos)
    {
        if (GameObject.Find(objName) != null) return;

        // Input field
        GameObject inputGO = new GameObject(kind + "Input", typeof(RectTransform));
        inputGO.transform.SetParent(canvasT, false);
        var inputRT = inputGO.GetComponent<RectTransform>();
        inputRT.sizeDelta = new Vector2(300, 40);
        inputRT.anchoredPosition = anchoredPos;
        var inputField = inputGO.AddComponent<TMP_InputField>();
        var inputImage = inputGO.AddComponent<Image>();
        inputImage.color = new Color(1, 1, 1, 0.15f);

        GameObject textArea = new GameObject("Text Area", typeof(RectTransform));
        textArea.transform.SetParent(inputGO.transform, false);
        var textAreaRT = textArea.GetComponent<RectTransform>();
        textAreaRT.anchorMin = Vector2.zero; textAreaRT.anchorMax = Vector2.one;
        textAreaRT.offsetMin = new Vector2(10, 6); textAreaRT.offsetMax = new Vector2(-10, -6);
        textArea.AddComponent<RectMask2D>();

        GameObject placeholderGO = new GameObject("Placeholder", typeof(RectTransform));
        placeholderGO.transform.SetParent(textArea.transform, false);
        var placeholderText = placeholderGO.AddComponent<TextMeshProUGUI>();
        placeholderText.text = "Type your " + kind.ToLower() + "...";
        placeholderText.fontSize = 18;
        placeholderText.color = new Color(1, 1, 1, 0.5f);
        var placeholderRT = placeholderGO.GetComponent<RectTransform>();
        placeholderRT.anchorMin = Vector2.zero; placeholderRT.anchorMax = Vector2.one;
        placeholderRT.offsetMin = Vector2.zero; placeholderRT.offsetMax = Vector2.zero;

        GameObject inputTextGO = new GameObject("Text", typeof(RectTransform));
        inputTextGO.transform.SetParent(textArea.transform, false);
        var inputText = inputTextGO.AddComponent<TextMeshProUGUI>();
        inputText.fontSize = 18;
        inputText.color = Color.white;
        var inputTextRT = inputTextGO.GetComponent<RectTransform>();
        inputTextRT.anchorMin = Vector2.zero; inputTextRT.anchorMax = Vector2.one;
        inputTextRT.offsetMin = Vector2.zero; inputTextRT.offsetMax = Vector2.zero;

        inputField.textViewport = textAreaRT;
        inputField.textComponent = inputText;
        inputField.placeholder = placeholderText;

        // Result text
        GameObject resultGO = new GameObject(kind + "Result", typeof(RectTransform));
        resultGO.transform.SetParent(canvasT, false);
        var resultRT = resultGO.GetComponent<RectTransform>();
        resultRT.sizeDelta = new Vector2(300, 100);
        resultRT.anchoredPosition = anchoredPos + new Vector2(0, -90);
        var resultText = resultGO.AddComponent<TextMeshProUGUI>();
        resultText.text = "";
        resultText.fontSize = 16;
        resultText.color = Color.white;

        // Button
        GameObject buttonGO = new GameObject(kind + "Button", typeof(RectTransform));
        buttonGO.transform.SetParent(canvasT, false);
        var buttonRT = buttonGO.GetComponent<RectTransform>();
        buttonRT.sizeDelta = new Vector2(150, 40);
        buttonRT.anchoredPosition = anchoredPos + new Vector2(0, -45);
        var buttonImage = buttonGO.AddComponent<Image>();
        buttonImage.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);
        var button = buttonGO.AddComponent<Button>();
        button.targetGraphic = buttonImage;

        GameObject buttonTextGO = new GameObject("Text", typeof(RectTransform));
        buttonTextGO.transform.SetParent(buttonGO.transform, false);
        var buttonText = buttonTextGO.AddComponent<TextMeshProUGUI>();
        buttonText.text = "Ask " + kind;
        buttonText.alignment = TextAlignmentOptions.Center;
        buttonText.color = Color.white;
        var buttonTextRT = buttonTextGO.GetComponent<RectTransform>();
        buttonTextRT.anchorMin = Vector2.zero; buttonTextRT.anchorMax = Vector2.one;
        buttonTextRT.offsetMin = Vector2.zero; buttonTextRT.offsetMax = Vector2.zero;

        // Controller object
        GameObject controllerGO = new GameObject(objName);

        if (kind == "Mentor")
        {
            var mentorClient = controllerGO.AddComponent<MentorClient>();
            var so = new SerializedObject(mentorClient);
            so.FindProperty("questionInput").objectReferenceValue = inputField;
            so.FindProperty("answerText").objectReferenceValue = resultText;
            so.FindProperty("askButton").objectReferenceValue = button;
            so.ApplyModifiedProperties();
        }
        else
        {
            var diagClient = controllerGO.AddComponent<DiagnosisClient>();
            var so = new SerializedObject(diagClient);
            so.FindProperty("guessInput").objectReferenceValue = inputField;
            so.FindProperty("resultText").objectReferenceValue = resultText;
            so.FindProperty("submitButton").objectReferenceValue = button;
            so.ApplyModifiedProperties();
        }
    }
}
