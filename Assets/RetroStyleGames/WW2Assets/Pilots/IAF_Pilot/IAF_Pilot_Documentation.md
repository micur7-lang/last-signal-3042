# IAF Pilot – Documentation

## Overview
This package includes a high-quality **IAF Pilot** (Indian Air Force pilot) designed for real-time applications such as games, cinematics, and simulations.

The character is **fully rigged** and ready to be animated or posed — ideal as a cockpit crew member, ground personnel, or a hero character in WW2-themed projects.

---

## Render Pipeline Compatibility

This asset is fully compatible with:

- Built-in Render Pipeline (BRP)
- Universal Render Pipeline (URP)
- High Definition Render Pipeline (HDRP)

All materials use custom **RSG Shader Graphs** that support all three render pipelines, so a single material set works everywhere — no material swapping required.

---

## Technical Details

- **Vertices:** 7,168
- **Triangles:** 10,057
- **Meshes:** 1
- **Materials:** 1 (RSG_Lit Shader Graph, metallic workflow)
- **Textures:** 3 (Base Color, Normal, MAS)
- **Texture Resolution:** 2048 × 2048 px
- **Rigged:** Yes (Generic rig, 73 bones)
- **Animations:** No
- **UV Mapping:** Yes
- **LOD:** No

---

## Model

- **File:** SK_RSG_IAF_Pilot.fbx (rigged)

| Mesh | Vertices | Triangles |
|---|---|---|
| SK_RSG_IAF_Pilot | 7,168 | 10,057 |

---

## Textures

3 textures at 2048 × 2048 px:

- **Base Color (BC)**
- **Normal (N)**
- **MAS** – Metallic (R), Ambient Occlusion (G), Smoothness (A)

---

## Features

- Detailed WW2-era pilot design
- Fully rigged (Generic rig, 73 bones)
- Optimized topology for real-time performance
- Fully UV-mapped model
- Cross-pipeline support (BRP, URP, HDRP) via custom Shader Graphs
- Ready-to-use prefab
- Demo scene per render pipeline (BRP, URP, HDRP) that automatically lines up every WW2 Assets airplane and pilot installed in the project

---

## Included Content

- 1 Character model – SK_RSG_IAF_Pilot.fbx (rigged)
- 1 Material (RSG_Lit Shader Graph)
- 3 Textures (2048 × 2048 px)
- 1 Prefab – P_RSG_IAF_Pilot
- 3 Demo scenes – WW2_Demo_BRP, WW2_Demo_URP, WW2_Demo_HDRP (shared **WW2Assets/Demo** folder with the populator script, a ground material and URP/HDRP volume profiles)

---

## Demo Scene

The shared **WW2Assets/Demo** folder ships one demo scene per render pipeline: **WW2_Demo_BRP**, **WW2_Demo_URP** and **WW2_Demo_HDRP** (in `Demo/Scenes`). Open the one that matches your project's render pipeline.

The scene itself contains no airplane or pilot. When it opens, the **WW2 Demo** object (`WW2DemoPopulator`, the only script in the package) finds every RetroStyleGames WW2 prefab in the project and lines it up: one row per aircraft with all of its skins side by side, smallest aircraft in front, and the pilots in a row before them. Only the packs you have imported appear, and importing another WW2 Assets pack adds its content the next time the scene loads — nothing has to be configured. The spawned objects are never saved into the scene; right-click the component for **Populate** and **Clear**, and adjust the row and aircraft gaps in the Inspector. Besides the three scenes, the folder holds only the populator script, a flat ground material (RSG_Lit) and the URP/HDRP volume profiles; the whole **Demo** folder can be deleted without affecting the models, materials or prefabs.

---

## Setup Instructions

1. Import the package into your Unity project.
2. Ensure your project is using one of the supported render pipelines (BRP, URP, or HDRP).
3. Optional: open the demo scene matching your pipeline (**WW2Assets/Demo/Scenes/WW2_Demo_BRP**, **_URP** or **_HDRP**) to see every installed WW2 Assets airplane and pilot lined up.
4. Drag and drop the **P_RSG_IAF_Pilot** prefab into your scene.

---

## Notes

- The character uses a **Generic rig** (not Humanoid), so Humanoid animation retargeting is not supported out of the box.
- No animation clips are included.
- No LODs are provided.

---

## Support

If you have any questions or need assistance, please contact support via the Unity Asset Store page.

---

## License

This asset is provided under the standard Unity Asset Store license agreement.
