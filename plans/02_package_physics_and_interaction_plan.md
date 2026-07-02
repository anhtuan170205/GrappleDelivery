# Package Physics And Interaction Plan

## Goal

Implement the package as a separate 2D physics object with pickup, carry, throw, collision, damage, delivery, and destruction behavior.

## Implementation Steps

1. Create a package controller using `Rigidbody2D` and `Collider2D`.
2. Implement prototype package states:
   - `Idle`
   - `Carried`
   - `Thrown`
   - `Delivered`
   - `Destroyed`
3. Add interaction rules:
   - player can pick up a nearby package
   - carried package follows a defined carry point or joint
   - throwing applies an impulse based on aim direction and tuneable throw force
   - package returns to physics simulation immediately after throw/release
4. Add durability:
   - package takes damage from impact force above a threshold
   - fragile package has lower durability or lower impact threshold
   - destroyed package cannot be delivered
5. Prototype only these package types:
   - Normal
   - Fragile
6. Expose tuneable values for mass, drag, carry offset, throw force, impact threshold, and durability.

## Acceptance Criteria

- The package is always visible as a physical object in the scene.
- The player can pick up, carry, drop or throw, and recover the package.
- Package collisions affect route planning.
- Normal and Fragile packages feel different in durability.
- Delivered and Destroyed states are final until the level resets.

## Validation Checklist

- Test pickup and carry from both sides of the player.
- Test throw direction, throw force, and package collision response.
- Test package impact damage at low, medium, and high speeds.
- Test fragile package destruction from impacts that a normal package survives.
- Test delivery rejection for destroyed packages.

## Out Of Scope

- Heavy, Balloon, Magnetic, and Explosive package types.
- Complex inventory or multiple simultaneous packages.
- Package repair.
- Save data for package condition.
- Final package art variants.
