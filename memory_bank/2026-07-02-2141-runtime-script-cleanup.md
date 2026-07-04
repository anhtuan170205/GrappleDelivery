# Session Memory: Runtime Script Cleanup
Date: 2026-07-02 21:41

## Plan
- Inspect current prototype runtime scripts and scene references.
- Move scripts out of the prototype namespace/folder while preserving Unity `.meta` GUIDs.
- Rename prototype classes to runtime gameplay classes.
- Tighten script responsibilities and remove stale serialized data.
- Validate scripts through Unity MCP and check the console.

## What Was Done
- Moved all gameplay scripts from `Assets/Scripts/Prototype/Runtime` to `Assets/Scripts/Runtime`, preserving script `.meta` GUIDs so scene components keep their bindings.
- Renamed runtime types: `PlayerController`, `Package`, `LevelController`, `DeliveryZone`, `FailZone`, `GrappleSurface`, `GameplayHud`, `CameraFollow`, `BoxVisual`, `SpriteFactory`, `GameplayInput`, `GameplayInputAction`, `PackageState`, `PackageType`, and `LevelState`.
- Updated `Assets/Scenes/SampleScene.unity` editor class identifiers from `GrappleDelivery.Prototype.*` to `GrappleDelivery.Runtime.*`.
- Moved horizontal movement reads into `GameplayInput`.
- Made `LevelController` and `CameraFollow` support serialized references with scene lookup fallback.
- Added explicit `LevelController` singleton teardown.
- Added `PackageState.Sliding` and package motion-state updates for dropped/sliding packages.
- Improved delivery/fail trigger lookup with `GetComponentInParent`.
- Removed remaining prototype naming from generated sprite labels and HUD title.
- Removed stale serialized `throwForce` from the player component in `SampleScene`.

## Files Touched
- `Assets/Scripts/Runtime/PlayerController.cs` — renamed runtime player controller and delegated movement input.
- `Assets/Scripts/Runtime/Package.cs` — renamed runtime package controller and added sliding motion state handling.
- `Assets/Scripts/Runtime/LevelController.cs` — renamed runtime level controller, added serialized reference fallback and singleton cleanup.
- `Assets/Scripts/Runtime/GameplayInput.cs` — renamed input helper and added `ReadMove`.
- `Assets/Scripts/Runtime/GameplayInputAction.cs` — renamed input action enum.
- `Assets/Scripts/Runtime/PackageState.cs` — renamed package state enum and added `Sliding`.
- `Assets/Scripts/Runtime/PackageType.cs` — renamed package type enum.
- `Assets/Scripts/Runtime/LevelState.cs` — renamed level state enum.
- `Assets/Scripts/Runtime/DeliveryZone.cs` — renamed delivery trigger and improved package lookup.
- `Assets/Scripts/Runtime/FailZone.cs` — renamed fail trigger and improved component lookup.
- `Assets/Scripts/Runtime/GrappleSurface.cs` — renamed marker and disallowed duplicates.
- `Assets/Scripts/Runtime/GameplayHud.cs` — renamed HUD and removed prototype label.
- `Assets/Scripts/Runtime/CameraFollow.cs` — renamed camera follow and made tuning serialized.
- `Assets/Scripts/Runtime/BoxVisual.cs` — renamed simple box visual component.
- `Assets/Scripts/Runtime/SpriteFactory.cs` — renamed sprite factory and removed prototype generated asset names.
- `Assets/Scripts/Runtime.meta` — added Unity folder metadata for runtime scripts.
- `Assets/Scenes/SampleScene.unity` — updated script class identifiers and removed stale serialized field.
- `Assets/Scripts/Prototype.meta` — removed obsolete prototype folder metadata.
- `Assets/Scripts/Prototype/Runtime.meta` — removed obsolete prototype runtime folder metadata.

## Key Decisions
- Kept script `.meta` GUIDs during file moves to preserve scene component bindings.
- Kept current simple MonoBehaviour architecture instead of introducing ScriptableObjects or prefabs before the project needs them.
- Kept the IMGUI HUD as a temporary runtime debug HUD, but removed prototype naming.
- Used serialized references with lookup fallback to keep scene wiring explicit without making the current scene brittle.