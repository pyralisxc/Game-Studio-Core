using System.Collections.Generic;
using UnityEngine;
using NeonBlack.Gameplay.Core.Contracts;
#if NEONBLACK_ENABLE_PYS_AUTHORING
using Pys.Authoring.Contracts;
#endif

namespace NeonBlack.Gameplay.Data.Profiles
{
#if NEONBLACK_ENABLE_PYS_AUTHORING
    [AuthoringContract(
        Category = "Puzzle, Inventory",
        CapabilityPath = "RPG/Inventory/Profiles/Pickup Profile",
        Surface = AuthoringSurface.Profile,
        Summary = "Tuning asset for the actor-level pickup collection feature.",
        DocumentationUrl = "https://docs.neonblack.com/pyralis/inventory",
        SetupSteps = new[] { "Assign to a Pawn or Interaction component." },
        SuccessChecks = new[] { "Walk over a pickup and verify it is collected." },
        Tags = new[] { "capability:Puzzle", "capability:Inventory", "runtime:CharacterPawnGameplay" },
        Selectable = false
    )]
#endif
[CreateAssetMenu(menuName = "NeonBlack/Profiles/Pickup Profile", fileName = "PickupProfile")]
    public class PickupProfile : ScriptableObject, IRuntimeValidationProvider
    {
        public IEnumerable<RuntimeValidationIssue> GetRuntimeValidationIssues()
        {
            if (!enableAutoCollect && !enableInteractionCollect)
                yield return RuntimeValidationIssue.Recommended("Auto Collect and Interaction Collect are both disabled, so this pickup profile will not collect pickups.");
        }

        public bool enableAutoCollect = true;
        public bool enableInteractionCollect = true;
        public float interactionRadius = 1f;
        public LayerMask collectibleLayers = Physics2D.AllLayers;
        public LayerMask collectibleLayers3D = Physics.DefaultRaycastLayers;
        public float overlapRadius3D = 1f;
        public bool preferNearestPickup = true;

        public void Sanitize()
        {
            interactionRadius = Mathf.Max(0f, interactionRadius);
            overlapRadius3D = Mathf.Max(0f, overlapRadius3D);
        }

        private void OnValidate()
        {
            Sanitize();
        }
    }
}
