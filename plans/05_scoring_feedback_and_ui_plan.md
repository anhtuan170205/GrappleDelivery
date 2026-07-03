# Scoring Feedback And UI Plan

## Goal

Implement basic prototype feedback and result UI that makes delivery success, failure, damage, time, and grapple count understandable.

## Implementation Steps

1. Add minimal in-game UI for:
   - package condition
   - timer
   - grapple count
   - current objective or delivery prompt
2. Add result UI for:
   - delivered or failed
   - completion time
   - grapple count
   - package damage
   - simple rating or objective checklist
3. Track secondary objectives from the GDD:
   - finish quickly
   - use fewer grapples
   - avoid damage
4. Add feedback events:
   - package picked up
   - package thrown
   - package damaged
   - package destroyed
   - delivery accepted
   - delivery rejected
5. Include lightweight comedy placeholders such as bounce reactions, simple text reactions, or exaggerated failure effects.

## Acceptance Criteria

- The player can tell whether the package is healthy, damaged, delivered, or destroyed.
- The result screen shows time, grapple count, and package damage.
- Failed delivery attempts explain why they failed.
- Comedy feedback supports failures without obscuring gameplay clarity.
- UI works with keyboard/mouse prototype flow.

## Validation Checklist

- Complete a clean delivery and verify result values.
- Complete a damaged delivery and verify package damage display.
- Destroy the package and verify failure feedback.
- Use multiple grapples and verify count accuracy.
- Restart/reset after result if that action exists in the prototype.

## Out Of Scope

- Full score economy.
- Online leaderboards.
- Currency, upgrades, or progression rewards.
- Fully animated NPC reaction system.
- Final menu flow.
