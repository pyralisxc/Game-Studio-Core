using System.Collections.Generic;
using NeonBlack.Gameplay.Core.Contracts;
using NeonBlack.Gameplay.Core.Types.Animation;
using UnityEngine;
#if NEONBLACK_ENABLE_PYS_AUTHORING
using Pys.Authoring.Contracts;
#endif

namespace NeonBlack.Gameplay.Data.Definitions.Combat
{
    /// <summary>
    /// Authored shared combat move that can be reused by 2D, 2.5D, and rigged 3D actors.
    /// </summary>
#if NEONBLACK_ENABLE_PYS_AUTHORING
    [AuthoringContract(
        Category = "Combat, Animation",
        CapabilityPath = "Combat/Actions/Combat Action Definition",
        Surface = AuthoringSurface.Goal,
        Summary = "Project-window creation path for one combat action.",
        RequiredFields = new[] { nameof(displayName), nameof(inputType), nameof(animationSignal), nameof(hitBoxZone) },
        SuccessChecks = new[] { "Verify the combat action triggers the correct animation and applies damage/weapon effects." },
        RoleTags = new[] { "IntentRouteEssential", "CombatDefinitionRouteSupport" },
        Tags = new[] { "capability:Combat", "capability:Animation", "runtime:Combat", "runtime:AnimationPresentation" }
    )]
#endif
    [CreateAssetMenu(menuName = "NeonBlack/Combat/Combat Action Definition", fileName = "CombatActionDefinition")]
    public class CombatActionDefinition : ScriptableObject, IRuntimeValidationProvider
    {
        public IEnumerable<RuntimeValidationIssue> GetRuntimeValidationIssues()
        {
            if (comboStep < 1)
                yield return RuntimeValidationIssue.Required("Combo Step must be at least 1.", nameof(comboStep), nameof(CombatActionDefinition), issueCode: "CombatAction.ComboStep.Invalid");
            if (comboWindow < 0f)
                yield return RuntimeValidationIssue.Required("Combo Window cannot be negative.", nameof(comboWindow), nameof(CombatActionDefinition), issueCode: "CombatAction.ComboWindow.Invalid");
            if (weapon == null)
                yield return RuntimeValidationIssue.Required("No Weapon Data assigned. Attack may not have damage or range stats.", nameof(weapon), nameof(CombatActionDefinition), issueCode: "CombatAction.Weapon.Missing");
            if (string.IsNullOrWhiteSpace(hitBoxZone))
                yield return RuntimeValidationIssue.Required("Hit Box Zone is required so the combat action can activate the authored hitbox slot.", nameof(hitBoxZone), nameof(CombatActionDefinition), issueCode: "CombatAction.HitBoxZone.Missing");

            if (weapon != null)
            {
                foreach (RuntimeValidationIssue issue in weapon.GetRuntimeValidationIssues())
                {
                    if (issue != null && !string.IsNullOrWhiteSpace(issue.Message))
                    {
                        yield return new RuntimeValidationIssue(
                            $"Weapon: {issue.Message}",
                            nameof(weapon),
                            nameof(CombatActionDefinition),
                            "Open the assigned WeaponData and resolve the named issue.",
                            "Assigned WeaponData reports no validation issues.",
                            issue.Severity,
                            "CombatAction.Weapon." + issue.IssueCode);
                    }
                }
            }
        }

        public string displayName = "Combat Action";
        public CombatInputType inputType = CombatInputType.Primary;
        public CombatActionArchetype archetype = CombatActionArchetype.Strike;
        public ActorAnimationSignal animationSignal = ActorAnimationSignal.AttackPrimary;
        public int comboStep = 1;
        public bool requiresHitConfirmForNextBranch = true;
        public bool finisherResetsCombo = false;
        public float comboWindow = 0.35f;
        public float cooldownOverride = -1f;
        public string hitBoxZone = "Punch";
        public WeaponData weapon;

        public void Sanitize()
        {
            if (string.IsNullOrWhiteSpace(displayName))
            {
                displayName = !string.IsNullOrWhiteSpace(name) ? name : "Combat Action";
            }

            comboStep = Mathf.Max(1, comboStep);
            comboWindow = Mathf.Max(0f, comboWindow);
            cooldownOverride = cooldownOverride < 0f ? -1f : cooldownOverride;
            if (string.IsNullOrWhiteSpace(hitBoxZone))
            {
                hitBoxZone = "Punch";
            }
        }

        private void OnValidate()
        {
            Sanitize();
        }
    }
}
