# Modular Turret System

[![Unity 6](https://img.shields.io/badge/Unity-6000.2+-black.svg?style=flat&logo=unity)](https://unity.com/)
[![C#](https://img.shields.io/badge/C%23-Modular_Asmdef-blue.svg)](https://docs.microsoft.com/dotnet/csharp/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

A **modular and extensible Tower Defense turret framework** for Unity built around **separation of concerns** and **Assembly Definition (`.asmdef`) boundaries** (`Turret`, `Spawner`, `HealthBase`). Easily compose new turret variants by mixing targeting sensors, attack behaviors, projectiles, and damage areas without rewriting core logic.

<p align="center">
  <img src="Docs/Images/turrets-gameplay.gif" alt="Modular turret archetypes engaging enemy waves in Unity 6" width="760">
  <br/><em>Real-time showcase of Shooter, Explosive Cannon, Flame Cannon, Flamethrower, Multi-Beam Laser, and Chain Lightning turrets.</em>
</p>

| Wave Engagement Overview | Multi-Turret Combat & Built-in VFX |
| :---: | :---: |
| ![Turrets Overview](Docs/Images/turrets-overview.png) | ![Turrets Combat](Docs/Images/turrets-combat.png) |

---

## Weapon Prefabs Showcase

Each weapon archetype in `Assets/Prefabs/Turrets/` is built by composing `TurretSensor` with a specialized `TurretAttack` behavior:

| `Turret.prefab` — Standard Shooter (`TurretAttackShooter`) | `TurretCannonExplosion.prefab` — Explosive AoE Cannon (`TurretAttackShooter` + `ExplosionDamageArea`) |
| :---: | :---: |
| ![Standard Shooter](Docs/Images/turret-shooter.gif) | ![Explosive Cannon](Docs/Images/turret-cannon-explosion.gif) |
| **Fires fast single-target `Turret_Bullet` projectiles with smooth `LookToSensor` tracking.** | **Launches heavy shells that detonate into an AoE `ExplosionDamageArea` blast on impact.** |

| `TurretCannonFlame.prefab` — Incendiary Cannon (`TurretAttackShooter` + `FlameDamageArea`) | `TurretFlameThrower.prefab` — Flamethrower (`TurretAttackFlame` + `ParticleToSensor`) |
| :---: | :---: |
| ![Flame Cannon](Docs/Images/turret-cannon-flame.gif) | ![Flamethrower](Docs/Images/turret-flamethrower.gif) |
| **Fires incendiary shells that leave a burning `TickDamageCollider` ground fire zone.** | **Projects a continuous close-range fire cone linked to `TurretSensor` target lock.** |

| `TurretLaser.prefab` — Multi-Beam Laser (`TurretAttackLaser` + `TickDamageCollider`) | `TurretElectric.prefab` — Chain Lightning (`TurretAttackEletric` + `ElectricLine`) |
| :---: | :---: |
| ![Laser Turret](Docs/Images/turret-laser.gif) | ![Electric Turret](Docs/Images/turret-electric.gif) |
| **Fires high-intensity piercing laser beams with configurable beam count and tick damage.** | **Strikes primary target and chains `ElectricLine` arcs across up to 5 nearby enemies.** |

---

## Architecture Overview

```mermaid
flowchart LR
    subgraph Targeting
        TS[TurretSensor<br/>Closest / Farthest / Random / NotTargeted]
        TT[TurretTarget]
    end

    subgraph Attack Behaviors
        TA[TurretAttack Base]
        TSH[TurretAttackShooter<br/>Projectiles & Explosive/Flame Bullets]
        TFL[TurretAttackFlame<br/>Cone / AoE Fire]
        TLS[TurretAttackLaser<br/>Multi-Beam Tick Damage]
        TEL[TurretAttackElectric<br/>Chain Lightning Jumps]
    end

    subgraph Utilities & Combat
        LT[LookToSensor]
        PS[ParticleToSensor]
        DC[DamageCollider / TickDamageCollider]
        HP[HealthBase / SliderLifeBar]
    end

    TT --> TS
    TS -->|CurrentTarget| TA
    TS -->|CurrentTarget| LT
    TS -->|CurrentTarget| PS
    TA --> TSH
    TA --> TFL
    TA --> TLS
    TA --> TEL
    TSH --> DC
    TFL --> DC
    TLS --> DC
    TEL --> HP
    DC --> HP
```

---

## Core Modules

### 1. Targeting (`TurretSensor` & `TurretTarget`)
- **Target Priorities**: `Closest`, `Farthest`, `Random`, and `NotTargeted` (avoids overkill by picking enemies not locked by another turret).
- Exposes `CurrentTarget` for decoupled attack, rotation (`LookToSensor`), and VFX (`ParticleToSensor`) components.

### 2. Extensible Attack System (`TurretAttack`)
- **`TurretAttackShooter`**: Launches `Bullet` projectiles (standard, explosive AoE, or incendiary).
- **`TurretAttackFlame`**: Continuous close-range cone fire using `DamageCollider`.
- **`TurretAttackLaser`**: Single or multi-beam cone lasers (`laserQnt`, `coneAngle`) with `TickDamageCollider`.
- **`TurretAttackElectric`**: Chain-lightning arcs (`ElectricLine`) jumping across multiple nearby enemies (`lineJumps`, `rangeToFindOtherTarget`).

### 3. Decoupled Support Systems
- **`HealthBase` (`.asmdef`)**: Standalone `Health` component with `SliderBar` / `SliderLifeBar` UI bindings.
- **`Spawner` (`.asmdef`)**: Wave-based enemy spawner (`SpawnerManager`, `Wave`, `SpawnObject`).
- **Self-Contained Built-in VFX**: Zero third-party Asset Store dependencies—uses lightweight built-in URP ParticleSystem prefabs for fire, ground flames, and explosions.

---

## Quick Start

1. Open the project in **Unity 6** (URP).
2. Open [`Assets/Scenes/Game.unity`](Assets/Scenes/Game.unity).
3. Press **Play** to watch the wave spawner and all turret archetypes (Shooter, Explosive Cannon, Flame Cannon, Flamethrower, Laser, Chain Lightning) engage enemies automatically.

---

## Project Structure

```text
Assets/
├── Materials/          # Built-in URP materials & soft particle texture
├── Prefabs/
│   ├── Bullets/        # Standard, Explosive, Flame, Laser, ElectricLine
│   ├── DamageArea/     # Instant, Explosion, and Tick Flame areas
│   ├── Entity/         # Enemy prefab with Health + TurretTarget
│   └── Turrets/        # 7 ready-to-use turret prefabs
├── Scenes/
│   └── Game.unity      # Playable showcase scene
└── Scripts/
    ├── Enemy/          # Enemy movement & integration
    ├── HealthBase/     # Decoupled Health & UI bars (HealthBase.asmdef)
    ├── Spawner/        # Wave spawner system (Spawner.asmdef)
    └── Turrets/        # Sensors, Attacks, Bullets, DamageColliders (Turret.asmdef)
```

---

## License
Released under the [MIT License](LICENSE).
