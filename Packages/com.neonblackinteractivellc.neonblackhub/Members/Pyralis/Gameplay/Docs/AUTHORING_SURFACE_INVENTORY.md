# Authoring Surface Ownership Inventory

This inventory maps current Unity-facing owners, authored data, adapters, and setup/validation responsibilities. It records current structure, not a cleanup checklist.

Project Unity target: `6000.6.10f1` (Editor validation pending).

Inventory snapshot:

- Gameplay C# files under `Members/Pyralis/Gameplay`: 565 total, 535 runtime after excluding editor folders.
- Top-level runtime distribution: Core 72, Data 159, Glue 40, Modules 241, Networking 7, Presentation 16.
- Editor distribution: 30 C# files across the top-level Editor lane and module editor folders.
- Package assemblies found: 35
- PYS Authoring is external and currently unavailable; gameplay contract metadata is gated behind `NEONBLACK_ENABLE_PYS_AUTHORING`.

## Package Area Snapshot

This is the current ownership and simplification pressure by package area. Counts exclude editor-only scripts.

| Section | Runtime scripts | Current role | Simplification pressure | Next posture |
| --- | ---: | --- | --- | --- |
| `Core` | 72 | Stable contracts, tiny shared type vocabulary, and neutral runtime language. | Keep small; do not turn contracts into behavior. Watch for contracts that only exist for one obsolete caller. | Audit only when deleting a concrete feature seam or replacing direct communication with a better command/event/state-reader contract. |
| `Data` | 159 | ScriptableObject definitions, profiles, config, and data-backed handoff contracts. | High field/profile count can become a second implementation layer if profiles collect local fallback values. | Favor focused capability profiles. Remove required PYS fields that duplicate runtime validation or sanitized tuning. Do not create a mega profile. |
| `Glue` | 40 | Bootstrap, lifetime, participant services, feature service registration, scene flow, spawning, and wiring reports. | Largest current file is `GameplayWiringReportBuilder` at 807 lines. Glue can become a smart manager if report/build/register policies are not separated by ownership. | Continue policy extraction and report parity first. Do not move folders or delete service addresses until `RUNTIME_WIRING_AUDIT.md` parity gates are complete. |
| `Modules/Character` | 49 | Pawn identity, movement, physical state, and pawn-facing sibling modules. | Visible pawn surfaces must stay readable, but movement internals are large enough to hide feature behavior. | Preserve current pawn surfaces. Move internal lanes into private models/state machines only when it reduces inspector-facing components or duplicated ownership. |
| `Modules/Combat` | 54 | Health, hitboxes, weapons, pawn combat, enemy combat, projectiles, combat state, and combat UI. | High script count is expected, but direct feature coupling and component-local fallback combat payloads remain the main risk. | Keep authored combat definitions as source truth. Consolidate only duplicate adapters after reference checks and manual Unity proof. |
| `Modules/Feedback` | 18 | Actor feedback publishers/receivers, participant feedback stream, HUD surfaces, and damage-number output. | Feedback ownership is split between participant routing, concrete HUD widgets, actor feedback, and popup output. Direct TMP label compatibility remains. | Keep concrete HUD widgets. Remove direct label compatibility only after serialized scene refs disappear. Keep `DamageNumberSpawner` as the authored sink surface. |
| `Modules/Hazards` | 20 | Hazard profiles, runtime zones, spawners, impact data, and hazard feedback. | Several large hazard files suggest profile/application and runtime-output lanes may be mixed. | Audit `HazardSpawner`, `Hazard`, and `HazardDifficultyController` for profile-owned payloads versus scene output before moving code. |
| `Modules/Rpg` | 38 | RPG services, UI presenters, panel routers, and RPG domain runtime. | UI presenter count and file size are high; risk is one panel becoming a local game framework. | Start with panel presenter ownership tables. Extract reusable view helpers only when multiple presenters duplicate identical UI mechanics. |
| `Modules/Input` | 5 | Input readers/adapters for participant-owned pawn control. | `PlayerInputHandler` is large and should remain behind the supported adapter rather than becoming another setup surface. | Keep `Motor2DInputAdapter` as the 2D Add Component surface. Pawn input actions come only from the controlling participant's `InputProfile`. |
| `Modules/Interaction` | 9 | Collectibles and interaction dispatch surfaces. | Moderate; likely healthy after score-sink cleanup, but generic spawning still needs sample/editor proof. | Keep collectible behavior module-owned. Avoid moving score/hazard coupling back into concrete modules. |
| `Modules/Tabletop` | 9 | Board/action runtime and scene-facing board UI. | Runtime-created board views are valid output, but presenter complexity can grow quickly. | Keep generated board/piece views as output. Move reusable board UI mechanics to helpers only after duplicate presenter code appears. |
| `Modules/Traversal` | 9 | Traversal profile application and 3D traversal capability. | Current count is controlled. Main risk is leaking Character references back into traversal. | Preserve Data-owned traversal seams and profile ownership. Do not collapse traversal into movement unless setup becomes clearer. |
| `Modules/Enemies` | 17 | Enemy AI, combat handoff, reaction, movement, and editor-facing enemy ownership. | Watch same-capability direct combat edges; some are still accepted, but should remain explainable. | Keep enemy decisions issuing combat commands. Do not move combat setup back into enemy editor/runtime. |
| `Modules/Scoring` | 5 | Score service and score/bonus scene components. | Low count. Main risk is old scene naming or placeholder service assumptions. | Keep score sink/event seams. Audit old member scene identifiers before deleting compatibility. |
| `Modules/Encounters`, `Environment`, `Settings`, `Spawning` | 8 total | Small focused feature/runtime utility lanes. | Low script count; risk is premature consolidation into broader managers. | Leave mostly unchanged unless a concrete stale adapter or duplicate route appears. |
| `Networking` | 7 | Optional NGO extension layer. | Should remain isolated and opt-in. | Avoid touching during simplification unless shared DTOs or authority seams drift. |
| `Presentation` | 16 | Camera, animation, visual, HUD infrastructure. | Large camera/animation files and runtime-created helper output need disciplined proof. | Keep concrete Unity surfaces. Extract only proven reusable policy/model code; do not move module behavior into Presentation. |

