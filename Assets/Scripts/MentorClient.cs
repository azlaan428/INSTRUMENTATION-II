using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// Attach to a GameObject for the mentor-consult panel.
// Wire: questionInput, answerText, askButton.
public class MentorClient : MonoBehaviour
{
    private const string BaseUrl = "http://127.0.0.1:8000";

    [SerializeField] private TMP_InputField questionInput;
    [SerializeField] private TMP_Text answerText;
    [SerializeField] private Button askButton;

    [Serializable] private class MentorRequest { public string question; }
    [Serializable] private class MentorResult { public string result; }

    void Start()
    {
        if (askButton != null)
            askButton.onClick.AddListener(OnAskPressed);
    }

    private void OnAskPressed()
    {
        string question = questionInput != null ? questionInput.text : "";
        if (string.IsNullOrWhiteSpace(question)) return;
        questionInput.text = "";
        StartCoroutine(AskMentor(question));
    }

    private IEnumerator AskMentor(string question)
    {
        var body = new MentorRequest { question = question };
        using var req = Post("/mentor/ask", JsonUtility.ToJson(body));
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Mentor ask failed: " + req.error);
            if (answerText != null) answerText.text = "Error: " + req.error;
            yield break;
        }

        var parsed = JsonUtility.FromJson<MentorResult>(req.downloadHandler.text);
        if (answerText != null) answerText.text = parsed.result;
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
