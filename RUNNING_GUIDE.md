# DvXR Running Guide

Biomedical Instrumentation II — INSTRUMENTATION II / DvXR + SIM-IE integration.

## 1. Requirements

- Python 3.11 — `backend/venv` is already set up
- A Groq API key in `backend/.env` as `GROQ_API_KEY=...` (already present on this machine)
- Node.js + npm — for the SIM-IE (med-tech-builder) side
- Unity 6000.3.11f1, with Windows Build Support and Web Build Support modules — only needed if rebuilding the sim, not to just run it

## 2. Running the simulator in the Unity Editor

```
cd backend
venv\Scripts\activate
uvicorn api:app --reload --port 8000
```

Then open the INSTRUMENTATION II project in Unity and press Play.

## 3. Testing the WebGL build on its own

1. Backend running as in step 2
2. `cd` into the build output folder (e.g. `INSTRUMENTATION II/Build`)
3. `python -m http.server 8080`
4. Open `http://localhost:8080` in your browser

Note: opening `index.html` directly (`file://`) will not work — browsers block WebGL builds from loading their `.wasm`/`.data` files that way.

## 4. Rebuilding the WebGL build after scene/code changes

1. Close and reopen Unity (it doesn't hot-reload external scene file edits)
2. File > Build Profiles > select **Web** > Build
3. Check Compression Format is set to **Disabled**: Edit > Project Settings > Player > Web tab > Publishing Settings. If it's not Disabled, the browser throws `SyntaxError: Invalid or unexpected token` trying to load the compressed files.
4. Pick an output folder (e.g. `Build/`) and let it finish

## 5. SIM-IE integration (med-tech-builder)

1. Copy the fresh `Build/` output into `med-tech-builder/public/dvxr/` (overwrite the old one)
2. `cd med-tech-builder`
3. First time only: `npm install`
4. `npm run dev`
5. Open the local URL it prints > Simulations > Laboratory / Analytical Devices > Blood Analyzer, Centrifuge, or Spectrophotometer
6. Keep the backend (step 2) running in parallel — CORS is already enabled for local dev on any origin

## 6. Pull request status

Branch `add-dvxr-integration`, pushed to the fork at `github.com/azlaan428/med-tech-builder`, PR opened against `izma-m/med-tech-builder` main.

To run it, a reviewer (e.g. Izma) only needs `npm install` + `npm run dev` on her end, plus the backend running somewhere reachable with her own Groq key in `backend/.env`. Unity itself is not required on her side — the WebGL build is already committed under `public/dvxr/`.

## 7. Known limitations (to revisit later)

- The case is hardcoded to `cases/case_001.json` (always iron-deficiency anemia) — `BackendClient.cs` always calls `/start_case` with that path on scene load
- Centrifuge and Microscope stations will say "not relevant" for this case, since `case_001`'s hidden findings only cover haematology and spectrophotometer
- SIM-IE's catalog currently has 3 lab-device slugs (`blood-analyzer`, `centrifuge`, `spectro`); haematology is mapped onto "Blood Analyzer" for now — no dedicated microscope entry exists in her catalog yet