Current metrics:

- Runtime script counts by top-level section: Core 72, Data 159, Glue 40, Modules 241, Networking 7, Presentation 16.
- Runtime script counts by largest module groups: Combat 54, Character 49, RPG 38, Hazards 20, Feedback 18, Enemies 17.
- Largest runtime files currently include `GameplayWiringReportBuilder`, `Hazard.PatternSequences`, `HazardSpawner`, `HazardDifficultyController`, `CinemachineCameraRigController`, `Hazard`, `DialogueService`, `ActorAnimationDriver`, and `CameraRigProfileApplier`.
- Name-pattern scan found 82 manager/router/binder/presenter/adapter/relay/service/controller class declarations. These are review pressure, not automatic deletion.
- Scene search/runtime creation scan found 73 `GetComponentsInChildren`, find, instantiate, or `new GameObject` hits across runtime package sections. Classify each as valid runtime output, setup evidence, or hidden setup repair before changing it.
- Required-field scan finds 99 contract declarations. The visible sample is now mostly reaction/status/traversal profiles, score/time labels, projectile masks, camera profiles/targets, tabletop board/UI refs, combat sequences, hitbox zones, and concrete route/service setup rather than obvious optional media/profile/tuning false positives.

## Classification Rules

- Owner: owns gameplay behavior or lifecycle.
- Profile: owns authored tuning or reusable configuration.
- Adapter: converts one stable contract to another.
- Pass-through: forwards calls without owning rules.
- Validator: reports setup evidence.
- Presentation: displays state without owning gameplay rules.
- Scene Service: scene-authored service or scene-scale behavior.
- Sample-only: example content, not core package architecture.

## Owner Scripts

These are current behavior or lifecycle owners. They should not be collapsed into a generic manager. Refactors should make their visible Unity role clearer and move only unrelated or pass-through work away from them.

### Core / Glue Owners

- `Glue/Bootstrap/GameplaySessionBootstrap.cs` - scene startup and session handoff owner.
- `Glue/Lifetime/GameplayLifetimeScope.cs` - VContainer composition owner for the route/service graph.
- `Glue/Session/SessionStateService.cs` - session lifecycle state owner.
- `Glue/Participants/ParticipantRosterService.cs` - participant registry and player-provider owner.
- `Glue/Spawning/ParticipantSpawnService.cs` - participant pawn placement owner.
- `Glue/InputRouting/ParticipantInputRouter.cs` - participant input handoff owner.
- `Glue/SceneServices/TimeScaleService.cs` - global time scale and hit-pause owner.
- `Glue/SceneFlow/Arcade2D/ArcadeGameFlowController.cs` - arcade route flow owner.
- `Glue/SceneFlow/Navigation/SceneLoader.cs` - scene navigation owner.
- `Glue/SceneFlow/Navigation/LevelRegistry.cs` - authored level registry owner.
- `Glue/SceneFlow/Navigation/LevelData.cs` - authored level entry owner.

### Pawn / Character Owners

- `Modules/Character/Runtime/Shared/PawnRoot.cs` - pawn identity and participant profile handoff owner.
- `Modules/Character/Runtime/Sprite2D/Motor2D.cs` - shared 2D motor surface.
- `Modules/Character/Runtime/Sprite2D/Pawn2DMovementComponent.cs` - 2D movement and locomotion state owner.
- `Modules/Character/Runtime/Sprite2D/Pawn2DPresentationComponent.cs` - 2D pawn presentation facade.
- `Modules/Character/Runtime/Rigged3D/Motor3D.cs` - 3D pawn composition root.
- `Modules/Character/Runtime/Rigged3D/Pawn3DInputModule.cs` - 3D pawn input handoff owner.
- `Modules/Character/Runtime/Rigged3D/Pawn3DPresentationComponent.cs` - 3D pawn presentation facade.
- `Modules/Character/Runtime/Shared/Components/Rigged3D/Pawn3DMovementComponent.cs` - 3D movement and traversal-facing movement owner.

### Combat / Hazard / Interaction Owners

