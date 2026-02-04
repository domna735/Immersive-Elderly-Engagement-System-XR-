
# Immersive Elderly Engagement System: 360° Virtual Walk + 3D Reconstruction
## (Unity + Joy‑Con Interaction, 360 Capture, Photogrammetry / Point‑Cloud Assets)

## Executive summary (CV / poster version)

This project designs and deploys an immersive digital experience for underprivileged elderly residents in Yunnan, combining:

- **360° virtual walks** (video-based exploration of culturally significant locations)
- **High‑fidelity 3D reconstruction** (photogrammetry/point-cloud assets of familiar environments)
- **Unity interaction design with Joy‑Con motion controls** to support intuitive “walking”, navigation, and engagement

During on-site deployment and user testing, we observed increased emotional engagement, nostalgia, and social interaction among participants, demonstrating how immersive technologies can support well‑being, memory, and digital inclusion.

**Keywords**: Unity, Insta360, drone imaging, LumaAI photogrammetry, point clouds (`.ply`), 360° video, accessibility design, interaction design, service learning.

> Note on sources: Technical details below are grounded in the `Joywalk_Tut/` Unity project and the workspace datasets; the “service-learning reflections” section is based on the narrative you provided (qualitative outcomes, challenges, and proposals).

---

## 1. Project overview

### 1.1 What is built in this workspace

This workspace contains a Unity application (`Joywalk_Tut/`) that implements an **interactive virtual-tour / “joy-walk” experience** built around:

- A **Main Menu** scene where the user browses multiple destinations/videos.
- A **Game Scene** that plays a selected video clip and overlays UI (progress, distance, steps).
- **Nintendo Joy-Con** integration (via HID) for menu navigation, camera control, and “activity-driven” video play/pause.

In addition, the workspace includes supporting assets and references:

- A large collection of **3D/photogrammetry / point-cloud data** and `.ply` files under `2s01_3d_all/`.
- A full copy of **UnityGaussianSplatting-1.0.0** (MIT) as a reference / optional point-based rendering component.
- Local Unity editor installs (`2022.3.47f1/`, `2022.3.57f1/`) and a shortcut for Unity 6000.

### 1.2 Target users and design intent

The application is designed for **elderly users with limited digital literacy**, prioritizing:

- Simple, repeatable controls (Joy‑Con buttons + stick)
- Motion-driven feedback (video playback responds to activity)
- Familiar and emotionally resonant content (virtual recreation of known places + local cultural sites)

---

## 2. Toolchain & environment

### 2.1 Unity version (project)

The Unity project `Joywalk_Tut/` is configured for:

- **Unity Editor**: `6000.0.37f1` (Unity 6)
	- Source: `Joywalk_Tut/ProjectSettings/ProjectVersion.txt`

### 2.2 Packages (project)

`Joywalk_Tut/Packages/manifest.json` shows the project relies mainly on Unity built-in packages and features:

- UI: `com.unity.ugui`
- Timeline: `com.unity.timeline`
- Video: `com.unity.modules.video`
- Visual Scripting: `com.unity.visualscripting`
- Collaboration proxy: `com.unity.collab-proxy`

### 2.3 Additional Unity installs (workspace)

The workspace also includes offline Unity editor distributions:

- `2022.3.47f1/`
- `2022.3.57f1/`

These are not the active version for `Joywalk_Tut/` but are relevant because the Gaussian Splatting package targets Unity `2022.3`.

---

## 3. Workspace / repository structure

### 3.1 Main Unity project

`Joywalk_Tut/` is a complete Unity project folder containing:

- `Assets/` — scenes, scripts, resources, images, plugins
- `Packages/` — package manifest + lock file
- `ProjectSettings/` — Unity configuration and build scenes
- `Library/`, `Logs/`, `obj/` — editor-generated caches (large)

Development/IDE artifacts also present:

- `.vsconfig` — Visual Studio workload hint (Managed Game)
- `.vscode/` — VS Code launch/settings for the project
- `Joywalk_Tut.sln` and `Assembly-CSharp.csproj` — generated solution/project files (Unity may regenerate them)

### 3.2 Media & datasets

Key content folders:

- `Joywalk_Tut/Assets/Resources/VideoClips/` — in-game selectable videos
	- `1.mp4`, `2.mp4`, `3.mp4`, `4.mp4`
	- `Simona 博物馆.mp4`, `團山.mp4`, `建水古城.mp4`, `雙龍橋.mp4`

- `Joywalk_Tut/Assets/Images/` — UI icons + preview images (e.g., `VideoPreview1.jpg` …)

