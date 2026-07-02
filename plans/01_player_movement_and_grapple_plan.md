# Player Movement And Grapple Plan

## Goal

Implement the prototype player controller for 2D movement, jumping, grappling, and swinging. The movement must support momentum-driven route planning and package transport.

## Implementation Steps

1. Create a 2D player object with `Rigidbody2D`, grounded collision, and a clear physics material setup.
2. Add PC controls through Unity Input System:
   - move left/right
   - jump
   - aim grapple with mouse or analog direction
   - fire/release grapple
   - interact with package
   - throw package
3. Implement walk and jump with tuneable values for move acceleration, max speed, jump impulse, air control, and coyote/buffer timing if needed.
4. Implement grapple targeting against a dedicated grappleable layer.
5. Implement swinging with a 2D joint or equivalent Unity physics approach that preserves momentum.
6. Show development feedback for grapple aim, hit point, active rope, and failed grapple attempts.
7. Track grapple count for the result/scoring plan.

## Acceptance Criteria

- The player can walk, jump, aim, grapple to valid surfaces, swing, and release.
- Grapple movement preserves useful momentum instead of snapping the player along a fixed path.
- Invalid grapple targets fail cleanly and visibly.
- Grapple count increments only when a grapple successfully attaches.
- Movement remains controllable while carrying a package.

## Validation Checklist

- Test grounded movement on flat surfaces and rooftops.
- Test jump and air control before, during, and after grapple release.
- Test grapple attach, swing, release, and reattach.
- Test invalid targets, max grapple range, and blocked line of sight if implemented.
- Test with and without a carried package.

## Out Of Scope

- Advanced tricks such as wall-running or double jump.
- Combat actions.
- Networked movement.
- Final animation polish.
- Full accessibility remapping beyond using Input System actions.