- `Modules/Combat/Pawn/Shared/PawnCombatBehaviour.cs` - shared pawn combat owner.
- `Modules/Combat/Pawn/Sprite2D/PawnCombatBehaviour2D.cs` - 2D pawn combat owner.
- `Modules/Combat/Health/HealthComponent.cs` - actor health owner.
- `Modules/Combat/Status/ActorStatusEffectComponent.cs` - actor status-effect owner.
- `Modules/Combat/Flow/CombatFlowController.cs` - combat flow owner.
- `Modules/Hazards/Runtime/Sprite2D/Hazard.cs` - serialized runner for one arcade 2D hazard pattern prefab; class name remains stable for Unity references, while the Unity-facing menu/contract uses "Arcade 2D Hazard Pattern".
- `Modules/Hazards/Runtime/Zones/Sprite2D/DamageZone2D.cs` - 2D damage-zone owner.
- `Modules/Hazards/Runtime/Zones/Rigged3D/DamageZone.cs` - 3D damage-zone owner.
- `Modules/Interaction/Runtime/Shared/ActorInteractionComponent.cs` - actor interaction request owner.
- `Modules/Interaction/Runtime/Collectibles/Sprite2D/Collectible2D.cs` - 2D collectible owner.
- `Modules/Interaction/Runtime/Collectibles/Rigged3D/Collectible3D.cs` - 3D collectible owner.
- `Modules/Interaction/Runtime/Collectibles/Sprite2D/CollectibleSpawner2D.cs` - collectible spawn owner.

### Optional Domain Owners

- `Modules/Enemies/Runtime/Rigged3D/EnemyAI.cs` - enemy behavior coordinator.
- `Modules/Enemies/Runtime/Rigged3D/EnemyMovementModule.cs` - enemy movement owner.
- `Modules/Enemies/Runtime/Rigged3D/EnemyDetectionModule.cs` - enemy detection owner.
- `Modules/Enemies/Runtime/Rigged3D/EnemyAnimationModule.cs` - enemy animation handoff owner.
- `Modules/Encounters/Runtime/Rigged3D/ArenaZone.cs` - encounter zone owner.
- `Modules/Spawning/Runtime/Rigged3D/Spawner.cs` - generic 3D spawn utility owner.
- `Modules/Spawning/Runtime/Rigged3D/EnemySpawner.cs` - enemy spawn utility owner.
- `Modules/Tabletop/Runtime/Rules/TabletopBoardSelectionController.cs` - tabletop selection owner.
- `Modules/Settings/GameplaySettingsService.cs` - gameplay settings apply owner.
- `Networking/Characters/NetworkedSessionStateService.cs` - networked session override owner.
- `Networking/Characters/NetworkedParticipantRosterService.cs` - networked participant roster override owner.
- `Networking/Characters/NetworkedParticipantSpawnService.cs` - networked spawn override owner.

## Profile Assets

These are authored data owners. The simplification target is to make these profiles more useful without turning them into one giant profile.

### Shared Route / Pawn Profiles

- `Data/Definitions/SessionDefinition.cs`
- `Data/Definitions/GameModeDefinition.cs`
- `Data/Definitions/ParticipantDefinition.cs`
- `Data/Definitions/PawnDefinition.cs`
- `Data/Profiles/InputProfile.cs`
- `Data/Profiles/InputZoneSet.cs`
- `Data/Profiles/SettingsProfile.cs`
- `Data/Profiles/PlayfieldProfile.cs`
- `Data/Profiles/CameraRigProfile.cs`
- `Data/Profiles/PawnMovementProfile.cs`
- `Data/Profiles/PawnPresentationProfile.cs`
- `Data/Profiles/PawnAnimationProfile.cs`
- `Data/Profiles/PawnTraversalProfile.cs`
- `Data/Profiles/InteractionProfile.cs`
- `Data/Profiles/PickupProfile.cs`
- `Data/Profiles/TopDownHopProfile.cs`

### Combat / Hazard / Feedback Profiles

- `Data/Profiles/Combat/PawnCombatProfile.cs`
- `Data/Profiles/Combat/EnemyCombatProfile.cs`
- `Data/Profiles/Combat/ActorCombatReactionProfile.cs`
- `Data/Profiles/Combat/ActorStatusEffectProfile.cs`
- `Data/Definitions/Combat/CombatActionDefinition.cs`
- `Data/Definitions/Combat/CombatSequenceDefinition.cs`
- `Data/Definitions/Combat/ProjectileDefinition.cs`
- `Data/Definitions/Combat/ProjectileImpactDefinition.cs`
- `Data/Definitions/Combat/StatusEffectDefinition.cs`
- `Data/Definitions/Combat/WeaponData.cs`
- `Data/Definitions/Combat/EnemyAttack.cs`
- `Data/Definitions/Combat/FireModeDefinition.cs`
- `Data/Profiles/ActorFeedbackProfile.cs`
- `Data/Profiles/HazardFeedbackProfile.cs`
- `Data/Presentation/FlashEffectProfile.cs`
- `Modules/Hazards/Runtime/Data/HazardImpactProfile.cs`
- `Modules/Hazards/Runtime/Shared/HazardData.cs`
- `Modules/Hazards/Runtime/Shared/HazardDataCatalog.cs`

### RPG / Tabletop Profiles And Definitions

