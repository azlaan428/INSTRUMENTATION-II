using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

// Extends Interactable. Put on any station object (a cube for now, a real model later).
// Set "instrumentName" to whatever string the backend expects for that instrument.
public class InstrumentStation : Interactable
{
    private const string BaseUrl = "http://127.0.0.1:8000";
    public string instrumentName;

    private static TMP_Text sharedResultText;

    [Serializable] private class InstrumentRequest { public string instrument; }
    [Serializable] private class InstrumentResult { public string result; public string error; }

    public override void OnInteract()
    {
        if (sharedResultText == null)
        {
            var found = GameObject.Find("InstrumentResult");
            if (found != null) sharedResultText = found.GetComponent<TMP_Text>();
        }
        StartCoroutine(UseInstrument());
    }

    private IEnumerator UseInstrument()
    {
        var body = new InstrumentRequest { instrument = instrumentName };
        using var req = new UnityWebRequest(BaseUrl + "/instrument/use", "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(JsonUtility.ToJson(body));
        req.uploadHandler = new UploadHandlerRaw(bodyRaw);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        yield return req.SendWebRequest();

        string display;
        if (req.result != UnityWebRequest.Result.Success)
        {
            display = "Error: " + req.error;
        }
        else
        {
            var parsed = JsonUtility.FromJson<InstrumentResult>(req.downloadHandler.text);
            display = !string.IsNullOrEmpty(parsed.error) ? parsed.error : parsed.result;
        }

        if (sharedResultText != null) sharedResultText.text = display;
        Debug.Log("Instrument (" + instrumentName + "): " + display);
    }
}
