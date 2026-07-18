<div align="center">
  
# 🗡️ The Victor's Path (Fantasy Run)
**An Action-Packed 3D Infinite Combat-Runner Game Built with Unity**

[![Unity Version](https://img.shields.io/badge/Unity-2022.3%2B-black?style=flat-square&logo=unity)](https://unity.com/)
[![Language](https://img.shields.io/badge/C%23-Programming-blue?style=flat-square&logo=c-sharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![Architecture](https://img.shields.io/badge/Architecture-Data--Driven-brightgreen?style=flat-square)](#)

*Endless Running meets Tactical Combat and Epic Boss Battles.*

</div>

---

## 📖 Overview
**The Victor's Path** is a fast-paced 3D infinite runner game that elevates the traditional endless runner genre by introducing **real-time tactical combat, resource management, and boss encounters**. Players must maintain their momentum while making split-second decisions to defeat different types of enemies, collect resources, and manage their health and mana to unleash devastating ultimate abilities against massive bosses.

This project was developed to demonstrate proficiency in **Gameplay Programming, Procedural Generation, and System Architecture** using C# and Unity.

---

## 🎯 Core Gameplay Loop
1. **Endless Running & Resource Gathering:** Run automatically while avoiding obstacles. Collect Coins, HP Potions (Blood), and Mana Potions.
2. **Tactical Combat:** Encounter two distinct types of enemies on the path. 
   - **Left-Click** to defeat Type A.
   - **Right-Click** to defeat Type B.
   - *Penalty:* Misclicking results in taking damage. Fast reflexes and enemy recognition are crucial.
3. **Boss Encounters:** Surviving long enough triggers a transition into a Boss Arena (e.g., The Dragon Boss).
4. **Ultimate Ability:** Use the collected Mana to unleash the Ultimate Skill (**Press 'F' + Left Click**). This skill obliterates all enemy types, destroys environmental obstacles, and is required to defeat the Boss.
5. **Infinite Loop:** Defeating the boss seamlessly transitions the player back to the endless running phase with increasing difficulty.

---

## 💻 Technical Highlights (For Tech Recruiters)
This project is built with clean code practices, modular design, and scalability in mind.

### 1. Procedural Level Generation (`SegmentGenerator.cs`, `TerrainSpawner.cs`)
- Implemented an efficient terrain pooling and spawning system to seamlessly generate infinite pathways without performance hiccups.
- Dynamic segment difficulty scaling as the distance increases.

### 2. Data-Driven Architecture (Scriptable Objects)
- Heavily utilized Unity's `ScriptableObjects` (`ItemSO.cs`, `DropTableSO.cs`, `BossAttackData.cs`) to decouple data from logic.
- This allows Game Designers to easily tweak item drop rates, boss damage numbers, and enemy stats without touching a single line of C# code.

### 3. AI & State Management (`BossAIDecisionMaker.cs`)
- Engineered a robust Boss AI that transitions between different attack patterns (e.g., Fireball, Firebreath, Ground Tracking) based on the player's position and current phase.

### 4. Event-Driven UI & Systems (`GameManager.cs`, `UIBinder.cs`)
- Employed an Event-Driven architecture to decouple systems. Player health changes, mana consumption, and distance tracking automatically notify the UI layer without hard references, reducing tight coupling and bugs.

### 5. Advanced Combat & Input Handling (`PlayerCombat.cs`, `PlayerInput.cs`)
- Handled simultaneous inputs for movement, directional attacks, and ultimate skills gracefully.
- Visual feedback using Particle Systems and Hitboxes (`DMGHitBox.cs`, `SlashVFXController.cs`) to ensure combat feels impactful and responsive.

---

## 🎮 How to Play / Controls
| Action | Key / Input |
| :--- | :--- |
| **Move Left/Right** | `A` / `D` or `Left / Right Arrow` |
| **Attack Enemy Type 1** | `Left Mouse Click` |
| **Attack Enemy Type 2** | `Right Mouse Click` |
| **Ultimate Skill** | Hold `F` + `Left Mouse Click` (Requires Mana) |

---

## 📂 Project Structure Snapshot
- `Scripts/Core`: Game Managers, Input Handling, Audio Managers.
- `Scripts/Player`: Movement, Combat, Animation Controllers.
- `Scripts/Environment`: Terrain Spawning, Segments, Collectibles.
- `Scripts/Enemy&Boss`: AI Decision Makers, Hitboxes, Attack Patterns.
- `Scripts/Data`: ScriptableObjects for Game Balancing.


