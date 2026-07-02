# AGENTS.md

This file provides guidance to Codex, Claude Code, and similar agents working in this Unity repository.

<!-- CODEGRAPH_START -->
## CodeGraph

In repositories indexed by CodeGraph (a `.codegraph/` directory exists at the repo root), reach for it BEFORE grep/find or reading files when you need to understand or locate code:

- **MCP tool** (when available): `codegraph_explore` answers most code questions in one call: the relevant symbols' verbatim source plus the call paths between them, including dynamic-dispatch hops grep cannot follow. Name a file or symbol in the query to read its current line-numbered source. If it is listed but deferred, load it by name via tool search.
- **Shell** (always works): `codegraph explore "<symbol names or question>"` prints the same output.

If there is no `.codegraph/` directory, skip CodeGraph entirely. Indexing is the user's decision.
<!-- CODEGRAPH_END -->

## Fast Context

- Project: `Grapple Delivery`
- Engine: Unity `6000.3.16f1`
- Current build scene:
  - `Assets/Scenes/SampleScene.unity`
- Main game type: single-player physics puzzle game about delivering packages with a grappling gun
- Primary reference doc: `Grapple_Delivery_GDD.md`
- Current repo state: early Unity project with URP 2D settings and minimal gameplay code/assets committed

## First Things To Read

For most tasks, start from these files:

- `Grapple_Delivery_GDD.md` - source of truth for game concept, pillars, package types, objectives, and art direction
- `ProjectSettings/ProjectVersion.txt` - Unity editor version
- `ProjectSettings/EditorBuildSettings.asset` - committed build scene list
- `Packages/manifest.json` - installed Unity packages and gameplay-relevant dependencies
- `Assets/Scenes/SampleScene.unity` - current committed scene

As gameplay systems are added, update this section with the key scripts, scenes, prefabs, and ScriptableObjects that become the real source of truth.

## Project Layout

- `Assets/Scenes` - committed Unity scenes
- `Assets/Settings` - URP 2D renderer and scene template settings
- `Assets/URP` - URP global settings and volume profile assets
- `Packages/manifest.json` - Unity package dependencies
- `ProjectSettings` - committed Unity project settings
- `Grapple_Delivery_GDD.md` - game design document

Avoid editing generated or local machine state unless explicitly required:

- `Library`
- `Temp`
- `Logs`
- `UserSettings`

## Primary Runtime Model

The intended game is a physics-driven delivery puzzle, not a combat or speed-only platformer.

The core loop from the GDD is:

1. Start level
2. Observe environment
3. Plan a route
4. Grapple through the level
5. Carry, throw, or catch the package
6. Deliver package
7. Receive score

When implementing gameplay, preserve the design emphasis:

- Momentum and timing should matter more than raw speed.
- The package is a separate physics object, not just inventory state.
- Levels should support multiple solutions through route planning and environmental interaction.
- Failures should be readable, funny, and driven by understandable physics.

## Core Pillars

### Physics

- Realistic-feeling momentum
- Swing mechanics
- Physics-driven package movement
- Collisions, weight, durability, and trajectories should be visible and predictable enough for puzzle solving

### Puzzle

- Multiple viable solutions per level
- Environmental interaction
- Route planning before and during movement
- Objectives that reward safe delivery, efficiency, and optional mastery

### Comedy

- Funny failures
- Unexpected but understandable physics outcomes
- Expressive NPC or world reactions when those systems are introduced

## Important Gameplay Concepts

### Player Abilities

Planned abilities from the GDD:

- Walk
- Jump
- Swing
- Grapple to surfaces
- Carry package
- Throw package

Grapple, carry, and throw should be designed together. Avoid building movement in a way that ignores package transport constraints.

### Package System

The package should be modeled as a physics object with:

- weight
- momentum
- durability
- collision

Planned package states:

- `Carried`
- `Swinging`
- `Thrown`
- `Sliding`
- `Delivered`
- `Destroyed`

Planned package types:

- Normal
- Fragile
- Heavy
- Balloon
- Magnetic
- Explosive

Prefer data-driven package definitions when more than one package type exists. Package-specific behavior should stay easy to inspect, test, and tune.

### Environment

Static environment elements:

- Buildings
- Rooftops
- Walls
- Poles

Dynamic environment elements:

- Elevators
- Fans
- Cranes
- Rotating beams

Obstacles:

- Water
- Fire
- Electricity
- Spikes
- Traffic
- Birds

Use environmental hazards and moving objects as puzzle components, not just decoration.

### Objectives And Scoring

Primary objective:

- Deliver the package safely.

Secondary objectives:

- Finish quickly
- Use fewer grapples
- Avoid package damage
- Collect optional items

Scoring should reinforce the primary fantasy: a creative courier delivering a physical object through difficult spaces.

## Art And Presentation Direction

The GDD defines the art style as:

- Low-poly
- Bright colors
- Cartoon
- Exaggerated physics

This repository currently uses URP 2D packages and settings. If the project direction becomes 3D low-poly, update the render pipeline, scene conventions, and this guide deliberately rather than mixing assumptions silently.

## Unity Editing Rules

### Scenes / Prefabs

