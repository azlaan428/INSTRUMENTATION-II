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
3. Compression is now **Gzip with Decompression Fallback on** (Edit > Project Settings > Player > Web tab > Publishing Settings) — this is smaller than the old "Disabled" setting and still works on a plain static server like `python -m http.server`, because the fallback decompresses client-side if the server doesn't send `Content-Encoding` headers. Worth a glance in Player Settings before building to confirm it still shows Gzip + Decompression Fallback checked.
4. Pick an output folder (e.g. `Build/`) and let it finish

## 5. Pointing the build at a hosted backend

Out of the box the build always calls `http://127.0.0.1:8000`, so it only works when the backend is running on the same machine that's viewing the page. To use a backend hosted elsewhere (Render, Railway, etc.), no rebuild is needed — just edit one file after building:

1. Open `Build/StreamingAssets/config.json`
2. Change it to: `{ "backendUrl": "https://your-backend-url.onrender.com" }`
3. Reload the page — the build reads this file at startup and falls back to `127.0.0.1:8000` if it's missing or unreachable

### Deploying the backend itself (Render)

A `render.yaml` is committed at the repo root. To deploy:

1. Push this repo to GitHub (already done — `github.com/azlaan428/INSTRUMENTATION-II`)
2. On render.com: New > Blueprint > connect the repo > it reads `render.yaml` and provisions a Python web service rooted at `backend/`
3. When prompted, set `GROQ_API_KEY` to your own key — it's never stored in the repo or in `render.yaml` (marked `sync: false`), only in Render's dashboard
4. Render builds with `pip install -r requirements.txt` and starts with `uvicorn api:app --host 0.0.0.0 --port $PORT`
5. Copy the `https://dvxr-backend-xxxx.onrender.com` URL it gives you into `config.json` as above

Note: the free Render plan has limited RAM, and this backend's stack (LangChain, Chroma, onnxruntime) isn't tiny. If it fails to start or gets killed under load, a paid plan (or Railway) gives it more headroom — this hasn't been load-tested on the free tier yet.

CORS is already wide open (`allow_origins=["*"]`) in `backend/api.py`, so a browser calling a hosted backend from a different origin (e.g. the SIM-IE site) isn't blocked.

## 6. SIM-IE integration (med-tech-builder)

1. Copy the fresh `Build/` output into `med-tech-builder/public/dvxr/` (overwrite the old one)
2. `cd med-tech-builder`
3. First time only: `npm install`
4. `npm run dev`
5. Open the local URL it prints > Simulations > Laboratory / Analytical Devices > Blood Analyzer, Centrifuge, or Spectrophotometer
6. Keep the backend running in parallel — either locally (step 2 above) or hosted (step 5 above), with `config.json` pointed at whichever one you're using

The embed now passes which catalog tile was clicked through as `?device=blood-analyzer` / `centrifuge` / `spectro` on the iframe URL. Unity reads that on startup and walks the player straight to the matching instrument station — Blood Analyzer puts you at haematology, Centrifuge and Spectrophotometer at their own stations. It's still one shared scene (all four stations exist in the same space); this just skips the walk to the right one depending on which tile launched it. If the param is missing or unrecognized, the player just spawns at the scene's normal starting point.

## 7. Pull request status

Branch `add-dvxr-integration`, pushed to the fork at `github.com/azlaan428/med-tech-builder`, PR opened against `izma-m/med-tech-builder` main.

To run it, a reviewer (e.g. Izma) only needs `npm install` + `npm run dev` on her end, plus the backend running somewhere reachable (local or hosted, see section 5) with her own Groq key in `backend/.env`. Unity itself is not required on her side — the WebGL build is already committed under `public/dvxr/`.

## 8. Setting it up on a fresh machine (e.g. Izma's, at uni)

The main project now lives at **github.com/azlaan428/INSTRUMENTATION-II**. Cloning it and adding the `.env` is not quite the whole story — two more things are needed:

1. Clone it: `git clone https://github.com/azlaan428/INSTRUMENTATION-II.git`
2. Create `backend/.env` with her own `GROQ_API_KEY=...` (yours isn't in the repo, by design)
3. Set up Python deps — `venv/` is gitignored, so: `cd backend`, `python -m venv venv`, `venv\Scripts\activate`, `pip install -r requirements.txt`
4. Install Unity Editor **6000.3.11f1** (with Windows Build Support) if she wants to open the actual project — the first open will re-import everything from scratch (`Library/` is excluded from git on purpose) and can take several minutes

Shortcut if she only needs to see it run, without installing Unity: pull the SIM-IE PR branch instead and serve `public/dvxr` with `python -m http.server`, pointed at the same backend (local or hosted — section 5). No Unity install needed for that path.

## 9. Known limitations (to revisit later)

- The case is hardcoded to `cases/case_001.json` (always iron-deficiency anemia) — `BackendClient.cs` always calls `/start_case` with that path on scene load
- Centrifuge and Microscope stations will say "not relevant" for this case, since `case_001`'s hidden findings only cover haematology and spectrophotometer
- SIM-IE's catalog currently has 3 lab-device slugs (`blood-analyzer`, `centrifuge`, `spectro`); haematology is mapped onto "Blood Analyzer" for now — no dedicated microscope entry exists in her catalog yet
- The hosted-backend deploy (section 5) hasn't been tested end-to-end yet — do a real run through it before relying on it for a demo