- `Data/Definitions/Rpg/DialogueGraphDefinition.cs`
- `Data/Definitions/Rpg/EquipmentSlotDefinition.cs`
- `Data/Definitions/Rpg/EquippableItemDefinition.cs`
- `Data/Definitions/Rpg/HubDefinition.cs`
- `Data/Definitions/Rpg/ItemCatalogDefinition.cs`
- `Data/Definitions/Rpg/ItemDefinition.cs`
- `Data/Definitions/Rpg/NpcDefinition.cs`
- `Data/Definitions/Rpg/ProgressionCurveDefinition.cs`
- `Data/Definitions/Rpg/QuestDefinition.cs`
- `Data/Definitions/Rpg/SkillTreeDefinition.cs`
- `Data/Definitions/Rpg/StatDefinition.cs`
- `Data/Definitions/Rpg/VendorDefinition.cs`
- `Data/Definitions/Rules/BoardDefinition.cs`
- `Data/Definitions/Rules/BoardMovePolicyDefinition.cs`
- `Data/Definitions/Rules/BoardPieceDefinition.cs`
- `Data/Definitions/Rules/BoardTerminalConditionDefinition.cs`
- `Data/Definitions/Rules/PhaseDefinition.cs`
- `Data/Definitions/Rules/TurnOrderDefinition.cs`

## Adapter Scripts

These scripts currently look like bridge surfaces. Some are valid Unity-facing adapters; others may become internal implementation details after module/profile cleanup.

- `Modules/Input/Runtime/Sprite2D/Motor2DInputAdapter.cs`
- `Modules/Input/Runtime/Sprite2D/PlayerInputHandler.cs`
- `Modules/Character/Runtime/Sprite2D/InteractionInputAdapter2D.cs`
- `Modules/Combat/Pawn/Sprite2D/GuardInputAdapter2D.cs`
- `Modules/Combat/Pawn/Shared/PawnHitBoxModule.cs`
- `Modules/Feedback/Runtime/Participants/ParticipantFeedbackRelay.cs`
- `Modules/Feedback/Runtime/UI/ParticipantHealthHudBinder.cs`
- `Modules/Feedback/Runtime/UI/ParticipantFeedbackHudPresenter.cs`
- `Modules/Rpg/UI/RpgHubPanelRouter.cs`
- `Modules/Rpg/UI/RpgPanelRoutePresenter.cs`
- `Presentation/HUD/Settings/SettingsMenu.cs`
- `Presentation/HUD/Settings/SettingsScreen.cs`

## Pass-through Candidates

These are not confirmed deletions. They are first-pass candidates because their names or scan hits suggest forwarding, binding, routing, or fallback behavior. Inspect behavior before changing them.

### Highest-Value First Pass

- `Modules/Feedback/Runtime/UI/ParticipantHealthHudBinder.cs`
- `Modules/Feedback/Runtime/UI/ParticipantHealthPanel.cs`
- `Modules/Feedback/Runtime/UI/ParticipantTimedTextPanel.cs`
- `Modules/Feedback/Runtime/UI/ParticipantFeedbackHudPresenter.cs`
- `Modules/Feedback/Runtime/Participants/ParticipantFeedbackRelay.cs`
- `Modules/Feedback/Runtime/Participants/ParticipantFeedbackService.cs`
- `Modules/Feedback/Runtime/Shared/ActorFeedbackComponent.cs`
- `Modules/Feedback/Runtime/Shared/ActorFloatingFeedbackReceiver.cs`
- `Modules/Feedback/Runtime/UI/DamageNumberSpawner.cs`

### Feedback HUD And Popup Ownership

Retain the Feedback UI split:

- `ParticipantHealthHudBinder` owns participant selection, participant health lookup, and binding to panel surfaces.
- `ParticipantHealthPanel` owns concrete TMP/Image health presentation.
- `ParticipantTimedTextPanel` owns one reusable temporary text surface.
- `ParticipantFeedbackHudPresenter` owns participant feedback stream subscription, participant message filtering, and routing stream messages into direct legacy labels or reusable timed text panels.
- `ParticipantFeedbackRelay` is a valid participant-context adapter from actor feedback events into participant feedback messages.
- `ParticipantFeedbackService` is the valid stream owner.
- `ActorFeedbackComponent` is the actor-local publisher.
- `ActorFloatingFeedbackReceiver` and `DamageNumberSpawner` are presentation owners for world-space feedback and pooled numeric output. The pooled `DamageNumber` implementation lives inside the spawner file instead of exposing a separate script.

Do not collapse these into one HUD/feedback script. direct TMP label compatibility remains current because `Members/Public/La Cucarachacha/Scenes/MainMenu.unity` still serializes `statusLabel` on `ParticipantFeedbackHudPresenter`. Local widget gaps are recommended Inspector/prefab issues rather than required PYS route blockers. `ParticipantHudTargetBinding` was removed after GUID/reference checks because it was hidden pass-through glue with only two concrete consumers; participant filtering now lives directly on the concrete HUD components. The remaining simplification pressure is to keep contracts accurate, remove direct-label compatibility only after authored scenes no longer serialize it, and keep status/damage/heal routing behavior complete.

### Traversal Profile Ownership

`PawnTraversalProfile` owns reusable traversal toggles and tuning. `Pawn3DTraversalComponent` owns the direct 3D traversal runtime surface and applies the profile into climb/hang tuning, while its custom inspector owns concrete Unity-local setup checks for the profile and sibling movement components.