- If a bug looks like wiring, do not assume the script is the only source of truth.
- Scene, prefab, collider, Rigidbody, joint, input action, and serialized field hookups are likely important for physics behavior.
- Prefer targeted code edits over broad scene/prefab changes unless the task explicitly asks for content wiring changes.
- When changing physics behavior, inspect Rigidbody/Rigidbody2D settings, collider materials, gravity scale, mass, drag, collision layers, and fixed timestep assumptions.

### Physics Implementation

- Use Unity physics primitives and joints where they fit before hand-rolling a parallel physics model.
- Keep player movement, grappling, and package physics deterministic enough to debug.
- Avoid teleporting the package except for controlled resets, level starts, or explicit delivery/destruction transitions.
- Package damage should come from understandable causes such as impact force, hazards, or durability rules.
- Prefer clear debug affordances for grapple anchors, package state, velocity, and delivery zones when building core systems.

### Input

- The project includes the Unity Input System package.
- Prefer Input System actions for new gameplay input unless an existing local pattern proves otherwise.
- Keep keyboard/mouse PC controls as the baseline platform target.

### Generated / Vendor Areas

Avoid editing these unless explicitly required:

- `Library`
- `Temp`
- `Logs`
- `UserSettings`
- package cache or generated Unity files

## Good Search Targets

This project is still small. For now, investigate in this order:

- design intent: `Grapple_Delivery_GDD.md`
- scenes: `Assets/Scenes`
- render/project settings: `Assets/Settings`, `Assets/URP`, `ProjectSettings`
- dependencies: `Packages/manifest.json`

As gameplay code is added, group searches by feature:

- grapple mechanics: player controller, grapple gun, rope/joint code, grapple target layers
- package transport: package controller, package state, pickup/carry/throw logic, durability
- delivery loop: level manager, delivery zone, scoring, timer, objective tracking
- hazards/environment: obstacle scripts, dynamic platforms, fans, cranes, rotating beams
- UI/feedback: score screen, delivery prompts, package damage indicators, NPC reactions

## Validation Expectations

For code changes, do the closest available validation:

1. Run Unity editor compile checks or available test commands when possible.
2. Run targeted EditMode or PlayMode tests when tests exist.
3. Re-read modified C# files and serialized assets for consistency.
4. Verify that package behavior still respects carry, throw, collision, damage, delivery, and destroyed states.
5. Check that changes do not break the current build scene list.

For physics/gameplay changes, also verify:

- grappling still preserves useful momentum
- package mass and collision still affect the route
- delivery cannot be completed by invalid package states unless intentionally designed
- fragile/heavy/special package assumptions are not hard-coded in a way that blocks future package types

For docs changes:

1. Keep statements tied to the GDD or concrete project files.
2. Prefer code-backed claims over assumptions from asset names.
3. Note uncertainty explicitly when scene wiring cannot be proven from text files alone.

If Unity, tests, or play-mode verification are not run, say so clearly in the final response.

## Workflow Memory

Use the repository's session template for session reports. This repo currently contains `_session_template 2.md` in memory_bank/.

After each coding session:

1. Read `_session_template 2.md`.
2. Create a session report in `memory_bank/` using the template structure.
3. Name the report like `YYYY-MM-DD-HHmm-short-title.md`.
4. Fill in the prompt, plan, TODO list, completed work, files touched, decisions, validation status, and notes for the next agent.
5. Do not modify `_session_template 2.md`; use it only as the source structure.
6. Do not create duplicate per-session summaries for the same work.

Create or maintain a session report when you:

- change code
- change project docs in a substantial way
- investigate/debug across multiple files
- leave work partially complete for a future agent

You may skip this for very small read-only tasks or brief answers with no meaningful repo work.

Session reports must always live in `memory_bank/`. If the directory is missing, create it before writing the report.

## Known Repo Facts

- Root `README.md` currently only contains `# GrappleDelivery`.
- Unity version from `ProjectSettings/ProjectVersion.txt`: `6000.3.16f1`.
- Build scene list currently contains `Assets/Scenes/SampleScene.unity`.
- `Packages/manifest.json` includes Unity Input System, URP, 2D packages, Unity Test Framework, and MCP for Unity.
- The GDD names the product `Grapple Delivery`.
- The GDD target platform is PC.
- The GDD genre is physics puzzle, casual, single-player.

## Good Doc Targets

If asked to document the game or architecture, anchor the doc to:

- `Grapple_Delivery_GDD.md`
- `Assets/Scenes`
- future gameplay scripts and prefabs under `Assets`
- `Packages/manifest.json`
- `ProjectSettings`

## Unity Documentation References

Useful official references for repo conventions:

- Default project directories: `https://docs.unity3d.com/Manual/default-directories.html`
- Project manifest file: `https://docs.unity3d.com/Manual/upm-manifestPrj.html`
- Prefabs: `https://docs.unity3d.com/Manual/Prefabs.html`
- Scenes: `https://docs.unity3d.com/Manual/working-with-scenes.html`
- ScriptableObject: `https://docs.unity3d.com/Manual/class-ScriptableObject.html`
- Unity Input System: `https://docs.unity3d.com/Packages/com.unity.inputsystem@latest`
- Unity physics: `https://docs.unity3d.com/Manual/PhysicsSection.html`
