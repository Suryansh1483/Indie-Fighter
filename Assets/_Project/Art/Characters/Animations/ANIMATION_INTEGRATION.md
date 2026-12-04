# Character Animation Integration

## Current project state

The six fighter prefabs use primitive hierarchies named like `Vanguard_PlaceholderModel`; no imported character model or Avatar exists. The controller recognizes those existing visual roots and also supports `VisualRoot/PlaceholderModel` for new prefabs. The twelve existing `.anim` clips contain no curves, so they are placeholders, not playable fighting animations.

`PlayerAnimator.controller` supplies a Base Layer for Idle, Walk, Jump, punches, kicks, HeavyAttack, BlockIdle, HeatBurst, SpecialMove and HitReaction. Keep this controller as the shared state-machine base.

## Gameplay and presentation ownership

- `PlayerMovement`, `PlayerStateMachine`, `PlayerAttackController`, `BlockController` and `HitReactionController` own gameplay state.
- `PlayerAnimationController` reads those states and drives Animator parameters and temporary placeholder poses.
- `PlayerAttackController.ExecuteAttack` and `CombatAttackData` remain the only owners of startup, active, recovery and hitbox timing.
- Never add animation events that activate hitboxes, apply damage, or change attack timing.
- Hitstop remains a combat effect. Animation pose code uses scaled `Time.deltaTime`.

## Animator parameters

The shared controller currently defines:

- Floats: `MoveSpeed`.
- Bools: `IsGrounded`, `IsBlocking`.
- Triggers: `Jump`, `LeftPunch`, `RightPunch`, `LeftKick`, `RightKick`, `HeavyAttack`, `HeatBurst`, `SpecialMove`, `HitReaction`.

The presentation script checks parameter name and type before setting one. This lets future controllers add optional state parameters without errors.

## Per-character clips and Avatar

Create a `CharacterAnimationProfile` asset for each rigged character. Assign it to that fighter's `PlayerAnimationController` component.

- Assign its Humanoid or Generic `Avatar`.
- Assign compatible clips to profile slots.
- The profile builds an `AnimatorOverrideController` over the shared controller.
- Override keys match the current base clip names: `Idle`, `Walk`, `Jump`, `LeftPunch`, `RightPunch`, `LeftKick`, `RightKick`, `HeavyAttack`, `BlockIdle`, `HeatBurst`, `SpecialMove`, `HitReaction`.
- Leave a slot empty to keep the shared clip.

Root motion stays disabled. Rigidbody movement remains authoritative. The Animator stays on the gameplay root; place the rig under `VisualRoot`. Replace `PlaceholderModel` with the custom model while keeping root scale at 1, feet at local Y=0, and model forward at local +Z.

## Temporary poses

When an existing placeholder visual root exists, the controller drives idle breathing, directional locomotion, crouch, jump, dash, attack, block, hit, knockdown, recovery and KO poses. If no visual hierarchy and no Avatar exist, it builds a runtime primitive placeholder. It changes only visual child transforms. It does not move the gameplay root or colliders.

When a rigged model replaces `PlaceholderModel`, procedural poses stop. Animator clips and the assigned Avatar take over.

## Animation event names

Compatible authored clips may call:

- `AnimationEvent_Footstep`
- `AnimationEvent_Landed`
- `AnimationEvent_SpecialEffect`

These events request presentation only. None performs combat work. Current placeholder clips have no authored events.