Do not treat capability toggles such as jump, dodge, climb, or hang as PYS-required fields. They are authored variation. PYS should surface traversal intent and codebase-quality evidence; invalid enabled tuning remains runtime-validation evidence on the profile, and concrete missing component/profile wiring remains an Inspector concern for the direct component.

### Secondary Candidates

- `Presentation/Visuals/TextFlasher.cs`
- `Presentation/Visuals/SpriteFlasher.cs`
- `Presentation/Visuals/ActorShadowDriver.cs`
- `Presentation/HUD/GameFlow/Sprite2D/GameFlowHudController.cs`
- `Presentation/HUD/UI/UIOrientationHandler.cs`
- `Modules/Rpg/UI/RpgHubPanelRouter.cs`
- `Modules/Rpg/UI/RpgPanelRoutePresenter.cs`
- `Modules/Rpg/UI/RpgDialoguePanelPresenter.cs`
- `Modules/Rpg/UI/RpgQuestBoardPanelPresenter.cs`
- `Modules/Rpg/UI/RpgSkillTreePanelPresenter.cs`
- `Modules/Rpg/UI/RpgVendorPanelPresenter.cs`
- `Modules/Rpg/UI/RpgLoadoutPanelPresenter.cs`
- `Modules/Rpg/UI/HubInteractionHudPresenter.cs`

## Validator Candidates

These providers have two owners:

- Unity-local checks: missing field, missing sibling, invalid range, missing prefab.
- PYS-semantic checks: route contradiction, topology, proof target, cross-object readiness.

### Data Validators

- `Data/Definitions/SessionDefinition.cs`
- `Data/Definitions/GameModeDefinition.cs`
- `Data/Definitions/PawnDefinition.cs`
- `Data/Definitions/Actions/ActionDefinition.cs`
- `Data/Definitions/ActorAnimationDefinition.cs`
- `Data/Definitions/Combat/CombatActionDefinition.cs`
- `Data/Definitions/Combat/CombatSequenceDefinition.cs`
- `Data/Definitions/Combat/EnemyAttack.cs`
- `Data/Definitions/Combat/ProjectileDefinition.cs`
- `Data/Definitions/Combat/ProjectileImpactDefinition.cs`
- `Data/Definitions/Combat/StatusEffectDefinition.cs`
- `Data/Definitions/Combat/WeaponData.cs`
- `Data/Definitions/Rpg/*Definition.cs`
- `Data/Definitions/Rules/*Definition.cs`
- `Data/Profiles/*.cs`
- `Data/Profiles/Combat/*.cs`

### Runtime Validators

- `Glue/Bootstrap/GameplaySessionBootstrap.cs`
- `Glue/InputRouting/ParticipantInputRouter.cs`
- `Glue/Participants/ParticipantRosterService.cs`
- `Glue/Spawning/ParticipantSpawnService.cs`
- `Glue/Session/SessionStateService.cs`
- `Glue/SceneFlow/Navigation/LevelData.cs`
- `Glue/SceneFlow/Navigation/LevelRegistry.cs`
- `Modules/Character/Runtime/Sprite2D/Pawn2DMovementComponent*.cs`
- `Modules/Character/Runtime/Sprite2D/Pawn2DPresentationComponent*.cs`
- `Modules/Combat/Health/HealthComponent.cs`
- `Modules/Combat/Pawn/Shared/PawnCombatBehaviour*.cs`
- `Modules/Combat/Pawn/Sprite2D/PawnCombatBehaviour2D*.cs`
- `Modules/Combat/Pawn/Sprite2D/GuardInputAdapter2D.cs`
- `Modules/Hazards/Runtime/Sprite2D/Hazard*.cs`
- `Modules/Hazards/Runtime/Zones/Sprite2D/DamageZone2D*.cs`
- `Modules/Hazards/Runtime/Zones/Rigged3D/DamageZone*.cs`
- `Modules/Hazards/Runtime/Shared/HazardFeedbackRuntime.cs`
- `Modules/Interaction/Runtime/Collectibles/Sprite2D/Collectible2D.cs`
- `Modules/Interaction/Runtime/Collectibles/Sprite2D/CollectibleFeedback2D*.cs`
- `Modules/Interaction/Runtime/Collectibles/Sprite2D/CollectibleSpawner2D.cs`
- `Modules/Interaction/Runtime/Collectibles/Rigged3D/Collectible3D.cs`
- `Modules/Rpg/UI/*.cs`
- `Modules/Scoring/Runtime/Shared/ParticipantScoreService.cs`
- `Modules/Scoring/Sprite2D/StillnessBonus2D.cs`
- `Modules/Spawning/Runtime/Rigged3D/Spawner.cs`
- `Presentation/Animation/ActorAnimationDriver.cs`
- `Presentation/Visuals/ActorShadowDriver.cs`
- `Presentation/Visuals/Rigged3D/BillboardFacing3D.cs`

## Presentation Scripts

These should remain display-focused. Refactors should move gameplay rules out of them, and prefer prefab/serialized references over runtime setup repair.

