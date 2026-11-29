using System.Collections.Generic;
using NeonBlack.Gameplay.Core.Contracts;
using UnityEngine;
#if NEONBLACK_ENABLE_PYS_AUTHORING
using Pys.Authoring.Contracts;
#endif

namespace NeonBlack.Gameplay.Data.Definitions.Rules
{
    /// <summary>
    /// Designer-authored phase within a turn.
    /// </summary>
#if NEONBLACK_ENABLE_PYS_AUTHORING
    [AuthoringContract(
        Category = "Tabletop, Turn Based",
        CapabilityPath = "Tabletop/Board/Phase Definition",
        Surface = AuthoringSurface.Goal,
        Summary = "Project-window creation path for turn phase rules.",
        RequiredFields = new[] { nameof(phaseId), nameof(displayName), nameof(allowsActionSelection) },
        SuccessChecks = new[] { "Verify that the phase allows or restricts actions as defined." },
        Tags = new[] { "capability:Tabletop", "capability:TurnBased", "runtime:BoardCardTabletop" }
    )]
#endif
    [CreateAssetMenu(menuName = "NeonBlack/Rules/Phase Definition", fileName = "PhaseDefinition", order = -60)]
    public class PhaseDefinition : ScriptableObject, IRuntimeValidationProvider
    {
        public IEnumerable<RuntimeValidationIssue> GetRuntimeValidationIssues()
        {
            return RuntimeValidationIssueUtility.FromLocalValidationMessages(GetValidationIssues(), this);
        }

        public string phaseId = "phase.default";
        public string displayName = "Phase";
        public bool allowsActionSelection = true;
        public bool endsTurnWhenComplete;

        public void Sanitize()
        {
            if (string.IsNullOrWhiteSpace(phaseId))
                phaseId = name;

            if (string.IsNullOrWhiteSpace(displayName))
                displayName = string.IsNullOrWhiteSpace(phaseId) ? "Phase" : phaseId;
        }

        public List<string> GetValidationIssues()
        {
            List<string> issues = new List<string>();

            if (string.IsNullOrWhiteSpace(phaseId))
                issues.Add("Phase id is required.");

            if (string.IsNullOrWhiteSpace(displayName))
                issues.Add("Display name is required.");

            return issues;
        }

        private void OnValidate()
        {
            Sanitize();
        }
    }
}
