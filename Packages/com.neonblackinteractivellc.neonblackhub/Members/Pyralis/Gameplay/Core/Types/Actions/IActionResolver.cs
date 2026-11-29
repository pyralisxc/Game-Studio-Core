using NeonBlack.Gameplay.Core.Contracts;
#if NEONBLACK_ENABLE_PYS_AUTHORING
using Pys.Authoring.Contracts;
#endif

namespace NeonBlack.Gameplay.Core.Actions
{
#if NEONBLACK_ENABLE_PYS_AUTHORING
    [AuthoringContract(
        Category = "Session",
        Surface = AuthoringSurface.Goal,
        Summary = "Resolves gameplay actions like movement, attacks, or logic triggers.",
        DocumentationUrl = "https://docs.neonblack.com/pyralis/action-resolvers",
        SetupSteps = new[] { "Implement IActionResolver in a new class.", "Register the implementation with an IActionQueueService owner." },
        SuccessChecks = new[] { "Check if CanResolve returns true for its intended ActionId." },
        Tags = new[] { "capability:Session" }
    )]
#endif
    public interface IActionResolver
    {
        bool CanResolve(ActionExecutionContext context);
        ActionValidationResult ValidateAction(ActionExecutionContext context);
        ActionResolutionResult ResolveAction(ActionExecutionContext context);
    }
}
