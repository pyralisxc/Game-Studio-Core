using System.Collections.Generic;
using NeonBlack.Gameplay.Core.Contracts;
using UnityEngine;
#if NEONBLACK_ENABLE_PYS_AUTHORING
using Pys.Authoring.Contracts;
#endif

namespace NeonBlack.Gameplay.Data.Definitions.Rules
{
    /// <summary>
    /// Designer-authored logical board piece identity.
    /// </summary>
#if NEONBLACK_ENABLE_PYS_AUTHORING
    [AuthoringContract(
        Category = "Tabletop, Grid",
        CapabilityPath = "Tabletop/Board/Board Piece Definition",
        Surface = AuthoringSurface.Goal,
        Summary = "Project-window creation path for tabletop board pieces.",
        RequiredFields = new[] { nameof(pieceId), nameof(displayName) },
        SetupSteps = new[] { "Set Piece Id and Display Name.", "Assign Visual Prefab only when this board piece should override the presenter fallback piece visual." },
        SuccessChecks = new[] { "Verify the piece is instantiated correctly on the board with either its assigned visual prefab or the presenter fallback." },
        Tags = new[] { "capability:Tabletop", "capability:Grid", "runtime:BoardCardTabletop" }
    )]
#endif
    [CreateAssetMenu(menuName = "NeonBlack/Rules/Board Piece Definition", fileName = "BoardPieceDefinition", order = -90)]
    public class BoardPieceDefinition : ScriptableObject, IRuntimeValidationProvider
    {
        public IEnumerable<RuntimeValidationIssue> GetRuntimeValidationIssues()
        {
            return RuntimeValidationIssueUtility.FromLocalValidationMessages(GetValidationIssues(), this);
        }

        public string pieceId = "piece.default";
        public string displayName = "Piece";
        public string pieceFamily = "General";
        public GameObject visualPrefab;
        public string[] tags;

        public void Sanitize()
        {
            if (string.IsNullOrWhiteSpace(pieceId))
                pieceId = name;

            if (string.IsNullOrWhiteSpace(displayName))
                displayName = string.IsNullOrWhiteSpace(pieceId) ? "Piece" : pieceId;

            if (string.IsNullOrWhiteSpace(pieceFamily))
                pieceFamily = "General";
        }

        public List<string> GetValidationIssues()
        {
            List<string> issues = new List<string>();

            if (string.IsNullOrWhiteSpace(pieceId))
                issues.Add("Piece id is required.");

            if (string.IsNullOrWhiteSpace(displayName))
                issues.Add("Display name is required.");

            if (string.IsNullOrWhiteSpace(pieceFamily))
                issues.Add("Piece family is required.");

            return issues;
        }

        private void OnValidate()
        {
            Sanitize();
        }
    }
}