- `Presentation/Animation/ActorAnimationDriver.cs`
- `Presentation/Camera/CinemachineCameraRigController.cs`
- `Presentation/Camera/PawnCameraTarget.cs`
- `Presentation/Camera/Rigged3D/CameraOcclusionFader.cs`
- `Presentation/Camera/Zones/Rigged3D/CameraZone.cs`
- `Presentation/HUD/GameFlow/Sprite2D/GameFlowHudController.cs`
- `Presentation/HUD/Settings/SettingsMenu.cs`
- `Presentation/HUD/Settings/SettingsScreen.cs`
- `Presentation/HUD/UI/UIOrientationHandler.cs`
- `Presentation/Visuals/ActorShadowDriver.cs`
- `Presentation/Visuals/CameraShake.cs`
- `Presentation/Visuals/Rigged3D/BillboardFacing3D.cs`
- `Presentation/Visuals/SpriteFlasher.cs`
- `Presentation/Visuals/TextFlasher.cs`
- `Modules/Combat/UI/WorldHealthBar.cs`
- `Modules/Rpg/UI/*.cs`
- `Modules/Tabletop/UI/*.cs`
- `Modules/Feedback/Runtime/UI/*.cs`

Presentation visual ownership: keep `SpriteFlasher` and `TextFlasher` as separate concrete Unity targets because SpriteRenderer and TMP_Text color ownership are different authoring surfaces. They should share the profile-backed `IVisualFlashPlayer` contract and avoid mutating shared materials. `BillboardFacing3D` and `ActorShadowDriver` remain concrete presentation helpers; their missing target/shadow output warnings should guide prefab inspection without blocking PYS route readiness.

Settings UI review note: keep `SettingsMenu` and `SettingsScreen` separate. `SettingsMenu` owns concrete settings controls for main-menu panels; `SettingsScreen` owns page swapping and optional gameplay pause. Their settings service can be injected by Glue or assigned through the Inspector, and individual UI controls are optional when a panel does not expose that setting.

Leaderboard UI review note: keep `LeaderboardScreen` as a Scoring-owned UI presenter. The leaderboard page and row surface are required to display entries; main-menu return wiring, back button, and status label are route/UI affordances that may be supplied elsewhere.

Navigation UI review note: `MainMenuController` and `LoadingScreenController` are route-owned UI surfaces. Main menu buttons, panels, and scene navigator references are optional per route composition when another system wires navigation; the configured game scene name is the durable menu target. Loading screen progress bar and label are optional presentation fields because the controller can load the pending scene without visible progress UI.

Game flow HUD review note: `GameFlowHudController` is a presentation owner for live score/time labels. HUD panel, game-over panel, buttons, settings screen, and final-score labels are optional route surfaces because the controller null-checks them and can operate as a focused live HUD.

RPG dialogue UI review note: `RpgDialoguePanelPresenter` owns dialogue rendering and choice submission for a dialogue panel. Authored graph data and a visible line label are the durable authoring requirements; route presenters can be resolved from parent/child hierarchy, NPC profiles can fall back from graph speaker ids, and speaker/choice/issue labels are optional surfaces depending on the panel design.

RPG panel action review note: RPG UI presenters remain valid panel owners when they expose concrete player actions. Vendor, loadout, quest board, and skill tree presenters should use their feature service when Glue provides one, but each action path must fall back to the same local service helper used by the rest of the presenter so standalone authored panels fail with domain issues instead of null service dereferences.

UI orientation review note: `UIOrientationHandler` owns captured RectTransform layout snapshots for portrait and landscape. The serialized `portrait` and `landscape` objects are not meaningful required fields by themselves; the real setup requirement is that each layout has been captured through the inspector workflow.

Lifetime scope review note: `GameplayLifetimeScope` is the visible composition root, but `InjectLoadedScenesOnBuild` is a runtime property set by `GameplaySessionBootstrap`, not an Inspector-authored field. PYS should require the lifetime-scope component route anchor, not a non-serialized bootstrap handoff option.

Level session review note: `LevelSession` is a static cross-scene navigation handoff. `ChosenSceneName` and `IsRandom` are runtime state set by menu or flow code, not setup fields. PYS can describe the route contract, but it should not classify those transient properties as required authoring fields.

Pawn combat review note: pawn combat authoring should require the combat definitions and hitbox/projectile surfaces that give the component meaning, not every numeric tuning value copied from `PawnCombatProfile`. Cooldowns, damage values, aerial counts, weapon indices, combat token counts, and block-angle/reduction values are profile/component tuning with runtime validation or clamping; PYS should observe invalid tuning as codebase quality evidence rather than present those values as missing setup.

Pawn combat ownership: `PawnCombatBehaviour` is now the single shared pawn combat owner for combo flow, weapon data, block state/tuning, damage/knockback multipliers, and projectile launch defaults. The old `PawnDamageModule`, `PawnProjectileModule`, `PawnBlockModule`, and `PawnWeaponModule` scripts were internal lanes with no package or `Assets` GUID references, so they were cold-cut instead of kept as extra Unity-facing components. `PawnHitBoxModule` remains separate because named hitbox zones are a concrete authored sensor surface used by animation/combat timing. `PawnCombatRuntimeReferences` should stay narrow: motor/result/feedback/hitbox discovery only, not a recreated bundle of hidden sibling modules.

