using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// Attach to any GameObject (one per instrument station, or one shared one).
// Wire: instrumentNameInput (what instrument to use), resultText (shows the result), useButton.
public class InstrumentClient : MonoBehaviour
{
    private const string BaseUrl = "http://127.0.0.1:8000";

    [SerializeField] private TMP_InputField instrumentNameInput;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private Button useButton;

    [Serializable] private class InstrumentRequest { public string instrument; }
    [Serializable] private class InstrumentResult { public string result; public string error; }

    void Start()
    {
        if (useButton != null)
            useButton.onClick.AddListener(OnUsePressed);
    }

    private void OnUsePressed()
    {
        string instrument = instrumentNameInput != null ? instrumentNameInput.text : "";
        if (string.IsNullOrWhiteSpace(instrument)) return;
        StartCoroutine(UseInstrument(instrument));
    }

    public void UseInstrumentByName(string instrumentName)
    {
        StartCoroutine(UseInstrument(instrumentName));
    }

    private IEnumerator UseInstrument(string instrumentName)
    {
        var body = new InstrumentRequest { instrument = instrumentName };
        using var req = Post("/instrument/use", JsonUtility.ToJson(body));
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Instrument use failed: " + req.error);
            if (resultText != null) resultText.text = "Error: " + req.error;
            yield break;
        }

        var parsed = JsonUtility.FromJson<InstrumentResult>(req.downloadHandler.text);
        if (resultText != null)
            resultText.text = !string.IsNullOrEmpty(parsed.error) ? parsed.error : parsed.result;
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
