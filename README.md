# LAST SIGNAL: 3042

## 1. Title of the Game
**LAST SIGNAL: 3042**

## 2. Creators of the Game
* **Creators:** Amit Bhattaria & Michael Curbeam

## 3. Honesty Statement
We can confirm that:
* The game idea and execution of *LAST SIGNAL: 3042* is our own original work developed for this assignment.
* We completed this project ourselves.
* We did not download, copy, or submit another person's game project or code as our own.
* All external 3D models, audio tracks, visual effects, and store assets used in this project are properly acknowledged in Section 8 and Section 9.
* Generative AI assistance (Gemini) was utilized as a technical collaborator for implementing new concepts such as custom animations/3D models, debugging, resolving Unity specific issues, optimizing logic, and structuring project documentation.

## 4. Unity Version
**Unity 6 (6000.0.56f1)**

## 5. Player Controls

| Action | Input |
| :--- | :--- |
| **Move / Turn Camera & Player** | `W` `A` `S` `D` Keys |
| **Jump** | `Spacebar` |
| **Fire Main Weapon** | `J` Key |
| **Burst Shot Ability** | `K` Key |
| **Shockwave Ability** | `L` Key |
| **Pause Game** | `Esc` Key |

### Controls & Special Actions Details
* **Character Controlled:** The player controls a pilot who has been frozen in stasis for years and now has awoken as the final human on the planet.
* **Movement & Flashlight Aiming:** World movement is executed using `Input.GetAxisRaw` for precise 8-directional movement. The character automatically rotates toward movement using `Quaternion.LookRotation`. When idle, a threshold check (`movementDir.sqrMagnitude > 0.01f`) holds facing orientation steady.
* **Special Actions:**
  * **Jump (`Spacebar`):** Applies upward impulse force via `Rigidbody` when `isGrounded` is verified.
  * **Burst Attack (`K`):** Fires a multi-shot directional attack.
  * **Shockwave Attack (`L`):** Triggers a 360-degree radial area-of-effect shockwave attack.

## 6. Basic Gameplay
* **Overall Goal:** Survive and defeat 10 consecutive enemy waves to sucessfully restore the beacon signal and win the game, or opt into Endless Mode once you pass wave 10.
* **Detailed Gameplay:** The player spawns in an enclosed arena surrounded by cover obstacles. Enemies spawn dynamically around the perimeter. Players use strategic positioning, synergy card upgrades, and special powerups to clear waves. Clearing a wave triggers an synergy card menu and choosing one continues the gameplay loop until wave 10 where you can choose to continue, restart, or quit.
* **Level Progression:** Progression is wave-based within the arena scene. Clearing all live targets (`enemyCount == 0`) increments `waveNumber` and scales enemy count, health, and speed.
* **Challenges & Obstacles:** Physical cover blocks and props restrict lines of sight and movement. Players must avoid being cornered by enemies while still aiming accurately.
* **Winning the Game:** Clearing the final enemy on **Wave 10** calls `GameManager.Instance.TriggerVictory()`. Gameplay pauses (`Time.timeScale = 0f`) and the **Win Panel** appears with options to exit to the Main Menu, restart from Wave 1, or click **Continue Run** for Endless Mode.
* **Game End & Losing:** Reaching 0 HP sets `isGameOver = true`, freezes gameplay, and displays the Game Over overlay with options to restart or exit to the Main Menu.

## 7. Game Mechanics
* **Wave Spawner (`SpawnManager.cs`):** Monitors live enemy instances via `FindObjectsByType<Enemy>()`. Handles spawn timing, wave counts, and win condition triggers.
* **Synergy Card Upgrades (`SynergyCardManager.cs`):** Pauses wave transitions (`waitingForCard = true`) at wave completion, presenting three randomized upgrade cards.
* **Enemy Physics & AI (`Enemy.cs`):** 
  * *Standard Chasers:* Balanced health and movement tracking the player.
  * *Fast Chasers:* Faster enemies with lower health also tracking the player.
* **Player Health System:** HP is displayed on the HUD using heart icons ($5/5$ base HP). Direct enemy collisions reduce HP.
* **Endless Mode Toggle:** Available on the Wave 10 Win Screen via `HUDManager.ContinueRun()`, setting `isEndlessMode = true` to allow infinite wave scaling.
* **Difficulty Settings:** The difficulty selection modifies enemies base speed and overall wave scaling:
    * **Easy (0.8x Speed Multiplier & 0.75 Enemy Multiplier):** Reduced enemy movement speed; lower enemy spawn density. Ideal for practicing/learning movement strategy and ability mechanics.
    * **Medium (No Speed or Enemy Multiplier):** Standard enemy speed and wave progression. Balanced combat experience.
    * **Hard (1.3x Speed Multiplier & 1.5 Enemy Multiplier):** Increased enemy speed and faster wave spawn frequency. Requires active ability usage and synergy optimization to survive.
