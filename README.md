Overview
This system provides a modular framework for creating different types of turrets in a Tower Defense game. The core concept involves a Turret that uses a TurretSensor to acquire targets and then utilizes various TurretAttack components to engage them.
The system is designed with separation of concerns in mind, making it easy to add new sensor logic or attack types.
Core Classes
TurretSensor
The core targeting system. It detects potential targets and chooses one based on a specified priority.
Target Priority Specifications:
Closest: Selects the enemy unit closest to the turret.
Farthest: Selects the enemy unit farthest from the turret.
Random: Selects a random enemy unit within range.
NotTargeted: Crucially, this requires the TurretTarget script on enemies. It uses this to choose an enemy that is not currently being targeted by another TurretSensor.
Key Property:
CurrentTarget: The output of the sensor's logic. This is the chosen target that other components (like attacks and rotators) will use.

Attack System Classes
TurretAttack (Base Class)
The foundation for all attack types. It defines the common structure for dealing damage at intervals.
Core Functionality:
Manages the attack interval (the delay between attacks).
Defines the base damage value.
TurretAttackShooter
A child class of TurretAttack that specializes in firing projectiles.
Functionality: Instantiates and manages Bullet objects to damage targets.
TurretAttackFlame
A child class of TurretAttack that specializes in close-range, area-of-effect attacks.
Functionality: Controls the activation and deactivation of a DamageCollider (e.g., a flamethrower's flame hitbox) based on the attack interval.
Utility/Component Classes
Bullet
A self-contained projectile.
Functionality: Can be implemented in two ways:
Velocity-based: Moves from point A to point B at a constant speed.
Duration-based: Moves from its point of origin for a specific amount of time before being destroyed.
Auto-Orientation: Can automatically rotate its transform to face its direction of travel.
DamageCollider
A component placed on a collider (like a flame particle effect or a shockwave) to deal damage.
Functionality: Applies damage to any object on a specified LayerMask that enters or stays within the collider. Often used by TurretAttackFlame.
LookToSensor
A component that handles rotation.
Functionality: Rotates a Transform (e.g., the turret's head or barrels) to face the sensor's CurrentTarget.
Smoothing: Uses Lerp (Linear Interpolation) to create a smooth, rotational movement instead of instantly snapping to the target.
Freeze Axis (Checkboxes):
Freeze X: Locks rotation around the X-axis.
Freeze Y: Locks rotation around the Y-axis.
Freeze Z: Locks rotation around the Z-axis.

ParticleToSensor
A component that links visual effects to targeting logic.
Functionality: Activates and deactivates a particle system (e.g., firing sparks, charging glow) based on whether the TurretSensor has a valid CurrentTarget.
TurretTarget
This script must be attached to any enemy unit that can be targeted.
Critical Function: Enables the NotTargeted priority specification in the TurretSensor. The sensor uses this component to identify which enemies are already being aimed at by other turrets. Without this script on enemies, the NotTargeted option cannot work.
