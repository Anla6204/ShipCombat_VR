
```markdown
# 1. Project Overview

**Project Type:** 3D Naval Combat Game Prototype featuring realistic water physics and islands.
**Target Platforms:** Standalone Windows 64-bit.
**Core Features / Pillars:**
- Physically based ship combat and buoyancy using Suimono Water System.
- Realistic HDRP lighting and sky setup with island terrain.
- Third-person player controller integrated with Starter Assets.
- Cinemachine-based camera follow system.
- Modular ship prefabs with island environment and terrain physics.
- Dynamic splash effects and water interactions.
- VR-ready setup (from naming convention: ShipCombat_VR).

# 2. Gameplay Flow / User Loop

**Major States:** Menu Scene → Map 1 (Gameplay) → Demo Scenes (Advanced Water Demo).
**Core Loop:**
- Player launches game and enters Menu scene.
- Player interacts with a 3D setup, chooses map or ship.
- Transition to Map 1 gameplay where PlayerArmature interacts with Island terrain and water simulation.
- Real-time rendering of environment using HDRP.
- Scene ends or resets via in-engine transitions between playable water combat setups.

**State Transitions:**
- Menu Scene (Assets/Scene/Menu.unity) loads Map 1.unity when starting gameplay.
- Once gameplay ends or resets, transitions again to Menu Scene.

# 3. Architecture (Runtime + Editor)

**Runtime Systems:**
- **Player System:** StarterAssets ThirdPersonController driving movement and camera control.
- **Physics System:** Custom `BuoyancyOnWater.cs` and `WaterPhysicsTrigger.cs` handle water surface interaction.
- **Visual FX System:** Suimono (fx_mist_waterfall, fx_Splash, fx_bubbles) generates environment particle effects.
- **Camera System:** Cinemachine camera follow under PlayerFollowCamera.
- **Input System:** New InputSystem setup via `StarterAssets.inputactions` and virtual joystick for mobile adaptation.
- **Rendering Pipeline:** HDRP High Fidelity, configured via Settings/HDRP High Fidelity.asset.

**Editor Tooling:**
- Scene organization by environment grouping.
- HDRP VolumeProfiles for baked light and fog.
- Modular prefabs for terrain, boats, islands.

**Entry Points:**
- Starting Scene: `Assets/Scene/Map 1.unity`.
- Main controller: `ThirdPersonController.cs` under StarterAssets.

**Patterns & Communication:**
- Event-driven triggers (`WaterPhysicsTrigger.cs`) interact with the water controller via Collider/Trigger volumes.
- Prefab reuse based on standard naming convention (rock01, PalmTreeSingle, Warship model sets).
- Cinemachine and StarterAssets Input system combined using MVC-like separation (Input → Controller → Camera).

# 4. Scene Overview & Responsibilities

**Scene List:**
1. **Menu.unity:** Boot/Main Menu Scene.
2. **Map 1.unity:** Main gameplay map – ocean, island terrain, warships, player character.
3. **Playground.unity:** StarterAssets demo scene – general character control and platform physics.
4. **Suimono2_Advanced_Demo.unity:** Advanced water and buoyancy examples.
5. **Suimono2_Buoyancy_Demo.unity:** Simplified water buoyancy visualization.

**Loading Strategy:** Single-scene loading flow (Menu → Map1, etc.). Occasional additive loading for demo visual effects.

**Responsibilities:**
- **Menu:** UI, sky, terrain display.
- **Map 1:** Main combat gameplay logic – terrain, island and warships.
- **Playground:** Physics testing ground, tutorial or debug zone.
- **Suimono Demo Scenes:** Physics verification / water visual tuning.

**Constraints:**
- Scenes expect correct HDRP Asset in GraphicsSettings.
- Suimono module must be active for buoyancy physics.
- Persistent prefabs: PlayerArmature, PlayerFollowCamera.

# 5. UI System

**Framework:** UGUI and StarterAssets VirtualInput prefabs.

**Navigation:**
- Uses UI Canvas with joystick prefabs (`UI_Canvas_StarterAssetsInputs_Joysticks.prefab`).
- Touch-based UI for mobile input overlay.

**Binding Logic:**
- Input system actions bound through StarterAssets InputActionAsset.
- UIVirtualJoystick and UIVirtualButton scripts control PlayerArmature via Input.

**UI Style:**
- Circular beveled icons (UI_Circle_Bevel_Base.png).
- Faded circles and motion icons (UI_Circle_Faded.png).
- Symbols for movement, look, sprint, and jump.
- Consistent minimalist blue/grey HDRP color palette.

# 6. Asset & Data Model

**Asset Style:**
- 3D realistic-stylized maritime and tropical island assets.
- HDRP lighting, physically-based materials (metallic-roughness). High poly, HD shaders.

**Data Formats:**
- Scene references, Prefabs for environment and ships.
- ScriptableObjects: VolumeProfiles and Rendering assets.
- Suimono presets stored as `.txt` configuration.

**Asset Organization:**
- `/Environment/` – core gameplay map.
- `/Models/` – warship and island prefabs.
- `/SUIMONO - WATER SYSTEM 2/` – all water physics and FX components.
- `/StarterAssets/` – player controller and camera system.

**Naming & Versioning Rules:**
- Prefabs start with prefix equal to category (PalmTree, Warship, Terrain).
- Textures follow `texture_diffuse`, `texture_normal`, `texture_metallic-texture_roughness` naming.
- Scene names reflect purpose (`Menu`, `Map 1`, `Playground`).

# 7. Project Structure (Repo & Folder Taxonomy)

**Folder Layout:**
- Art (Textures/Materials)
- Environment (Prefabs + Map assets)
- Models (Ships/Islands/Trees)
- Scripts (Gameplay logic)
- SUIMONO - WATER SYSTEM 2 (Water, FX, Shaders, Audio)
- StarterAssets (Player and mobile systems)
- Scene (Menu and Map)

**Content Locations:**
- Prefabs for combat maps and objects in Environment.
- Suimono prefabs under `/SUIMONO - WATER SYSTEM 2/PREFABS`.
- Player controller and camera under `StarterAssets/ThirdPersonController`.

**Conventions:**
- Single terrain per environment.
- “selected.glb” model imports follow consistent folder convention.

# 8. Technical Dependencies

**Unity & Pipeline:** Unity 6000.3.3f1; HDRP High Fidelity.
**Third-Party Packages:** Suimono Water System 2, StarterAssets ThirdPersonController, Cinemachine, TextMeshPro, InputSystem.
**External Services:** None (Standalone game prototype).

# 9. Build & Deployment

**Build Steps:**
1. Ensure HDRP asset assigned in GraphicsSettings.
2. Open `Assets/Scene/Map 1.unity`.
3. Go to File > Build Settings > StandaloneWindows64.
4. Include Menu and Map 1 scenes.
5. Press Build.

**Supported Platforms:** Standalone Windows 64-bit (DirectX, HDRP compatible).

**CI/CD:** None configured; manual build workflow.

**Environment Requirements:** Active HDRP, Suimono module prefab present.

# 10. Style, Quality & Testing

**Code Style:**
- C# scripts use PascalCase class names (e.g., `BuoyancyOnWater`).
- Clean MonoBehaviour implementation; Start/Update lifecycle.
- Public serialized fields for inspector exposure.

**Performance Guidelines:**
- HDRP volumetric fog optimization.
- Avoid excessive real-time reflection probes.
- Combine water physics computation under limited update frequency.

**Testing Strategy:**
- Manual in PlayMode for buoyancy and player control on island map.
- EditMode tests via Unity Test Framework.
- Sample scenes validate system integration (Playground, Suimono demos).

**Validation Rules:**
- All prefabs must compile under HDRP.
- Water shaders validated in Preview.

# 11. Notes, Caveats & Gotchas

**Known Issues:**
- Suimono water effects can conflict with HDRP reflections.
- High GPU cost under HDRP when running Volumetric Fog + Reflection.

**Dependency Rules:**
- If editing `BuoyancyOnWater.cs`, ensure water colliders updated.
- Updating HDRP profile requires reassigning to VolumeProfile in scene.

**Deprecated Systems:**
- None identified; uses latest HDRP and InputSystem.

**Platform Caveats:**
- HDRP may not run properly on low-end GPUs; disable volumetric fog for performance.
- VR extension compatibility not fully tested.
```