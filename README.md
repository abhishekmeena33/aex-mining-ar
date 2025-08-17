# AEX GeoAR Bitcoin Mining (Unity) · Setup & Usage Guide

## 1) Overview
This project is a Unity-based GeoAR/QR game prototype. It uses camera access to scan a QR/image marker and trigger “mining” interactions, designed as a lightweight Pokémon Go–style experience tailored for energy x Bitcoin education.

---

## 2) Prerequisites
- **Operating System**: Windows 10/11 or macOS 12+ (Apple Silicon or Intel).
- **Unity Hub**: Install Unity Hub first (official download page).  
- **Unity Editor**: **Unity 6 LTS (6000.x)** installed via Unity Hub.  
- **Optional modules** depending on your target builds:
  - **Android Build Support** (includes Android SDK & NDK Tools, OpenJDK).
  - **WebGL Build Support** (for browser build).
  - **iOS Build Support** (macOS only).
- **Git** (recommended) or GitHub Desktop for cloning the repo.
- **Optional – Git LFS** if you see missing/broken binary assets in `Assets/`.

> Tip: If Unity Hub prompts you to install the **exact** editor version for this project, accept it. That ensures compatibility with the project’s `ProjectSettings/ProjectVersion.txt`.

---

## 3) Get the Project
### Option A — Clone with Git (recommended)
```bash
git clone https://github.com/abhishekmeena33/aex-mining-ar.git
```
Then open the cloned folder in Unity Hub (see next section).

### Option B — GitHub Desktop
1. File → Clone Repository…  
2. Paste the repo URL and choose a local path.  
3. When finished, **Open in Unity Hub**.

### Option C — Download ZIP (quick test)
1. On the repo page, click **Code → Download ZIP**.  
2. Unzip somewhere like `C:\Projects\aex-mining-ar` (Windows) or `~/Projects/aex-mining-ar` (macOS).  
3. Open in Unity Hub.

> If you suspect large assets didn’t download correctly, install **Git LFS**, then run `git lfs pull` in the repo folder and re-open the project.

---

## 4) Open the Project in Unity Hub
1. Launch **Unity Hub**.  
2. Go to **Projects → Add → Add project from disk** and select the cloned/unzipped folder.  
3. If Hub shows **“Install editor version”**, click it and install (select required build modules if you plan to build).  
4. Open the project.

---

## 5) First Run in the Editor
1. In the **Project** window, locate your main scene under `Assets/Scenes/` (for example, `Main.unity` or similar).  
2. Double-click the scene to open it.  
3. Press **Play** in the Unity toolbar to run in the Editor.  
4. If the project uses a map/QR library that needs a key (e.g., Mapbox), enter your token in the appropriate settings/ScriptableObject and save.

> Camera access inside the Editor is simulated; for real camera testing, build to **Android** or **iOS**.

---

## 6) Build Targets

### A) Android (APK/AAB)
1. Ensure **Android Build Support** is installed in Unity Hub (with SDK, NDK, OpenJDK).
2. In Unity: **File → Build Settings… → Android → Switch Platform**.
3. **Add Open Scenes** so your main scene is in **Scenes In Build**.
4. Connect an Android device (enable **Developer options** and **USB debugging**).
5. Click **Build** or **Build And Run** to produce an **.apk**/**.aab**.

**Troubleshooting**
- If **Android** is greyed out in Build Settings, re-install Android module (Hub → Installs → ⋮ → Add modules).
- If Gradle or SDK errors occur, open **Edit → Preferences → External Tools** and verify SDK/NDK/OpenJDK paths (Hub-installed defaults are recommended).

### B) WebGL (browser)
1. Ensure **WebGL Build Support** is installed in Unity Hub.
2. **File → Build Settings… → Web** (or **WebGL**) → **Switch Platform**.
3. **Add Open Scenes** and then **Build** to an empty folder like `Builds/WebGL`.
4. Host the output (contains an `index.html`, `Build/`, and `StreamingAssets/` folder) on any static hosting (e.g., GitHub Pages or internal web server).

### C) iOS (Xcode project, macOS only)
1. Ensure **iOS Build Support** is installed in Unity Hub.
2. Switch platform to **iOS** and **Build** to produce an Xcode project.
3. Open in **Xcode**, select your team/provisioning profile, then build/run on a connected device.

---

## 7) Game Usage – Step‑by‑Step (Player POV)
*(Refer to the gameplay video linked below.)*
1. **Launch the app**. On first launch, the app will request **camera permission** → tap **Allow**.
2. **Scan the marker**: Point the camera at the QR/image marker supplied with the game session.
3. **Mining trigger**: When the marker is detected, the mining UI/button/state appears.
4. **Interact**: Tap the mining action as prompted; watch the on‑screen progress/feedback.
5. **Result**: The app shows success/confirmation and any status/output (e.g., points/reward demo).
6. **Repeat** at other markers as needed.

**Gameplay walkthrough video**: [`aex-miner-btc.mp4`](https://drive.google.com/file/d/1Jeo0uC9zXzml4LYLyioqBBp1XFh7x6FB/view?usp=sharing).

---

## 8) Project Structure (high-level)
- `Assets/` – Game scripts, scenes, prefabs, shaders, and resources.  
- `Packages/` – Unity package manifest and lock file.  
- `ProjectSettings/` – Project and editor settings, including `ProjectVersion.txt`.  
- `Builds/` – (optional) Local output builds.  
- `Logs/` – Editor/Player logs (local only; safe to ignore).

---

## 9) Common Pitfalls & Fixes
- **“Missing Android SDK/NDK/OpenJDK”** → Reinstall **Android Build Support** with all subcomponents via Unity Hub.
- **“Android/Build And Run is greyed out”** → In **Build Settings**, select **Android** and click **Switch Platform**.
- **Map/API token errors** → Paste a valid token in the project’s config and re-run.
- **Broken/missing textures or models after clone** → Install **Git LFS** and run `git lfs pull`.
- **Editor version mismatch** → Install the exact editor version that the Hub requests, or check `ProjectVersion.txt` and install that version via Hub.

---

## 10) Credits & Links
- **Repository**: https://github.com/abhishekmeena33/aex-mining-ar
- **Unity Hub**: Official download page
- **Unity 6 LTS**: Editor series recommended for stability
- **Android build**: Use Android Build Support with SDK/NDK/OpenJDK
- **WebGL build**: Requires WebGL Build Support
- **Git LFS**: Install if large assets are missing after clone

---

### Appendix A — Verify Editor Version
- After cloning, open `ProjectSettings/ProjectVersion.txt` in a text editor to see the exact editor version used to save the project.
- In Unity Hub, go to **Installs → Install Editor** and select that version (or nearest 6000.x LTS).

