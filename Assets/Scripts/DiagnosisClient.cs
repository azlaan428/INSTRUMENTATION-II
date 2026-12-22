using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// Attach to a GameObject for the diagnosis-submission panel.
// Wire: guessInput, resultText, submitButton.
public class DiagnosisClient : MonoBehaviour
{
    private const string BaseUrl = "http://127.0.0.1:8000";

    [SerializeField] private TMP_InputField guessInput;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private Button submitButton;

    [Serializable] private class DiagnosisRequest { public string guess; }
    [Serializable] private class DiagnosisResult { public string result; }

    void Start()
    {
        if (submitButton != null)
            submitButton.onClick.AddListener(OnSubmitPressed);
    }

    private void OnSubmitPressed()
    {
        string guess = guessInput != null ? guessInput.text : "";
        if (string.IsNullOrWhiteSpace(guess)) return;
        StartCoroutine(SubmitDiagnosis(guess));
    }

    private IEnumerator SubmitDiagnosis(string guess)
    {
        var body = new DiagnosisRequest { guess = guess };
        using var req = Post("/diagnosis/submit", JsonUtility.ToJson(body));
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Diagnosis submit failed: " + req.error);
            if (resultText != null) resultText.text = "Error: " + req.error;
            yield break;
        }

        var parsed = JsonUtility.FromJson<DiagnosisResult>(req.downloadHandler.text);
        if (resultText != null) resultText.text = parsed.result;
    }

    private UnityWebRequest Post(string path, string json)
    {
        var req = new UnityWebRequest(BaseUrl + path, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
        req.uploadHandler = new UploadHandlerRaw(bodyRaw);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        return req;
    }
}
