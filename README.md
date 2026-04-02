# WarShips - 3D Unity Naval Combat Game

A 3D naval combat game built in Unity where players command a warship, battle against intelligent AI-controlled enemy fleets, and compete for high scores. 

## 🌊 Gameplay Features

* **Ship Combat & Physics:** Steer your warship across the ocean with custom boat buoyancy physics.
* **Dynamic Enemy AI:** Enemy ships utilize intelligent pathfinding to chase the player, maintain an optimal firing distance, and predict player movement to lead their shots.
* **Weapon Systems:** 
  * Fire cannon shells with impact physics and explosive damage.
  * Enemies are equipped with advanced homing missiles that actively track the player.
* **Score & Health System:** 
  * Take down enemy ships to rack up your score (**100 points** per ship destroyed).
  * Floating dynamic damage numbers let you see your impact in real-time.
  * Integrated World-Space Health Bars for clear combat feedback.
* **Immersive Audio & Visuals:** Features engine looping sounds based on velocity, explosion sound effects, and skybox environments.

## 🛠️ Technical Details

* **Engine:** Unity 3D
* **Language:** C#
* **Architecture Highlights:**
  * Clean abstraction using `Health`, `ScoreManager` (Singleton), and `GameManager`.
  * Modular AI (`EnemyShipAI`) allowing for easy customization of enemy speed, turning rate, and firing range.
  * Physics-based movement using `Rigidbody` forces and acceleration.

## 🚀 How to Play
1. Clone the repository.
2. Open the project using the Unity Hub.
3. Open the Main Scene and hit Play in the Editor!

## ⚙️ Project Structure
* `Assets/Scripts`: Contains all core game logic (`ShipController`, `EnemyShipAI`, `GameManager`, etc).
* `Assets/soundeffects`: Background audio and combat sound effects.

## License
Feel free to use this project for learning, modding, or extending your own Unity skills!
