# Prototype Scope Plan

## Goal

Define the first playable prototype for Grapple Delivery as a 2D physics puzzle built from the current Unity project setup.

The prototype proves the core fantasy from `plans/Grapple_Delivery_GDD.md`: the player is a grapple courier who must move a separate physics package through a rooftop route and deliver it safely.

## Implementation Steps

1. Keep the prototype focused on one playable level from scene start to delivery result.
2. Use 2D gameplay assumptions throughout: `Rigidbody2D`, `Collider2D`, `Joint2D`, `PhysicsMaterial2D`, 2D layers, and PC keyboard/mouse input.
3. Implement only the systems needed for the core loop:
   - player walk and jump
   - grapple and swing
   - package pickup, carry, throw, collision, damage, and delivery
   - one delivery zone
   - one reset/fail condition
   - basic result feedback
4. Build the prototype around the GDD pillars:
   - Physics: momentum and package motion are central.
   - Puzzle: the route has more than one solution.
   - Comedy: failures are readable and slightly exaggerated.
5. Treat the existing `Assets/Scenes/SampleScene.unity` as the current staging scene unless a dedicated prototype scene is created during implementation.

## Acceptance Criteria

- A player can start the scene, pick up or move the package, use the grapple route, and deliver the package.
- The package remains a separate physics object, not an inventory-only item.
- At least two route approaches can complete the delivery.
- The prototype can show success and failure/reset states.
- The scene communicates the objective without needing external explanation.

## Validation Checklist

- Run a Unity compile check after implementation.
- Play the prototype from scene start to successful delivery.
- Confirm the package can be damaged or destroyed by prototype rules.
- Confirm delivery is rejected when the package is destroyed or not present.
- Confirm the player can recover from failure through reset/restart.

## Out Of Scope

- Full campaign or level selection.
- All package types from the GDD.
- Full NPC reaction system.
- Full scoring economy or progression.
- Polished art pass beyond readable prototype visuals.
- 3D low-poly conversion.
