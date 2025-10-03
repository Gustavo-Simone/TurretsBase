# Turret System 

This system provides a **modular and extensible framework** for creating different types of turrets in a Tower Defense game. The design follows the principle of **separation of concerns**, making it easy to add new sensor logic, targeting priorities, or attack types without rewriting core functionality.

---

## 📌 Core Concepts

A **Turret** is composed of the following main systems:

1. **TurretSensor** – Acquires and manages the current target.
2. **TurretAttack(s)** – Executes the attack logic (projectiles, area damage, etc.).
3. **Utility Components** – Handle rotation, visual feedback, and hit detection.

---

## 🛰 TurretSensor

The **TurretSensor** is responsible for finding and prioritizing targets.

### Target Priority Options

* **Closest** → Selects the nearest enemy unit.
* **Farthest** → Selects the farthest enemy unit.
* **Random** → Picks a random enemy unit within range.
* **NotTargeted** → Selects an enemy not currently targeted by another turret (requires the **TurretTarget** component on enemies).

### Key Property

* **`CurrentTarget`** → The enemy chosen by the sensor. Other components (e.g., attacks, rotators) use this reference.

---

## 💥 Attack System

### `TurretAttack` (Base Class)

Defines the foundation for all attacks.

**Core Features:**

* Attack interval (time between attacks).
* Base damage value.
* Common damage-handling logic.

### `TurretAttackShooter`

* Fires **projectiles** (bullets, missiles, etc.).
* Spawns and manages **Bullet** objects to deal damage.

### `TurretAttackFlame`

* Specialized for **area-of-effect damage** (e.g., flamethrower).
* Activates and deactivates a **DamageCollider** (e.g., flame hitbox).
* Deals continuous damage during activation.

### `TurretAttackLaser`

* Fires laser beams using a LaserPrefab.
* Supports single or multiple beams within a configurable cone angle.
* Can optionally aim directly at the target.
* Each laser uses a TickDamageCollider for tick-based damage.

Configurable:
* laserQnt → number of simultaneous beams.
* coneAngle → spread between beams.
* pointAtTarget → align beams toward the enemy.
* tickQnt & tickInterval → how many times and how often each beam deals damage.

### `TurretAttackElectric`

* Fires an **electric line** that damages the target and chains to others.  
* Spawns an `ElectricLine` to visualize and handle the chain lightning effect.  
* Damage is applied on contact when the line reaches each target.  
* Supports multiple jumps to nearby enemies.  
* Configurable:  
  * lineJumps → how many enemies the lightning can jump through.  
  * rangeToFindOtherTarget → max distance to search for the next enemy.  
  * timeToReachEnd → travel time of the electric arc.  
  * Uses `ElectricLine` for chaining logic and visuals.  

---

## 🛠 Utility & Component Classes

### `Bullet`

A self-contained projectile.

* **Movement:** Velocity-based (constant speed) or duration-based (lifetime).
* **Auto-Orientation:** Can rotate to face travel direction.

### `DamageCollider`

* Attached to colliders (flame, shockwave, etc.).
* Applies damage `OnTriggerEnter` to any object on a specified **LayerMask**.
* Can have seconds life-time

### `TickDamageCollider`

* Inherits from DamageCollider.
* Turns the collider on/off based on tick settings.

Configurable:
* tickQnt → number of ticks.
* tickInterval → delay between ticks.
* autoStart → start ticking on Awake.
* destroyOnEndTick → destroy GameObject after last tick.
* Invokes OnEndTick event when finished.

### `LookToSensor`

* Rotates a transform (e.g., turret head) to face the **CurrentTarget**.
* **Smoothing:** Uses `Lerp` for smooth rotation.
* **Freeze Axis:** Lock X, Y, or Z rotation axes individually.

### `ParticleToSensor`

* Links particle systems to targeting logic.
* Activates particles (e.g., muzzle flash, sparks) when a valid **CurrentTarget** exists.

### `TurretTarget`

* Must be attached to any **enemy unit**.
* Enables **NotTargeted** targeting logic.
* Allows sensors to track which enemies are already being targeted.

### `ElectricLine`

* Creates a **chain lightning effect** using a `LineRenderer`.  
* Starts from a source target and travels to an enemy.  
* Deals damage on hit.  
* Can **jump to other nearby enemies** within a search range.  
* Keeps track of already hit targets to avoid repeats.  
* Configurable:  
  * timeToReachEnd → time it takes for the line to reach its target.  
  * enemyLayerMask → layers considered as valid targets.  
  * lineJumps → number of times the line can jump to other enemies.  
  * rangeToFindOtherTarget → max distance to search for next enemy.  
  * startOffset / endOffset → offsets for line positioning.  
* Automatically destroys itself when no jumps remain or no targets are found. 

---

## ⚡ Extending the System

This framework is designed to be modular. To add new functionality:

* Add new targeting rules in **TurretSensor**.
* Inherit from **TurretAttack** to implement new attack types (e.g., lasers, poison, chain lightning).
* Add utility components for visuals, rotations, or custom targeting logic.

---

## ✅ Summary

This modular turret framework provides:

* A flexible **sensor system** with multiple targeting priorities.
* A base **attack system** with support for projectiles and area damage.
* Utility components for rotation, visual effects, and hit detection.

With this system, developers can rapidly create unique turret behaviors while keeping the codebase clean, maintainable, and easy to extend.

