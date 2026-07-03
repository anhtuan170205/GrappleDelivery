# Session Memory: Carry Physics Rules
Date: 2026-07-04 01:18


## Plan

- Inspect current package carry logic and player movement penalty.
- Replace kinematic carry movement with physics-based carry rules.
- Make carried package mass affect player control and speed.
- Keep package/player self-collision from causing jitter while the package is held.
- Run available static validation and document Unity checks that could not be run.

## What Was Done
- Changed carried packages to remain `RigidbodyType2D.Dynamic`.
- Added a runtime `TargetJoint2D` to pull the package toward the carry point using spring frequency, damping, and max force.
- Removed carry-time `MovePosition` behavior so held packages preserve physical velocity and can lag behind the carry point.
- Added a carry break distance so an obstructed or heavily pulled package drops instead of snapping.
- Added player/package collision ignore while carrying to avoid self-collision jitter.
- Added reduced carried-impact damage instead of making carried packages fully immune to collision damage.
- Added player movement and max-speed penalty based on carried package mass.
- Added a clamped reaction force from the carry joint back onto the player.

## Files Touched
- `Assets/Scripts/Runtime/Package.cs` - physics-based carry rules, joint tuning, carried impact handling, carrier collision ignore, reaction force.
- `Assets/Scripts/Runtime/PlayerController.cs` - mass-based carry movement penalty and reaction force receiver.
- `Assets/Scenes/SampleScene.unity` - serialized new package carry tuning fields.
- `memory_bank/2026-07-04-0118-carry-physics-rules.md` - this session report.

## Key Decisions
- Used `TargetJoint2D` instead of parenting or direct position setting so the package stays a physical object while carried.
- Ignored collision only between the package collider and carrier collider while held; world and hazard collisions still apply.
- Kept delivery as `Kinematic` because delivery is a final state and intentionally freezes the package.
- Added a small clamped reaction force rather than full equal-and-opposite joint force to keep prototype control readable.
