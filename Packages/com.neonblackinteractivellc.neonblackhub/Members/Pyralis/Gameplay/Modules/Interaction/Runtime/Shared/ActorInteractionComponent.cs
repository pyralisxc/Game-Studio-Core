using NeonBlack.Gameplay.Core.Contracts;
using NeonBlack.Gameplay.Data.Profiles;
using NeonBlack.Gameplay.Data.Interactions;
using NeonBlack.Gameplay.Core.Types.Animation;
using UnityEngine;
#if NEONBLACK_ENABLE_PYS_AUTHORING
using Pys.Authoring.Contracts;
#endif

namespace NeonBlack.Gameplay.Modules.Interaction
{
    [AddComponentMenu("NeonBlack/Gameplay/Interaction/Actor Interaction Component")]
#if NEONBLACK_ENABLE_PYS_AUTHORING
    [AuthoringContract(
        StableId = "feature.actor.interaction",
        Category = "Puzzle, Input",
        CapabilityPath = "Interaction/Runtime/Actor Interaction Component",
        Surface = AuthoringSurface.Profile,
        Summary = "Receives interaction input and delegates it to IActorInteractionHandler sibling components.",
        RequiredInterfaces = new[] { typeof(IActorInteractionRequestReceiver) },
        RequiredInterfaceNames = new[] { "NeonBlack.Gameplay.Core.Contracts.IActorInteractionInputReceiver2D" },
        SetupSteps = new[]
        {
            "Create InteractionProfile.",
            "Add ActorInteractionComponent to the actor root.",
            "Assign InteractionProfile.",
            "Add IActorInteractionHandler components for interactable behaviors."
        },
        SuccessChecks = new[] { "Verify that TryHandleInteraction triggers one of the attached IActorInteractionHandlers." },
        Tags = new[] { "capability:Puzzle", "capability:Input", "lane:Interaction" },
        Selectable = false
    )]
#endif
    public class ActorInteractionComponent : GameplayTickBehaviour, IActorInteractionRequestReceiver
    {
        [SerializeField] private InteractionProfile interactionProfile;
        private ActorInteractionContext _context;
        private IActorInteractionHandler[] _handlers;
        private float _cooldownTimer;
        protected override GameplayTickDomain TickDomain => GameplayTickDomain.Interaction;
        protected override bool UsesGameplayTick => true;

        private void Awake()
        {
            Initialize();
        }

        protected override void OnGameplayTick(in GameplayTickContext context)
        {
            if (_cooldownTimer > 0f)
                _cooldownTimer -= context.DeltaTime;
        }

        private void Initialize()
        {
            _context = ActorInteractionContext.FromActor(gameObject);
            interactionProfile?.Sanitize();
            _handlers = GetComponents<IActorInteractionHandler>();
        }

        private void OnDestroy()
        {
            _context = null;
            _handlers = null;
            _cooldownTimer = 0f;
        }

        public bool TryHandleInteraction()
        {
            _context ??= ActorInteractionContext.FromActor(gameObject);

            if (_context == null || interactionProfile == null || !interactionProfile.enableInteraction || _cooldownTimer > 0f)
                return false;

            if (_handlers != null)
            {
                for (int i = 0; i < _handlers.Length; i++)
                {
                    if (_handlers[i] == null || ReferenceEquals(_handlers[i], this))
                        continue;

                    if (_handlers[i].TryHandleInteraction(_context))
                    {
                        StartCooldown();
                        return true;
                    }
                }
            }

            if (interactionProfile.triggerInteractAnimationWhenUnhandled)
            {
                _context.Animation?.TriggerSignal(ActorAnimationSignal.Interact);
                StartCooldown();
            }

            return interactionProfile.triggerInteractAnimationWhenUnhandled;
        }

        private void StartCooldown()
        {
            _cooldownTimer = Mathf.Max(interactionProfile != null ? interactionProfile.interactionCooldown : 0f, 0f);
        }
    }
}