- `Joywalk_Tut/Assets/Videos/` — additional media and render targets
	- `PolyU360.mp4`
	- `VideoRenderer.renderTexture`
	- `360Skybox.mat`

- `2s01_3d_all/` — large collection of 3D/point cloud assets and related documents
	- Multiple folders named in Chinese (e.g., `孔子廟/`, `思樂亭/`, `茶館內/`)
	- Multiple `.ply` files such as `四水归堂.ply`, `西南联大.ply`, and other point cloud folders
	- `asm 360/DCIM/` indicates 360 capture source media

### 3.3 Gaussian Splatting package (reference)

- `UnityGaussianSplatting-1.0.0/UnityGaussianSplatting-1.0.0/`
	- Contains a Unity package implementing **3D Gaussian Splatting rendering** and tooling.
	- The package manifest declares Unity `2022.3` compatibility and depends on Burst/Collections/Mathematics.

---

## 4. Scenes & user flow

### 4.1 Build scenes

`Joywalk_Tut/ProjectSettings/EditorBuildSettings.asset` includes two enabled scenes:

1. `Assets/Scenes/MainMenu.unity`
2. `Assets/Scenes/GameScene.unity`

Other scenes present in `Assets/Scenes/` (e.g., `Step2Finished.unity`, `Step3Finished.unity`, `Step4Finished.unity`, `JoyconLibDemo.unity`) appear to be development/testing or milestone scenes.

### 4.2 User journey

1. **Main Menu** (`MainMenu.unity`)
	 - UI uses a horizontal scroll view.
	 - User selects a destination/video.
	 - Selection loads `GameScene` with a chosen video clip name.

2. **Game Scene** (`GameScene.unity`)
	 - Loads and plays the selected video from `Resources/VideoClips/`.
	 - Joy-Con input controls camera motion.
	 - Video auto-pauses when user activity is low (gyro threshold logic), and resumes when movement increases.
	 - UI overlays show progress and computed “distance” and “steps”.
	 - A settings panel can pause/resume and return to Main Menu.

---

## 5. Input & interaction design

### 5.1 Joy-Con integration architecture

The project integrates Joy-Con using a HID-based library stored inside the project:

- `Assets/JoyconLib_scripts/`
	- `JoyconManager.cs` enumerates devices via `hidapi` and maintains a list of connected Joy-Cons.
	- `Joycon.cs` provides button/stick/IMU APIs and a polling thread.
	- `HIDapi.cs` contains the P/Invoke declarations.

Native plugins are present under:

- `Assets/JoyconLib_plugins/win64/hidapi.dll`
- `Assets/JoyconLib_plugins/win32/hidapi.dll`
- `Assets/JoyconLib_plugins/mac/hidapi.bundle`

### 5.2 Controls (Joy-Con)

Based on project scripts:

**Main Menu** (`ScrollViewController`)

- D-Pad Left: previous item
- D-Pad Right: next item
- Shoulder 2: confirm / load selected video into Game Scene

**Game Scene** (`PlayerManager`, `SettingPanel`)

- Stick: rotate camera (yaw/pitch)
- IMU gyro magnitude: controls video play/pause
	- above threshold ⇒ play
	- below threshold for a duration ⇒ pause
- Shoulder 2: open settings panel (and pauses video)
- D-Pad Down: close settings panel (and resumes video)
- D-Pad Up: return to Main Menu (from settings panel)

### 5.3 Mouse fallback

`CameraController` attempts to use custom input axes (`JoyHorizontal`, `JoyVertical`) when Joy-Cons are connected; otherwise it uses `Mouse X` and `Mouse Y`.

Note: `JoyHorizontal` / `JoyVertical` are **not defined** in `ProjectSettings/InputManager.asset` (only `Horizontal`/`Vertical` exist). If `CameraController` is used in a scene while Joy-Cons are connected, Unity may log warnings about missing axes.

---

## 6. Core code modules (C#)

This section documents the key scripts and their responsibilities.

### 6.1 Scene / navigation

**`Assets/Scripts/LoadSceneManager.cs`**

- Singleton that persists across scenes (`DontDestroyOnLoad`).
- Stores a `VideoClipName` parameter.
- Exposes `LoadSceneWithVideo(videoClipName)` which sets the parameter and loads `GameScene`.

**`Assets/Scripts/VideoButton.cs`**

- Attaches to UI buttons.
- On click, calls `LoadSceneManager.Instance.LoadSceneWithVideo(videoClipName)`.

### 6.2 Main menu UI logic

**`Assets/Scripts/ScrollViewController.cs`**

