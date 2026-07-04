# Grapple Delivery Prototype Smoke Test

## Scene

- Open `Assets/Scenes/SampleScene.unity`.
- Enter Play Mode from a fresh scene load.

## Pass / Fail Steps

1. Move left and right on the start roof.
   - Pass: courier accelerates and stops without sliding uncontrollably.
2. Jump from the start roof.
   - Pass: jump works from grounded state and remains controllable in air.
3. Aim at a grapple surface and hold left mouse.
   - Pass: valid aim turns green, the rope attaches, and grapple count increments once.
4. Release and reattach the grapple.
   - Pass: momentum is preserved on release and invalid targets do not increment the count.
5. Pick up the package with `E`.
   - Pass: package remains visible, follows the carry point, and HUD changes state.
6. Drop and throw the package with `E` and `Q` or right mouse.
   - Pass: package returns to physics immediately and can be recovered.
7. Use the fan lift.
   - Pass: active fan cycles visibly and pushes dynamic player/package bodies.
8. Touch the spike hazard with the player and package.
   - Pass: player hazard causes failure; package hazard applies damage or destruction feedback.
9. Deliver a healthy package to the green zone.
   - Pass: level enters `Delivered`, result UI shows time, grapples, damage, checklist, rating, and score.
10. Destroy or lose the package, then attempt delivery or reset.
    - Pass: destroyed delivery is rejected or failed, and `R` reloads the scene.

## Tuning Checklist

- Player move acceleration, max speed, jump impulse, air control.
- Grapple range, attach feedback, swing distance, release momentum.
- Package mass, damping, carry offset, throw force.
- Impact threshold, damage multiplier, fragile package modifiers.
- Fan force, cycle duration, active fraction.
- Spike package damage and player fail messaging.
- Quick delivery time, low grapple target, clean damage limit.

## Current Validation Notes

- Automated EditMode coverage exists for delivery scoring calculations.
- Unity Editor play-mode validation is still required on a machine with Unity `6000.3.16f1` installed.
