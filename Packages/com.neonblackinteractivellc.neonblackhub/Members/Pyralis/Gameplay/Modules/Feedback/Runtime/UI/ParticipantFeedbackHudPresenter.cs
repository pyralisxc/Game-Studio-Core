using System.Collections.Generic;
using NeonBlack.Gameplay.Core.Contracts;
using NeonBlack.Gameplay.Data.Participants;
using TMPro;
using UnityEngine;
#if NEONBLACK_ENABLE_PYS_AUTHORING
using Pys.Authoring.Contracts;
#endif

namespace NeonBlack.Gameplay.Modules.Feedback.UI
{
#if NEONBLACK_ENABLE_PYS_AUTHORING
    [AuthoringContract(
        Category = "U I",
        CapabilityPath = "UI/HUD/Participant Feedback Hud Presenter",
        Surface = AuthoringSurface.Goal,
        Summary = "Displays participant-specific feedback (combos, status, scores) in the HUD.",
        SetupSteps = new[] { "Attach to a HUD canvas element.", "Assign direct TMP labels, child timed panels, or both." },
        SuccessChecks = new[] { "Feedback messages (e.g. status applied) appear in the UI." },
        Tags = new[] { "capability:UI" }
    )]
#endif
    [AddComponentMenu("NeonBlack/Gameplay/Feedback/UI/Participant Feedback HUD Presenter")]
    public class ParticipantFeedbackHudPresenter : MonoBehaviour, IRuntimeValidationProvider
    {
        [Header("Participant Filter")]
        [SerializeField] private bool usePrimaryParticipant = true;
        [SerializeField] private int participantSeat = 0;

        [Header("Labels")]
        [SerializeField] private TextMeshProUGUI comboLabel;
        [SerializeField] private TextMeshProUGUI statusLabel;
        [SerializeField] private TextMeshProUGUI scorePopupLabel;
        [SerializeField] private TextMeshProUGUI combatAlertLabel;

        [Header("Reusable Panels")]
        [SerializeField] private ParticipantTimedTextPanel[] comboPanels;
        [SerializeField] private ParticipantTimedTextPanel[] statusPanels;
        [SerializeField] private ParticipantTimedTextPanel[] scorePanels;
        [SerializeField] private ParticipantTimedTextPanel[] combatAlertPanels;

        [Header("Timing")]
        [SerializeField] private float comboDisplayTime = 0.8f;
        [SerializeField] private float statusDisplayTime = 1f;
        [SerializeField] private float scoreDisplayTime = 0.7f;
        [SerializeField] private float combatAlertDisplayTime = 0.9f;

        private IParticipantFeedbackStream _feedbackStream;
        private float _comboTimer;
        private float _statusTimer;
        private float _scoreTimer;
        private float _combatAlertTimer;
        private bool _subscribedToFeedbackStream;

        public void ConfigureRuntime(IParticipantFeedbackStream feedbackStream)
        {
            if (_feedbackStream == feedbackStream)
                return;

            UnsubscribeFeedbackStream();

            _feedbackStream = feedbackStream;

            SubscribeFeedbackStream();
        }

        private void Start()
        {
            CachePanels();
            SubscribeFeedbackStream();
        }

        private void Update()
        {
            TickLabel(comboLabel, ref _comboTimer);
            TickLabel(statusLabel, ref _statusTimer);
            TickLabel(scorePopupLabel, ref _scoreTimer);
            TickLabel(combatAlertLabel, ref _combatAlertTimer);
        }

        private void OnDestroy()
        {
            UnsubscribeFeedbackStream();
        }

        private void SubscribeFeedbackStream()
        {
            if (_subscribedToFeedbackStream || !isActiveAndEnabled || _feedbackStream == null)
                return;

            _feedbackStream.FeedbackPublished += HandleFeedbackMessage;
            _subscribedToFeedbackStream = true;
        }

        private void UnsubscribeFeedbackStream()
        {
            if (!_subscribedToFeedbackStream || _feedbackStream == null)
                return;

            _feedbackStream.FeedbackPublished -= HandleFeedbackMessage;
            _subscribedToFeedbackStream = false;
        }