- Manages a horizontal `ScrollRect` for menu item browsing.
- Tracks `currentIndex` and performs smooth scrolling via coroutine.
- Uses Joy-Con D-Pad for previous/next and Shoulder 2 to confirm selection.
- On confirm, converts index to a clip name (string of `currentIndex+1`) and loads `GameScene`.

### 6.3 Game scene: video + camera + “walking” simulation

**`Assets/Scripts/PlayerManager.cs`**

- Reads Joy-Con stick/gyro/accelerometer.
- Camera control:
	- Stick drives yaw/pitch rotation of `playerCam`.
	- Rotation sensitivity is configurable via a UI `Slider` (`rotationSlider`).
- Video control:
	- Loads selected `VideoClip` via `Resources.Load<VideoClip>("VideoClips/" + clipName)`.
	- Uses a low-pass filtered gyro magnitude to decide whether to play or pause.
	- Adjustable “swing” sensitivity maps slider range `50..150` to gyro threshold `0.5..1.5`.
- Step counter:
	- Detects steps using changes in acceleration Y.
	- Uses cooldown and threshold values and writes to UI text (label `步數`).

### 6.4 Game scene: settings and panels

**`Assets/Scripts/SettingPanel.cs`**

- Opens/closes a settings panel.
- Pauses video while settings are open and resumes when closed.
- Allows returning to Main Menu via D-Pad Up.

**`Assets/Scripts/PanelManager.cs`**

- Generic helper: toggles the active state of the GameObject it’s attached to.

### 6.5 Game scene: progress / end-of-video UI

**`Assets/Scripts/VideoProgress.cs`**

- Tracks video playback and updates a UI progress bar (`Slider`).
- Computes a “distance” string `路程: {time/1000:0.0}公里` and updates UI.
- When video reaches the end (`loopPointReached`), shows an end panel and copies final values.

### 6.6 Utility

**`Assets/Scripts/QuitGame.cs`**

- Provides `ExitGame()` calling `Application.Quit()`.

**`Assets/Scripts/CameraContorller.cs`** (class name: `CameraController`)

- Rotates camera by mouse (fallback) or joystick input.
- Uses undefined axes `JoyHorizontal` / `JoyVertical` (see section 5.3).

---

## 7. Data assets & content notes

### 7.1 Video content

The interactive tour content is stored as `.mp4` and loaded at runtime via Unity `Resources`.

- This enables straightforward dynamic selection by name (string), but also has tradeoffs:
	- `Resources/` content is included in builds and can increase build size.
	- AssetBundle/Addressables would scale better for large datasets.

### 7.2 Images / UI

The project includes:

- Menu preview images (`VideoPreview1.jpg` … `VideoPreview4.jpg`)
- Icons (`settings.png`, `run.png`, etc.)
- Destination images in Chinese-named files (e.g., `雙龍橋.jpeg`).

### 7.3 3D / point cloud source data

`2s01_3d_all/` appears to be the source dataset for cultural heritage/architectural scenes and point clouds.

- Contains multiple `.ply` files and multiple folders with `.ply` subfolders.
- Includes separate PDF reports and presentation documents.
- Includes `asm 360/DCIM/` indicating raw capture sources.

### 7.4 Capture & reconstruction pipeline (project intent + workspace evidence)

Based on the project statement and the files present in this workspace, the production pipeline can be described as:

- **360° capture**: captured on-site using Insta360 (and additional drone imaging per project brief).
	- Workspace evidence: `Joywalk_Tut/Assets/Resources/VideoClips/*.mp4` and `Joywalk_Tut/Assets/Videos/PolyU360.mp4`; raw capture folder pattern present under `2s01_3d_all/asm 360/DCIM/`.
- **3D reconstruction**: reconstructed environments using photogrammetry tooling (LumaAI per project brief) to produce 3D models / point clouds.
	- Workspace evidence: multiple `.ply` assets under `2s01_3d_all/`.
- **Unity integration**: build an interactive application that combines video playback, UI overlays, and Joy‑Con interaction.
- **Optional advanced rendering**: the included `UnityGaussianSplatting-1.0.0` package provides a path to render point-based reconstructions with higher fidelity than simple mesh/video approaches.

---

## 8. Third-party components

### 8.1 JoyconLib (HID-based)

This project embeds a Joy-Con HID integration:

- Enumerates Joy-Cons by vendor/product IDs and communicates via `hidapi`.
- Provides IMU readings (gyro/accel), stick values, and button states.
- Includes rumble support.

### 8.2 UnityGaussianSplatting (MIT)

The workspace includes `UnityGaussianSplatting-1.0.0` (MIT) by Aras Pranckevičius.

- Supports BiRP/URP/HDRP integration.
- Known platform notes from its documentation:
	- Intended for DX12/Metal/Vulkan; DX11/OpenGL paths are not supported.
