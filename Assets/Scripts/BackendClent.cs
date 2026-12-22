using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class BackendClient : MonoBehaviour
{
    private const string BaseUrl = "http://127.0.0.1:8000";

    [SerializeField] private TMP_InputField playerInput;
    [SerializeField] private TMP_Text patientResponseText;
    [SerializeField] private Button talkButton;

    [Serializable] private class MessageRequest { public string message; }
    [Serializable] private class PatientResponse { public string response; }
    [Serializable] private class StartCaseRequest { public string case_path; }

    void Start()
    {
        StartCoroutine(StartCase());
        talkButton.onClick.AddListener(OnTalkPressed);
    }

    private void OnTalkPressed()
    {
        string text = playerInput.text;
        if (string.IsNullOrWhiteSpace(text)) return;
        playerInput.text = "";
        StartCoroutine(SendPatientMessage(text));
    }

    private IEnumerator StartCase()
    {
        var startReq = new StartCaseRequest { case_path = "cases/case_001.json" };
        using var req = Post("/start_case", JsonUtility.ToJson(startReq));
        yield return req.SendWebRequest();
        Debug.Log(req.result == UnityWebRequest.Result.Success
            ? "Start case response: " + req.downloadHandler.text
            : "Start case failed: " + req.error);
    }

    private IEnumerator SendPatientMessage(string message)
    {
        var msgReq = new MessageRequest { message = message };
        using var req = Post("/patient/message", JsonUtility.ToJson(msgReq));
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Patient message failed: " + req.error);
            yield break;
        }
        var response = JsonUtility.FromJson<PatientResponse>(req.downloadHandler.text);
        patientResponseText.text = response.response;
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