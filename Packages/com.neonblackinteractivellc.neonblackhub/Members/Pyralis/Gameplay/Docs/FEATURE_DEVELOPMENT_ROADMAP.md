# NeonBlack Gameplay Feature Development Roadmap

This roadmap tracks active expansion priorities. It is not a history log, audit archive, or exhaustive feature inventory.

## North Star

New gameplay work should follow this loop:

```text
Implement gameplay feature
  -> expose setup through Unity-authored assets and components
    -> validate local and cross-object readiness
      -> guide the user through native Unity workflows with an Editor walkthrough
        -> verify the authored route in Play Mode
```

PYS remains an optional diagnostic observer when available; it is not the user-facing walkthrough. Avoid guide-only runtime systems, hidden auto-wiring, or duplicated setup registries.

## Current Priority Order

1. **First playable pawn route**
   - Start with a `Rigged3D` walkthrough: author the pawn and participant, assign input and movement profiles, place it in a scene with authored spawn points and camera routing, then prove it in Play Mode.
   - Keep `Sprite2D` and `Billboard2_5D` as later branches from the same session/participant setup rather than separate startup architectures.
   - Use Unity Tutorial Framework for playback and Tutorial Authoring Tools to create the walkthrough; remove the authoring-tools package before final delivery.

2. **Gameplay ownership simplification**
   - Keep input owned by `ParticipantDefinition`.
   - Keep physical pawn identity in explicit sibling components.
   - Keep optional capabilities as direct module-owned components/profiles.
   - Remove duplicate or hidden paths that hide missing authored setup.

3. **3D AI and world setup walkthrough**
   - Teach scene-owned world setup, enemy profile assignment, AI movement/detection modules, patrol points, and a visible chase proof.
   - Keep combat setup as a separate step/branch so enemy movement readiness is not mistaken for combat proof.

4. **3D multiplayer walkthroughs**
   - Prove local join before adding the network-authority route.
   - Reuse the participant/pawn flow; do not make a separate multiplayer pawn setup path.

5. **Authoring graph quality**
   - Intent filters graph guidance.
   - Overview and Guide show the forward path.
   - Map shows scene/setup reality.
   - Hygiene shows graph/code health.
   - Facts shows read-only vocabulary and evidence.
   - Resume this work when the external PYS package is available; it remains diagnostic rather than the user-facing walkthrough.

6. **Presentation and camera cleanup**
   - Keep scene camera ownership clear.
   - Pawns expose targets/sockets, not scene camera rigs.
   - Split large presentation or feedback scripts only at real ownership boundaries.

7. **Route expansion**
   - Add combat, interaction, traversal, RPG, tabletop, strategy, and scoring features through the same contract/reflection/graph loop.
   - Do not add a new setup route system for a genre.

## Done Criteria For A New Feature

- Runtime code compiles and has a clear single owner.
- Setup fields are visible in Unity-native Inspectors.
- Contract metadata explains human meaning only.
- Dependency tree or validators can prove required setup.
- The Unity Editor walkthrough guides native authoring actions and verifies the route without generating or repairing the user's scene.
- PYS graph projections remain optional diagnostics when the external package is available.
- Relevant edit/play tests or manual Unity proof passes cover the behavior.

## Documentation Rule

When feature work changes durable setup, update one of the living docs. Do not add a new roadmap, audit, plan, or setup guide unless it replaces an existing living doc.
