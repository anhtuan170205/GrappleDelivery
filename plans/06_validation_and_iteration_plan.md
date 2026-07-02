# Validation And Iteration Plan

## Goal

Define the validation process for the playable prototype so implementation work can be tested consistently and tuned toward the GDD pillars.

## Implementation Steps

1. Establish a repeatable manual smoke test:
   - open prototype scene
   - start play mode
   - move, jump, grapple, swing, release
   - pick up, carry, throw, damage, and deliver package
   - trigger failure/reset
2. Add automated tests only where they provide stable value:
   - package state transitions
   - delivery validation
   - scoring calculations
   - damage threshold logic
3. Maintain a tuning checklist:
   - player move speed
   - jump force
   - grapple range
   - grapple swing feel
   - package mass
   - package drag
   - carry offset
   - throw force
   - impact damage threshold
   - hazard damage
4. Review scene wiring after any prefab or scene change.
5. Require a session report in `memory_bank/` after each coding session.

## Acceptance Criteria

- The prototype has a clear pass/fail smoke test.
- Core delivery behavior can be validated without guessing expected outcomes.
- Tuning values are centralized enough to adjust quickly.
- Known failures and skipped checks are documented in session reports.
- Implementation progress remains traceable across sessions.

## Validation Checklist

- Run Unity compile after gameplay code changes.
- Run available EditMode or PlayMode tests when they exist.
- Complete one successful delivery in play mode.
- Trigger at least one package failure/destruction path.
- Read changed files and scene/prefab references before finalizing work.

## Out Of Scope

- Performance profiling beyond obvious prototype issues.
- Platform certification.
- Automated visual regression testing.
- Long-term analytics or telemetry.
- Release build pipeline.
