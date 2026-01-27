
```markdown
# 1. Project Overview

**Project Title:** ShipCombat_VR

**Project Type:** 3D immersive environment simulation with Starter Assets and third-party SUIMONO water system.

**Target Platforms:** Standalone Windows 64-bit (VR compatible).

**Render Pipeline:** High Definition Render Pipeline (HDRP High Fidelity).

**Core Pillars / Features:**
- HDRP-based realistic lighting and sky systems.
- Third-person player controller derived from Unity StarterAssets.
- Mobile-compatible virtual joystick and input system.
- Ocean simulation and buoyancy physics using SUIMONO 2 system.
- Modular test scenes for environment, water, and terrain rendering.

# 2. Gameplay Flow / User Loop

**Player Experience Flow:**
1. **Startup** → Boot into entry scene `Assets/Scene/An.unity`.
2. **Initialization** → Load terrain, ocean, player armature, and follow camera.
3. **Gameplay Loop:** Exploration, movement, jump, and sprint using joystick or keyboard bindings.
4. **Extended Environment Demos:** SUIMONO demo scenes simulate water interaction, buoyancy, and particle FX.

**Major States:**
- Main Menu / Initialization (implicit in An.unity)
- Active Gameplay (PlayerArmature active; Real-time camera follow)
- Testing / Sandbox (Playground and SUIMONO demo environments)

**State Transitions:** Loading occurs through scene reactivation or manual switching via Unity Editor (no runtime scene management yet configured).

# 3. Architecture (Runtime + Editor)

**Runtime Systems:**
- **ThirdPersonController.cs** manages locomotion, sprint, jump, and environmental collisions.
- **UICanvasControllerInput.cs** sends axis data from UI_Virtual_Joystick to InputSystem.
- **SUIMONO_Module** manages fluid dynamics, reflections, and caustics in demo scenes.
- **Cinemachine** (PlayerFollowCamera/cm) handles smooth camera motion.

**Editor Tooling:**
- HDRP settings for visual calibration.
- Terrain editing via Terrain Layers in SUIMONO assets.

**Entry Points:** Initial scene `An.unity` executes environment rendering and initializes player prefab hierarchy.

**Patterns & Communication:**
- Event-driven input via New Input System.
- Prefab-based composition for modular components.
- Direct scene hierarchy initialization—no custom scene manager script is observed.

# 4. Scene Overview & Responsibilities

| Scene Name | Purpose |
|-------------|----------|
| An.unity | Main entry scene containing terrain, ocean, and player with HDRP lighting setup. |
| Châu.unity, Mạnh.unity, Tâm.unity | Simple lighting and camera tests with environmental models. |
| Playground.unity | Third-person controller sandbox for movement and camera validation. |
| Suimono2_Advanced_Demo.unity | Full water system test (buoyancy, caustics, collisions, FX). |
| Suimono2_Buoyancy_Demo.unity | Minimal buoyancy and slider-based water property control example. |

**Loading Strategy:** Single-scene loading pattern; each demo is self-contained.

**Responsibilities:**
- An.unity owns PlayerArmature, PlayerFollowCamera, and environmental rendering.
- SUIMONO demo scenes own water surface prefabs and controller markers.

**Constraints:**
- Water demo scenes require SUIMONO_Module prefab presence for proper function.
- HDRP volume profiles must remain linked under Settings/HDRPDefaultResources.

# 5. UI System

**Framework:** UGUI + Mobile Virtual Input Prefabs.

**Key Components:**
- **UI_Canvas_StarterAssetsInputs_Joysticks** handles look and move input.
- **UI_EventSystem.prefab** provides input routing.

**Navigation:** Manual activation of UI prefabs within mobile scene hierarchy.

**Binding Logic:** Input actions (`Move`, `Look`, `Jump`, `Sprint`) routed via `StarterAssetsInputs.cs` → `ThirdPersonController.cs`.

**UI Style:** Circular bevel icons, high contrast sprites in `StarterAssets/Mobile/UI`. Designed for thumb-friendly radius spacing.

# 6. Asset & Data Model

**Art Direction:** Stylized realistic HDRP environment with reflective ocean shader, palm vegetation, and structured meshes.

**Data Formats:**
- ScriptableObjects for HDRP Profiles.
- Prefabs for player, camera, environment props.
- TextAssets for SUIMONO water presets.

**Asset Organization:** Structured folders per domain:
- `StarterAssets/ThirdPersonController` for core logic and prefabs.
- `SUIMONO - WATER SYSTEM 2` for water and environment resources.
- `Art/` for island map textures and materials.

**Naming & Versioning:** Prefix conventions (`mat_`, `tex_`, `fx_`, `UI_`) with consistent case and underscores.

# 7. Project Structure (Repo & Folder Taxonomy)

**High-Level Layout:**
- **Assets/** Main source directory.
  - **StarterAssets/** – Default Unity third-person controller and mobile utilities.
  - **SUIMONO - WATER SYSTEM 2/** – Third-party ocean and buoyancy system.
  - **Settings/** – HDRP Global and Volume profiles.
  - **Scene/** – Core gameplay scenes (An, Châu, Mạnh, Tâm).
  - **Scenes/** – StarterAssets Playground demo.
  - **Art/** – Simple map and material resources.

**Conventions:** Prefab naming reflects scale or part (e.g., Box_350x250x200_Prefab). All materials use `mat_` prefix.

# 8. Technical Dependencies

**Unity Version:** 6000.3.3f1 NET_Standard_2_0 API level.

**Render Pipeline:** HDRP High Fidelity with associated profiles under Settings.

**Main Packages:**
- com.unity.inputsystem (v1.17.0)
- com.unity.cinemachine (v2.10.5)
- com.unity.render-pipelines.high-definition (v17.3.0)
- com.unity.visualscripting (v1.9.9)
- com.unity.ai.toolkit (v1.5.0-pre.2)

**Third-Party Integrations:**
- **SUIMONO - Water System 2**
- **StarterAssets ThirdPersonController Framework**

No online services or multiplayer SDK observed.

# 9. Build & Deployment

**Build Steps:**
1. Open `An.unity` as entry scene.
2. Ensure HDRP asset reference in PlayerSettings → Graphics.
3. Switch target platform to Windows64.
4. Click **Build & Run**.

**Supported Platforms:** StandaloneWindows64, HDRP-capable GPUs.

**CI/CD:** Not configured; manual builds expected.

**Environment Requirements:** HDRP graphics cards (DX12-capable).

# 10. Style, Quality & Testing

**Code Style:** Standard Unity C# style; MonoBehaviour naming follows PascalCase. Prefabs and input maps use camelCase for actions.

**Performance Guidelines:**
- Avoid excessive particle FX in HDRP.
- Limit high-poly vegetation meshes.
- Keep reflection probe count optimized.

**Testing Strategy:**
- PlayMode testing via starter scenes.
- Manual terrain, lighting, and physics checks via HDRP Profile toggles.

**Validation Rules:**
- Ensure Player prefab includes AnimatorController `StarterAssetsThirdPerson.controller`.
- Verify InputActionAsset properly bound in `StarterAssets.inputactions`.

# 11. Notes, Caveats & Gotchas

**Known Issues:**
- SUIMONO shader performance may lag on non-HDRP machines.
- Scene references occasionally miss caustic camera linkage.

**Dependency Warnings:** Changing HDRP profiles without updating Volume Profiles may cause broken lighting.

**Deprecated Systems:** None — SUIMONO v2.1 active.

**Platform Caveats:** VR mode not explicitly implemented yet.

```