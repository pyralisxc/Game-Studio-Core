using NeonBlack.Gameplay.Data.Profiles;
using NeonBlack.Gameplay.Data.Participants;
using NeonBlack.Gameplay.Modules.Character;
using NeonBlack.Gameplay.Core.Contracts;
using UnityEngine;
#if NEONBLACK_ENABLE_PYS_AUTHORING
using Pys.Authoring.Contracts;
#endif

namespace NeonBlack.Gameplay.Modules.Character
{
    /// <summary>
    /// Coordinates the 2D pawn stack.
    /// Movement, presentation, and reaction ownership live in dedicated 2D components.
    /// </summary>
#if NEONBLACK_ENABLE_PYS_AUTHORING
    [AuthoringContract(
        Category = "Kinetic Motor2 D",
        CapabilityPath = "Movement/Sprite2D/Kinetic Motor",
        Surface = AuthoringSurface.Goal,
        Summary = "Canonical 2D pawn motor; coordinates movement, animations, and reactions.",
        DocumentationUrl = "https://docs.neonblack.com/pyralis/movement",
        RequiredFields = new[] { nameof(movement), nameof(presentation) },
        RequiredComponents = new[] { typeof(Pawn2DMovementComponent), typeof(Pawn2DPresentationComponent) },
        SetupSteps = new[]
        {
            "Attach Motor2D to the 2D pawn root.",
            "Ensure Pawn2DMovementComponent and Pawn2DPresentationComponent are present.",
            "Wire sprite renderers and animators into the presentation component."
        },
        SuccessChecks = new[] { "Enter Play Mode and move the character. Verify the pawn responds to input and flips facing direction correctly." },
        RoleTags = new[] { "Motor2D", "PawnRoot", "PhysicalIdentity" },
        Tags = new[] { "capability:KineticMotor2D", "runtime:CharacterPawnGameplay", "axiom:Dimensions2D", "axiom:Realtime", "lane:Sprite2D", "priority:Primary" }
    )]
#endif
    [AddComponentMenu("NeonBlack/Gameplay/Modules/Character/Sprite2D/Motor 2D")]
    [RequireComponent(typeof(Pawn2DMovementComponent))]
    [RequireComponent(typeof(Pawn2DPresentationComponent))]
    public sealed class Motor2D : MonoBehaviour, IActorReactionResponder, IActorMovementModifierReceiver, IFacingDirectionProvider, IActorHazardImpactTarget, IActorMotionStateReader, IActorMovementInputReceiver2D, IActorCombatMovementState
    {
        private Pawn2DMovementComponent movement;
        private Pawn2DPresentationComponent presentation;

        public Vector2 MoveDirection
        {
            get => movement != null ? movement.MoveDirection : Vector2.zero;
            set
            {
                if (movement != null)
                    movement.MoveDirection = value;
            }
        }

        public Vector2 CurrentVelocity => movement != null ? movement.CurrentVelocity : Vector2.zero;
        public Vector3 MotionVelocity => CurrentVelocity;
        public bool FacingRight => movement != null && movement.FacingRight;
        public bool IsDashing => movement != null && movement.IsDashing;
        public bool IsHazardImpactImmune => IsDashing;
        public bool IsDead => movement != null && movement.IsDead;
        public bool IsGrounded => movement != null && movement.IsGrounded;
        public bool IsAirborne => movement != null && !movement.IsGrounded;
        public float DashCooldownRemaining => movement != null ? movement.DashCooldownRemaining : 0f;
        public bool IsActionLocked => movement != null && movement.IsActionLocked;
        public bool IsActing
        {
            get => IsActionLocked;
            set => SetActionLock(value);
        }

        private void Awake()
        {
            movement = GetComponent<Pawn2DMovementComponent>();
            presentation = GetComponent<Pawn2DPresentationComponent>();
        }

        public bool TryDash(Vector2 direction)
        {
            bool started = movement != null && movement.TryDash(direction);
            if (started)
                presentation?.PlayDashFeedback();
            return started;
        }

        public void Jump() => movement?.Jump(0f);

        public void PlayDeathAnimation()
        {
            if (movement == null || movement.IsDead)
                return;

            movement.NotifyDeath();
            presentation?.PlayDeathFeedback();
        }

        public void ResetForRound(Vector3 position)
        {
            movement?.ResetForRound(position);
            presentation?.ResetForRound();
        }

        public void ResetMoveToIdle()
        {
            movement?.ResetMoveToIdle();
            presentation?.ResetMoveToIdle();
        }

        public void SetActionLock(bool locked) => movement?.SetActionLock(locked);
        public void ApplyReactionLock(float duration) => movement?.ApplyReactionLock(duration);
        public void ClearReactionLock() => movement?.ClearReactionLock();
        public void SetStatusMoveSpeedMultiplier(float multiplier) => movement?.SetStatusMoveSpeedMultiplier(multiplier);
        public void SetStatusActionLock(bool locked) => movement?.SetStatusActionLock(locked);

        public void ApplyMovementProfile(PawnProfileApplicationContext context, PawnMovementProfile movementProfile) =>
            movement?.ApplyMovementProfile(context, movementProfile);

        public void ApplyPresentationProfile(PawnProfileApplicationContext context, PawnPresentationProfile presentationProfile) =>
            presentation?.ApplyPresentationProfile(context, presentationProfile);
    }
}