* **Power-Ups:** There are 3 unique power-ups with 2 of them lasting 5 seconds. The first power up is a shield that nullifies all incoming damage for 5 seconds, while also damaging enemies. The second power-up increases the player's movement speed for 5 seconds. The final power-up heals the player by 1 hp if there health is below the maximum amount.
* **Synergy Card Upgrades:** There are 5 unique synergy card upgrades and they differ from normal power-ups because they are permanent upgrades that stay throughout every wave the player survives. The first one (+1 MAX HP) increases the maximum health threshold of the player by 1. The second one (+1 DAMAGE) increases the damage per projectile of the player by 1. The third one (SPEED UP) increases the maximum speed of the player. The fourth one (HEAL) increases the current health of the player to their maximum health. The final one (JUMP HIGHER) increases the jump force of the player.

## 8. User Interface and Assets
* **User Interface Components:**
  * **HUD:** Displays HP hearts, Wave counter, Enemies Left counter, active Power-Up state, and ability charge meters (`[K] BURST`, `[L] SHOCKWAVE`).
  * **Win Screen (`WinPanel`):** Managed by `HUDManager`, displaying run statistics ("Signal successfully restored on WAVE 10!") with interactive buttons for "Continue Run", "Restart", and "Main Menu".
  * **Main Menu / Pause Menus:** Canvas overlays for starting runs, pausing time, adjusting settings, or quitting.
* **Major Assets & Origins:**
    * **Low Poly Weapons VOL.1** by SIMON MERCUZOT via Unity Asset Store (Standard Unity Asset License)
    * **Zombie 1 (Low Poly)** by ARTSTORE3D via Unity Asset Store (Standard Unity Asset License)
    * **IAF Pilot - Rigged Low Poly WW2 Character 3D Model** by RETROSTYLE GAMES via Unity Asset Store (Standard Unity Asset License)
    * **FREE Shirtless Zombie** by STUDIO NEW PUNCH via Unity Asset Store (Standard Unity Asset License)
    * **The Wasteland LITE** by AQUARIUS MAX via Unity Asset Store (Standard Unity Asset License)
* **3D Character & Enemy Animations Origins:** Sourced from **Adobe Mixamo** (mixamo.com). Used under the free Adobe Software License Agreement for character rigging and Mecanim Animator controllers (Idle, Run, Attack, Hit, and Death states).
    * **Zombie Walk** by Adobe via Mixamo
    * **Zombie Running** by Adobe via Mixamo
    * **Rifle Idle** by Adobe via Mixamo
    * **Shoot Rifle** by Adobe via Mixamo
* **Scoring System:** Calculated based on total kills (`killCount`) and highest wave achieved, displayed on victory and loss screens.
* **Gameplay Feedback:** Visual hit sparks when an enemy is hit, bullet trails, dynamic animation speed parameters, instant UI updates, and sound effects for shooting, enemy damage, and player damage.

## 9. Sound and Particle Effects
* **Sound Effects:**
    * **Background Music (Looping sci-fi synth combat background track managed through `AudioManager`):** 
        * "Dark Horror Opener" by SimpleSound via Pixabay (Royalty Free / CC0).
    * **Impact SFX (Plays when a projectile hits an enemy):**
        * "Sound Design Elements Impact SFX PS 126" by AudioPapkin via Pixabay (Royalty Free / CC0).
    * **Player Hit SFX (Plays when the player collides with an enemy):**
        * "ouch" by freesound_community via Pixabay (Royalty Free / CC0).
    * **Enemy Death SFX (Plays when an enemy is destroyed):**
        * "Zombie Death 2" by freesound_community via Pixabay (Royalty Free / CC0).
    * **Gunshot SFX (Plays everytime the player hits `J` to shoot):**
        * "Gunshot" by Universfield via Pixabay (Royalty Free / CC0).
    * **Powerup Pickup SFX (Plays when player walks over powerup):**
        * "Awesome Level Up" by KoiRoylers via Pixabay (Royalty Free / CC0).
* **Particle Effects:**
  * `FX_EnemyExplosion`: Instantiated at the enemy position upon death prior to object destruction.
  * `FX_EnemyImpact`: Spawns at exact collision locations when hitting enemies.
  * `FX_Shockwave`: Radial shockwave ring expanding outward from the player when using the shockwave ability.
  * `BulletTrail`: Spawns and trails behind all bullet projectiles
* **UI & Particle Effects:** Made in Unity with Particle System & TextMeshPro package.


## 10. Backlog: Future Improvements
1. **Mouse Aiming/First Person Mode:** Introduce a mode where the camera transitions into first person and instead of using `J` to shoot, use mouse left-click. This would improve the gaming experience by adding a different way to play for more players.
2. **Boss Encounters:** Add a specialized mini-boss every 5th wave and a giant Boss monster on Wave 10 with unique projectile attacks instead of standard melee attacks. This would improve the gaming experience by reducing wave repitition and adding a bit more difficulty and variety to the game.
3. **Style/Combo Meter:** Change the 2 abilities (shockwave/burst) into actual moves and encourage the player to chain together moves, instead of spamming the basic attack. Using different moves would increase the style meter, which would also increase the player's current damage and speed. However, getting hit or not attacking would decrease it. Implementing this would improve the gaming experience by adding more move variety for the player and it would also introduce a new feature to make every run feel unique.