- Declares Unity `2022.3` as the target version in its `package.json`.

This component is not clearly wired into `Joywalk_Tut/` in the current workspace structure, but is available as a package/reference for point-cloud visualization.

---

## 9. How to run / reproduce

### 9.1 Open in Unity

1. In Unity Hub, add the project folder: `Joywalk_Tut/`.
2. Open using Unity `6000.0.37f1` (to match `ProjectVersion.txt`).
3. Open `Assets/Scenes/MainMenu.unity`.
4. Press Play.

### 9.2 Joy-Con setup (Windows)

1. Pair Joy-Con(s) via Bluetooth in Windows.
2. Ensure the project has the correct native plugin (already included): `Assets/JoyconLib_plugins/win64/hidapi.dll`.
3. In the scene, ensure `JoyconManager` GameObject exists.
4. Run the scene; `JoyconManager` will enumerate Joy-Cons and attach.

---

## 10. Deployment, user testing & reflections (service-learning)

This section summarizes the **service-learning outcomes** and reflective write-up you provided for deployment at **麻栗坡鎮中心敬老院**.

### 10.1 Personal observations and experiences

- Many seniors were initially hesitant when introduced to 360° Virtual Walk and 3D Reconstruction.
- Over time, participants shifted from skepticism to curiosity and joy.
- A key moment described was an elderly participant recognizing the virtual recreation of the welfare center, triggering nostalgia and connection.
- As users became comfortable with the interface, they began sharing stories and memories, turning the experience into a blended space of learning + emotional support.

### 10.2 Encountered difficulties and challenges

- **Technical integration**: occasional glitches and synchronization issues (e.g., momentary 360 video lag) disrupted immersion.
- **Communication barriers**: limited prior exposure to digital devices required simpler explanations and more patient instruction, with cultural/language adaptation.
- **On-site logistics**: facility constraints (space, power fluctuations, ambient noise) made setup and pacing harder.

### 10.3 Improvement proposals (technology + service)

- **Enhanced communication & training**
	- Step-by-step visual aids, simplified user manuals, and short trial sessions to acclimatize participants.
- **Robust testing & iterative design**
	- More live-environment testing, feedback loops, and redundancy/error-checking to reduce disruptions.
- **Increased on-site support**
	- Additional “digital ambassadors” to provide one-on-one help during sessions.
- **User-centric interface improvements**
	- Larger fonts, simplified navigation, and control schemes that map to natural gestures.
	- Co-design and usability testing with elderly participants earlier in development.

### 10.4 Recommendations for social structure / policy changes

- **Digital inclusion policies**: subsidized digital literacy programs targeted to elderly users.
- **Community-centric collaboration**: partnerships across public institutions, technology companies, and community organizations.
- **Accessibility mandates & incentives**: grants/tax breaks for inclusive design; minimum accessibility standards for public digital services.
- **Long-term funding**: sustained resources for community digital hubs with training/support.

### 10.5 Learning gains, outcomes, and guiding theme

- **Learning gains**: applying digital divide theory, information ethics, and inclusive design in a real setting.
- **Community outcomes (qualitative)**: observed mood improvement and engagement; staff appreciation for technology-driven engagement.
- **Guiding theme** (as provided): “Empathetic technology, delivered with sincere human connection and collaborative dedication, can uplift broken spirits by bridging the digital divide.”

---

## 11. Known limitations & recommended improvements

- **Input axis mismatch**: `CameraController` uses `JoyHorizontal` / `JoyVertical`, but these axes do not exist in `InputManager.asset`.
	- Fix options: rename to existing `Horizontal`/`Vertical`, or add new axes, or migrate to the new Input System.

- **Video/Resources scalability**: storing many large `.mp4` files in `Resources/` can bloat builds.
	- Consider Addressables or AssetBundles for scaling.

- **Step detection accuracy**: current step detection uses simple thresholding on accelerometer Y.
	- Consider filtering + peak detection tuned per-device, and calibration.

- **Robust Joy-Con handling**: currently assumes index `jc_ind = 0`.
	- Consider selecting left/right Joy-Con, handling disconnects, and UI for connection state.

---

## 12. Conclusion

`Joywalk_Tut` is a Unity-based interactive tour prototype that combines:

- Video-driven exploration (selectable clips)
- Joy-Con navigation + IMU-driven interaction (activity-based playback)
- UI overlays for progress and “walking” metrics (distance + step count)

The broader workspace contains a significant dataset of `.ply` point clouds and an external Gaussian Splatting package, indicating an extended scope toward 3D/point-cloud visualization alongside the current video-based experience.

