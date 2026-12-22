using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

// Loads the backend base URL from StreamingAssets/config.json at runtime, so a
// built WebGL player can point at a hosted backend (Render, Railway, etc.)
// without rebuilding -- just edit Build/StreamingAssets/config.json after the
// build and reload the page.
//
// config.json format: { "backendUrl": "https://your-backend.onrender.com" }
//
// Falls back to http://127.0.0.1:8000 if the file is missing, unreachable, or
// unparsable (e.g. running in the Editor before a config.json exists).
public static class BackendConfig
{
    public const string DefaultBackendUrl = "http://127.0.0.1:8000";

    public static string BackendUrl { get; private set; } = DefaultBackendUrl;
    public static bool Loaded { get; private set; } = false;

    [Serializable]
    private class ConfigData
    {
        public string backendUrl;
    }

    // Safe to call from multiple scripts -- only loads once, subsequent calls
    // return immediately.
    public static IEnumerator Load()
    {
        if (Loaded) yield break;

        string path = Application.streamingAssetsPath + "/config.json";
        using var req = UnityWebRequest.Get(path);
        yield return req.SendWebRequest();

        if (req.result == UnityWebRequest.Result.Success)
        {
            try
            {
                var data = JsonUtility.FromJson<ConfigData>(req.downloadHandler.text);
                if (data != null && !string.IsNullOrWhiteSpace(data.backendUrl))
                    BackendUrl = data.backendUrl.TrimEnd('/');
            }
            catch (Exception e)
            {
                Debug.LogWarning("BackendConfig: couldn't parse config.json, using default. " + e.Message);
            }
        }
        else
        {
            Debug.LogWarning("BackendConfig: couldn't load config.json (" + req.error + "), using default " + DefaultBackendUrl);
        }

        Loaded = true;
    }
}