        private void HandleFeedbackMessage(ParticipantFeedbackMessage message)
        {
            if (!MatchesParticipant(message.Participant))
                return;

            switch (message.Kind)
            {
                case ParticipantFeedbackKind.Combo:
                    ShowPanels(comboPanels, $"Combo {message.IntValue}", comboDisplayTime);
                    ShowDirectLabel(comboLabel, $"Combo {message.IntValue}", ref _comboTimer, comboDisplayTime);
                    break;
                case ParticipantFeedbackKind.Status:
                    ShowPanels(statusPanels, message.TextValue, statusDisplayTime);
                    ShowDirectLabel(statusLabel, message.TextValue, ref _statusTimer, statusDisplayTime);
                    break;
                case ParticipantFeedbackKind.Score:
                    string scoreText = $"+{message.IntValue}";
                    ShowPanels(scorePanels, scoreText, scoreDisplayTime);
                    ShowDirectLabel(scorePopupLabel, scoreText, ref _scoreTimer, scoreDisplayTime);
                    break;
                case ParticipantFeedbackKind.CombatAlert:
                    string alertText = message.TextValue == "Finisher"
                        ? $"Finisher {message.IntValue}"
                        : message.TextValue == "GuardBreak"
                            ? "Guard Break"
                            : message.TextValue;
                    ShowPanels(combatAlertPanels, alertText, combatAlertDisplayTime);
                    ShowDirectLabel(combatAlertLabel, alertText, ref _combatAlertTimer, combatAlertDisplayTime);
                    break;
            }
        }

        public IEnumerable<RuntimeValidationIssue> GetRuntimeValidationIssues()
        {
            CachePanels();

            bool hasDirectLabelSurface = comboLabel != null
                || statusLabel != null
                || scorePopupLabel != null
                || combatAlertLabel != null;
            bool hasPanelSurface = (comboPanels != null && comboPanels.Length > 0)
                || (statusPanels != null && statusPanels.Length > 0)
                || (scorePanels != null && scorePanels.Length > 0)
                || (combatAlertPanels != null && combatAlertPanels.Length > 0);

            if (!hasDirectLabelSurface && !hasPanelSurface)
                yield return RuntimeValidationIssue.Recommended("`ParticipantFeedbackHudPresenter` has no feedback label or timed text panel assigned, so participant feedback will not render.");
        }

        private void CachePanels()
        {
            if (comboPanels == null || comboPanels.Length == 0)
                comboPanels = GetPanelsWithNameHint("combo");
            if (statusPanels == null || statusPanels.Length == 0)
                statusPanels = GetPanelsWithNameHint("status");
            if (scorePanels == null || scorePanels.Length == 0)
                scorePanels = GetPanelsWithNameHint("score");
            if (combatAlertPanels == null || combatAlertPanels.Length == 0)
                combatAlertPanels = GetPanelsWithNameHint("combat");
        }

        private ParticipantTimedTextPanel[] GetPanelsWithNameHint(string nameHint)
        {
            ParticipantTimedTextPanel[] allPanels = GetComponentsInChildren<ParticipantTimedTextPanel>(true);
            List<ParticipantTimedTextPanel> matched = new List<ParticipantTimedTextPanel>();
            for (int i = 0; i < allPanels.Length; i++)
            {
                if (allPanels[i] != null && allPanels[i].name.ToLowerInvariant().Contains(nameHint))
                    matched.Add(allPanels[i]);
            }

            return matched.ToArray();
        }

        private static void TickLabel(TextMeshProUGUI label, ref float timer)
        {
            if (label == null || timer <= 0f)
                return;

            timer -= Time.deltaTime;
            if (timer <= 0f)
                label.gameObject.SetActive(false);
        }

        private static void ShowPanels(ParticipantTimedTextPanel[] panels, string text, float duration)
        {
            if (panels == null)
                return;

            for (int i = 0; i < panels.Length; i++)
                panels[i]?.ShowText(text, duration);
        }

        private static void ShowDirectLabel(TextMeshProUGUI label, string text, ref float timer, float duration)
        {
            if (label == null)
                return;

            label.text = text;
            label.gameObject.SetActive(true);
            timer = duration;
        }

        private bool MatchesParticipant(ParticipantHandle participant)
        {
            if (participant == null)
                return false;

            if (usePrimaryParticipant)
                return participant.SeatIndex == 0;

            return participant.SeatIndex == participantSeat;
        }
    }
}
