# Last Signal: 3042

## Game Overview
**Last Signal: 3042** is an 3D arena shooter built with Unity Editor 6000.0.56f1. You are a pilot who has been frozen in stasis for years and now has awoken as the final human on the planet. With only a fallen gun and latent abilities, players must survive endless waves of zombies using strategic positioning, synergy upgrades, and special powerups while managing health in thrilling combat.

---

## Technical Specifications
* **Engine / Version:** Unity 6 (6000.0.56f1) URP

---

## Controls
| Action | Input |
| :--- | :--- |
| **Move / Turn Camera & Player** | `W` `A` `S` `D` Keys |
| **Fire Main Weapon** | `J` Key |
| **Burst Shot Ability** | `K` Key |
| **Shockwave Ability** | `L` Key |
| **Pause Game** | `Esc` Key |

---

## How to Play

### How to Start
1. Launch the game to open the **Main Menu**.
2. Change the volume in **Settings** if needed.
3. Click **Start Game** to select your desired **Difficulty** and to spawn into the arena.

### Win Condition
* No win condition as the game is currently endless.

### Lose Condition
* Your HP reaches `0`. When you run out of health, the Game Over screen will display your final kill count and wave reached, while also prompting you to start again or go to the main menu.

---

## Difficulty System
The difficulty selection modifies enemies base speed and overall wave scaling:

* **Easy (0.8x Speed Multiplier & 0.75 Enemy Multiplier):** Reduced enemy movement speed; lower enemy spawn density. Ideal for practicing/learning movement strategy and ability mechanics.
* **Medium (No Speed or Enemy Multiplier):** Standard enemy speed and wave progression. Balanced combat experience.
* **Hard (1.3x Speed Multiplier & 1.5 Enemy Multiplier):** Increased enemy speed and faster wave spawn frequency. Requires active ability usage and synergy optimization to survive.

---

## Asset Credits
* **3D Models & Characters:** 
    * **Low Poly Weapons VOL.1** by SIMON MERCUZOT via Unity Asset Store (Standard Unity Asset License)
    * **Zombie 1 (Low Poly)** by ARTSTORE3D via Unity Asset Store (Standard Unity Asset License)
    * **IAF Pilot - Rigged Low Poly WW2 Character 3D Model** by RETROSTYLE GAMES via Unity Asset Store (Standard Unity Asset License)
    * **FREE Shirtless Zombie** by STUDIO NEW PUNCH via Unity Asset Store (Standard Unity Asset License)

* **Audio & Sound Effects:**
* **Background Music:** 
    * "Dark Horror Opener" by SimpleSound via Pixabay (Royalty Free / CC0).
* **Impact SFX:**
    * "Sound Design Elements Impact SFX PS 126" by AudioPapkin via Pixabay (Royalty Free / CC0).
* **Player Hit SFX:**
    * "ouch" by freesound_community via Pixabay (Royalty Free / CC0).
* **Enemy Death SFX:**
    * "Zombie Death 2" by freesound_community via Pixabay (Royalty Free / CC0).
* **Gunshot SFX:**
    * "Gunshot" by Universfield via Pixabay (Royalty Free / CC0).
* **Powerup Pickup SFX**
    * "Awesome Level Up" by KoiRoylers via Pixabay (Royalty Free / CC0).
* **UI & Visual Effects:** 
    * Made in Unity with Particle System & TextMeshPro package.

---

## AI Tools Declaration
* **AI Tool Used:** Google Gemini
* **Usage Purpose:** Assistance with learning how to implement new concepts such as custom animations/3D models, debugging, resolving Unity specific issues, optimizing logic, and structuring project documentation.

---

## Partner Contributions
* **Amit Bhattaria:** Implemented and designed the Main Menu and GameOver scene/screen, difficulty settings and logic, UI and HUD implementation, scene and arena bounds design, synergy cards and power ups logic, and volume settings menu and logic.
* **Michael Curbeam:** Implemented core gameplay mechanics including movement logic for the enemies and player, combat and movement controls, wave scaling, particle FX setup, SFX and audio integration, and 3D models and animation for enemies and the player.

---

## Known Issues & BUGS
1. **Console Errors:** No current console errors.
2. **Enemy Placement:** The enemy prefabs, when applied with the 3D models were known to float a bit and not be completely on the ground even with debugging.
3. **Audio Restart/Loop:** The main background track is a loop and it sounds a bit obvious when playing, instead of naturally restarting.