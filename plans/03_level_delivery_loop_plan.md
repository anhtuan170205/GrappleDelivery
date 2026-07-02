# Level Delivery Loop Plan

## Goal

Build one prototype level that supports the complete delivery loop: start, observe, plan, grapple through the route, transport the package, deliver, and receive a result.

## Implementation Steps

1. Create a prototype level using rooftops, walls, and poles as readable 2D geometry.
2. Add required level objects:
   - player spawn
   - package spawn
   - delivery zone
   - fall/reset zone
   - grappleable surfaces
   - non-grappleable surfaces
3. Implement level state flow:
   - `Ready`
   - `Active`
   - `Delivered`
   - `Failed`
   - `Resetting`
4. Start timer and objective tracking when the player begins control or first moves the package.
5. Complete the level only when a valid, non-destroyed package enters the delivery zone.
6. Provide at least two valid routes:
   - safer route with more movement or grapples
   - faster route with higher package risk
7. Add camera framing that keeps player, package, and next route area readable.

## Acceptance Criteria

- The level can be completed from a fresh scene start without editor intervention.
- The delivery zone validates package state before success.
- Falling or losing/destroying the package can trigger failure or reset.
- There are at least two plausible delivery routes.
- The player can understand where to go through level layout and feedback.

## Validation Checklist

- Play the full level from start to delivery.
- Test both intended route approaches.
- Test package-only delivery zone entry, player-only entry, and destroyed-package entry.
- Test reset from fall/fail zone.
- Test camera framing while player and package separate.

## Out Of Scope

- Multiple levels.
- Level select.
- Persistent progression.
- Procedural generation.
- Final environmental art pass.
