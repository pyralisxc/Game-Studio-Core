using System.Collections.Generic;
using NeonBlack.Gameplay.Core.Contracts;
using UnityEngine;
#if NEONBLACK_ENABLE_PYS_AUTHORING
using Pys.Authoring.Contracts;
#endif

namespace NeonBlack.Gameplay.Data.Profiles
{
#if NEONBLACK_ENABLE_PYS_AUTHORING
    [AuthoringContract(
        Category = "Puzzle, Session",
        CapabilityPath = "Interaction/Profiles/Interaction Profile",
        Surface = AuthoringSurface.Profile,
        Summary = "Defines how an actor interacts with world objects.",
        DocumentationUrl = "https://docs.neonblack.com/pyralis/interaction",
        SetupSteps = new[] { "Set Interaction Cooldown." },
        SuccessChecks = new[] { "Verify the actor can trigger interaction events on compatible world objects." },
        Tags = new[] { "capability:Puzzle", "capability:Session", "runtime:CharacterPawnGameplay" },
        Selectable = false
    )]
#endif
    [CreateAssetMenu(menuName = "NeonBlack/Profiles/Interaction Profile", fileName = "InteractionProfile")]
    public class InteractionProfile : ScriptableObject, IRuntimeValidationProvider
    {
        public IEnumerable<RuntimeValidationIssue> GetRuntimeValidationIssues()
        {
            yield break;
        }

        public bool enableInteraction = true;
        public float interactionCooldown = 0.1f;
        public bool triggerInteractAnimationWhenUnhandled = true;

        public void Sanitize()
        {
            interactionCooldown = Mathf.Max(0f, interactionCooldown);
        }

        private void OnValidate()
        {
            Sanitize();
        }
    }
}
