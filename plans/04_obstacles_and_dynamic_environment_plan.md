# Obstacles And Dynamic Environment Plan

## Goal

Add a small prototype set of hazards and dynamic environment pieces that make package delivery a physics puzzle.

## Implementation Steps

1. Implement a fall or water zone as the primary reset/failure hazard.
2. Implement spikes as a package/player hazard with clear collision feedback.
3. Add one dynamic puzzle element:
   - fan that pushes player and package with force, or
   - moving platform/elevator that changes route timing.
4. Give hazards separate handling for player and package when needed.
5. Add clear debug or visual markers for hazard zones during prototype development.
6. Keep hazard damage values tuneable.
7. Ensure obstacles support route planning instead of random unavoidable failure.

## Acceptance Criteria

- At least two hazard types are present in the prototype level.
- At least one dynamic environment object affects player or package routing.
- Hazards can damage or destroy the package according to package durability rules.
- Hazard behavior is readable before the player commits to the route.
- The level remains completable without requiring perfect execution.

## Validation Checklist

- Test player entering each hazard.
- Test package entering or colliding with each hazard.
- Test hazard effects while the package is carried and while it is free.
- Test the dynamic object at different timing moments.
- Test whether the safer route remains valid.

## Out Of Scope

- Fire.
- Electricity.
- Traffic.
- Birds.
- Cranes.
- Rotating beams.
- Complex chain-reaction puzzle machinery.
