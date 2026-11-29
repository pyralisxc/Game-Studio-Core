using System.Collections.Generic;
using NeonBlack.Gameplay.Core.Contracts;
using UnityEngine;
#if NEONBLACK_ENABLE_PYS_AUTHORING
using Pys.Authoring.Contracts;
#endif

namespace NeonBlack.Gameplay.Modules.Combat
{
#if NEONBLACK_ENABLE_PYS_AUTHORING
    [AuthoringContract(
        Category = "Combat, Input",
        CapabilityPath = "Combat/Actions/Guard Input Adapter 2D",
        Surface = AuthoringSurface.Goal,
        Summary = "Forwards 2D guard input into a sibling actor guard controller.",
        SetupSteps = new[] 
        { 
            "Add a component that implements IActorGuardController to the same GameObject.",
            "Route input from an adapter into this bridge."
        },
        SuccessChecks = new[] { "Verify the guard feature activates when the guard input is triggered." },
        Tags = new[] { "capability:Combat", "capability:Input" }
    )]
#endif
    [AddComponentMenu("NeonBlack/Gameplay/Modules/Combat/Pawn/Sprite2D/Actor Guard Input Bridge 2D")]
    public class GuardInputAdapter2D : MonoBehaviour, IActorGuardInputReceiver2D, IRuntimeValidationProvider
    {
        public IEnumerable<RuntimeValidationIssue> GetRuntimeValidationIssues()
        {
            if (GetComponent<IActorGuardController>() == null)
                yield return RuntimeValidationIssue.Required("No sibling IActorGuardController is available for guard input.");
        }
        private IActorGuardController _guardFeature;

        private void Awake()
        {
            _guardFeature = GetComponent<IActorGuardController>();
        }

        public void HandleGuardStartInput()
        {
            ResolveGuardFeature();
            _guardFeature?.BeginGuard();
        }

        public void HandleGuardEndInput()
        {
            ResolveGuardFeature();
            _guardFeature?.EndGuard();
        }

        private void ResolveGuardFeature()
        {
            _guardFeature ??= GetComponent<IActorGuardController>();
        }
    }
}