Enemy attack review note: `EnemyAttack` assets should require the animation signal and hitbox zone that define the attack's meaning. Range, damage, priority, weighting, and timing values are AI/combat tuning; invalid values should surface through runtime validation instead of PYS required-field setup.

Health component ownership: `HealthComponent` should require faction as semantic combat identity, while max health and regeneration values are component tuning. Invalid health tuning belongs in runtime validation so PYS observes it as quality evidence rather than missing setup.

Movement and detection review note: `Pawn2DMovementComponent.moveSpeed` and `EnemyDetectionModule` aggro/leash/line-of-sight settings are runtime tuning with validation evidence, not unconditional PYS required setup. `IMovementModule` is a runtime interface contract; its read-only properties describe behavior supplied by concrete modules and should not be listed as authorable required fields.

Hazard naming: the package has two hazard concepts. `DamageZone` and `DamageZone2D` are profile-backed damage volumes. The `Runtime/Sprite2D/Hazard*.cs` family is an arcade 2D pattern system: a `HazardData` pattern asset, a serialized `Hazard` prefab runner, a `HazardSpawner`, and a `HazardDifficultyController` pacing surface. Keep the serialized class names stable unless a prefab/scene migration is done in Unity; prefer the clearer Unity-facing names "Arcade 2D Hazard Pattern", "Arcade 2D Hazard Spawner", and "Arcade 2D Hazard Pacing". The `Hazard` component selects an internal pattern runner for Slam, Crossing, and Bouncy execution; those runner and sequence implementations live together in `Hazard.PatternSequences.cs` so the Unity-facing `Hazard.cs` remains focused on prefab/runtime setup.

HazardData ownership: keep `HazardData` as the existing serialized pattern asset unless an asset migration can reduce real Inspector load without forcing designers to chase multiple assets for one arcade hazard pattern. Use clear authoring language and custom-inspector grouping around Pattern Type, Slam Timing, Crossing Pattern, Bouncy Pattern, modifiers, collectibles, audio, and feedback.

Arcade 2D hazard ownership: keep the arcade 2D hazard family split by authoring role, but stop treating fallback pacing as required setup. `Hazard` owns one prefab runner instance and serialized prefab references. `Hazard.PatternSequences.cs` owns the private Slam, Crossing, and Bouncy runner implementations. `HazardSpawner` owns scene-level pooling, weighted prefab selection, camera-bounds spawn placement, split-child spawning, and runtime service handoff. `HazardDifficultyController` owns optional authored pacing progression and now carries its own PYS contract plus mode-specific runtime validation; the spawner can use fallback timing, so missing pacing is recommended evidence rather than a required PYS blocker. `HazardData` owns one pattern asset's tuning and modifiers until a deliberate asset migration proves a split would reduce Inspector load. `HazardFeedbackRuntime` owns hazard-local flash and popup presentation. Its popup `new GameObject` output is valid runtime presentation, and the spawner's `Instantiate` calls are valid pool creation from authored prefabs. `GetComponent` lookups in this family are setup evidence or same-prefab runtime resolution, not hidden setup repair.

Collectible ownership: keep 2D and 3D pickup collectors separate because they own different Unity physics surfaces (`Collider2D.Overlap` versus `Physics.OverlapSphereNonAlloc`). `PickupProfile` owns shared pickup intent and now reports only dimension-neutral profile issues; `ActorPickupCollector2D` and `ActorPickupCollector3D` own dimension-specific collider, layer, and radius validation. `Collectible2D` and `Collectible3D` remain concrete pickup behavior owners. `CollectibleSpawner2D` owns 2D pooling and spawn output. `CollectibleFeedback2D` is the scene-authored pickup award sink for score award routing plus optional audio/particle output, so its PYS contract now says "Collectible Award Feedback 2D" instead of hiding the scoring responsibility behind a feedback-only label. Current scoring sink surfaces are `ParticipantScoreService` and `StillnessBonus2D`; there is no live `ScoreSinkComponent` script in this package.

Camera and presentation ownership: keep `CinemachineCameraRigController` as the scene camera runtime owner for focus selection, split-screen routing, Cinemachine target assignment, playfield clamping, and 2D visible-area bounds. `CameraRigProfileApplier` remains a static profile-to-Cinemachine recipe helper rather than a visible component. `GameplaySessionBootstrap` already supplies the participant roster through `SetParticipantRoster`, so the camera rig no longer needs direct VContainer injection. The shared focus target `new GameObject` remains valid runtime camera output because it is an explicit Cinemachine follow target, not hidden setup repair. `SpriteFlasher` and `TextFlasher` remain separate concrete presentation targets because SpriteRenderer and TMP_Text color ownership differ; deeper flash routine consolidation is deferred until it can reduce code without creating an abstract visual manager.

Settings UI ownership: `SettingsMenu` and `SettingsScreen` now use `IGameplayRuntimeServicesReceiver` plus explicit `ConfigureRuntime` methods for settings/state handoff, or inspector-assigned `GameplaySettingsService` references. They no longer require direct VContainer injection. `GameFlowHudController` also uses the runtime-services handoff now that `GameplayRuntimeServicesContext` carries the narrow `IGameplaySessionFlow` and `ISessionScoreService` contracts it needs. Keep `CameraZone` injection in place until Glue exposes a clear camera-profile-switcher handoff through an appropriate Presentation/Data seam; cutting that now would make scene setup less clear, not simpler.

