using System;
using UnityEngine;

// Reads a "device" query param off the page URL -- e.g.
// https://.../index.html?device=centrifuge -- and, if it matches one of
// SIM-IE's lab-device slugs, moves the player to stand at that instrument's
// station as soon as the scene starts.
//
// One shared scene still serves all three catalog entries (blood-analyzer,
// centrifuge, spectro); this just saves the player a walk to the right
// station instead of needing a separate scene per device.
//
// Only has an effect in a WebGL build (Application.absoluteURL is empty in
// the Editor/standalone), and is a no-op if the slug is missing or unknown.
public class DeviceRouter : MonoBehaviour
{
    [Serializable]
    private struct StationSpawn
    {
        public string deviceSlug; // SIM-IE SimulationCatalog.tsx slug
        public Vector3 position;
        public float yaw;         // degrees, facing the station
    }

    // Keep these positions in sync with the Station_* transforms in the
    // scene and with SIM-IE's lab-device slugs.
    [SerializeField]
    private StationSpawn[] stationSpawns = new StationSpawn[]
    {
        new StationSpawn { deviceSlug = "blood-analyzer",   position = new Vector3(0f, 1f, 9f),  yaw = 0f   }, // -> haematology station
        new StationSpawn { deviceSlug = "centrifuge",       position = new Vector3(0f, 1f, -9f), yaw = 180f },
        // Izma's device registry (src/data/devices.ts in med-tech-builder) uses
        // "spectrophotometer" as the canonical slug and keeps "spectro" only as an
        // old alias that her app resolves before it ever reaches this iframe -- so
        // both are listed here in case either one shows up in the query string.
        new StationSpawn { deviceSlug = "spectrophotometer", position = new Vector3(9f, 1f, 0f),  yaw = 90f  },
        new StationSpawn { deviceSlug = "spectro",           position = new Vector3(9f, 1f, 0f),  yaw = 90f  },
    };

    void Start()
    {
        string slug = GetDeviceSlugFromUrl();
        if (string.IsNullOrEmpty(slug)) return;

        foreach (var spawn in stationSpawns)
        {
            if (slug == spawn.deviceSlug)
            {
                MovePlayerTo(spawn.position, spawn.yaw);
                Debug.Log("DeviceRouter: spawned at station for '" + slug + "'");
                return;
            }
        }

        Debug.LogWarning("DeviceRouter: unrecognized device slug '" + slug + "', using default spawn");
    }

    private string GetDeviceSlugFromUrl()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        string url = Application.absoluteURL;
        if (string.IsNullOrEmpty(url)) return null;

        int qIndex = url.IndexOf('?');
        if (qIndex < 0) return null;

        string query = url.Substring(qIndex + 1);
        foreach (var pair in query.Split('&'))
        {
            var kv = pair.Split('=');
            if (kv.Length == 2 && kv[0] == "device")
                return Uri.UnescapeDataString(kv[1]);
        }
        return null;
#else
        return null;
#endif
    }

    private void MovePlayerTo(Vector3 position, float yaw)
    {
        var cc = GetComponent<CharacterController>();
        if (cc != null)
        {
            cc.enabled = false;
            transform.position = position;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            cc.enabled = true;
        }
        else
        {
            transform.position = position;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }
    }
}