RPG/Tabletop presenter ownership: keep RPG panel presenters separate by panel route for now. Dialogue, quest board, vendor, loadout, skill tree, and hub panel routing own different domain-service calls and UI lifecycles; no shared presenter base is earned yet. `RpgPanelRoutePresenter` and `RpgHubPanelRouter` are valid lightweight routing/display surfaces. `TabletopBoardGridPresenter` owns board runtime state projection, selectable space/piece view creation, and action queue handoff; its runtime-created board and piece views are explicit presenter output, not setup repair. `TabletopBoardSpaceView` and `TabletopBoardPieceView` remain small reusable view primitives. `TabletopTurnStatusPresenter` now requires only the board presenter and TMP label; seat names are display copy with defaults, not required PYS setup.

## Scene Services

These are scene-authored or scene-scale surfaces. They should remain visible when they are required, not created silently to repair setup.

- `Glue/Bootstrap/GameplaySessionBootstrap.cs`
- `Glue/Lifetime/GameplayLifetimeScope.cs`
- `Glue/Participants/ParticipantRosterService.cs`
- `Glue/InputRouting/ParticipantInputRouter.cs`
- `Glue/Spawning/ParticipantSpawnService.cs`
- `Glue/Session/SessionStateService.cs`
- `Glue/SceneServices/TimeScaleService.cs`
- `Glue/SceneFlow/Navigation/SceneLoader.cs`
- `Glue/SceneFlow/Navigation/UI/SceneFader.cs`
- `Glue/SceneFlow/Navigation/UI/SceneGuard.cs`
- `Glue/SceneFlow/Navigation/UI/SplashScreenController.cs`
- `Glue/SceneFlow/Navigation/UI/MainMenuController.cs`
- `Glue/SceneFlow/Navigation/UI/LoadingScreenController.cs`
- `Presentation/Camera/CinemachineCameraRigController.cs`
- `Presentation/Visuals/CameraShake.cs`
- `Modules/Settings/GameplaySettingsService.cs`

## Runtime-Created Object Pressure

Runtime object creation is allowed for gameplay output. The audit target is hidden setup repair.

Likely valid gameplay output:

- `Modules/Feedback/Runtime/Shared/ActorFloatingFeedbackReceiver.Popups.cs` - creates floating feedback popups.
- `Modules/Hazards/Runtime/Shared/HazardFeedbackRuntime.cs` - creates hazard feedback popups.
- `Presentation/Camera/CinemachineCameraRigController.cs` - creates shared camera focus helper transform.
- `Glue/Spawning/PlayerSpawner.cs` - creates respawn countdown UI output.
- `Glue/SceneFlow/Navigation/UI/SceneFader.cs` - creates a fade overlay as runtime scene-flow output; the duration defaults are no longer required setup.
- `Glue/SceneFlow/Navigation/SceneLoader.cs` - creates a fade canvas as runtime scene-flow output; the duration default is no longer required setup.
- `Modules/Combat/UI/WorldHealthBar.Canvas.cs` - creates world-space health bar UI as presentation output for an authored `WorldHealthBar` component.
- `Modules/Tabletop/UI/TabletopBoardGridPresenter.cs` - creates runtime board space/piece views from authored board definitions; missing prefabs remain recommended, not required.

Current authored-output boundaries:

- `Modules/Character/Runtime/Sprite2D/Pawn2DPresentationComponent.cs` - optional dash/death audio now reads an authored `AudioSource` only when clips are assigned.
- `Modules/Hazards/Runtime/Sprite2D/HazardRuntimeReferences.cs` - optional hazard audio no longer auto-creates an `AudioSource`; `Hazard` validates assigned audio clips without an authored source.
- `Modules/Interaction/Runtime/Collectibles/Sprite2D/CollectibleFeedback2D.cs` - feedback audio now uses `RequireComponent(typeof(AudioSource))` and authored mixer routing.
- `Modules/Combat/Pawn/Sprite2D/HitBox2D.cs` - optional hit SFX no longer auto-creates an `AudioSource`.
- `Modules/Scoring/Sprite2D/StillnessBonus2D.cs` - optional bonus audio no longer auto-creates an `AudioSource`.
- `Presentation/Visuals/ActorShadowDriver.cs` - blob shadows now require an authored child `SpriteRenderer` or profile `shadowPrefab`; the driver no longer creates a generic `RuntimeShadow` object.

Needs review for Unity-native prefab/reference simplification:

- `Modules/Input/Runtime/Sprite2D/VirtualJoystick.cs` - auto-adds `CanvasGroup`; it is serialized in member scenes without the sibling component, so a code-only cut is deferred until a scene/sample pass.
- `Modules/Spawning/Runtime/Rigged3D/Spawner.cs` - can build GameObjects from sprites; retained as prototype utility output with validation guidance to prefer authored prefabs for reusable package content.

## Sample-only Content

Sample and member project content should not define the core package authoring surface.

- `Samples~/Example/*`
- `Members/Public/*`
- `Members/Jim/*`
- `Members/Squire/*`

Audit note: public/member media should continue moving toward explicit samples, Addressables, or route-owned content packages when it is not part of the always-imported core package surface.
