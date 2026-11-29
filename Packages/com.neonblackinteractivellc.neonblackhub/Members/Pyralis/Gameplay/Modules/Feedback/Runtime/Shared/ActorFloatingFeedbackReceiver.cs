using System.Collections.Generic;
using NeonBlack.Gameplay.Core.Contracts;
using TMPro;
using UnityEngine;
#if NEONBLACK_ENABLE_PYS_AUTHORING
using Pys.Authoring.Contracts;
#endif

namespace NeonBlack.Gameplay.Modules.Feedback
{
#if NEONBLACK_ENABLE_PYS_AUTHORING
    [AuthoringContract(
        Category = "V F X",
        CapabilityPath = "Presentation/Feedback/Actor Floating Feedback Receiver",
        Surface = AuthoringSurface.Goal,
        Summary = "Renders world-space damage, heal, score, combo, status, parry, stagger, guard-break, and finisher popups from actor feedback events.",
        SetupSteps = new[] 
        { 
            "Attach to the actor root or a child visuals object.",
            "Assign Damage Number Sink when damage/heal numbers should route through a shared DamageNumberSpawner.",
            "Assign Popup Camera or call SetPopupCamera when world-space popups should face a specific gameplay camera."
        },
        SuccessChecks = new[] { "Verify world-space popups appear above the actor during combat." },
        Tags = new[] { "capability:VFX" }
    )]
#endif
    [AddComponentMenu("NeonBlack/Gameplay/Feedback/Actor Floating Feedback Receiver")]
    public partial class ActorFloatingFeedbackReceiver : MonoBehaviour, IActorFeedbackReceiver, IRuntimeValidationProvider
    {
        private sealed class FloatingPopup
        {
            public GameObject Root;
            public TextMeshPro Label;
            public float Timer;
            public float Lifetime;
            public Vector3 Velocity;
            public Color BaseColor;
        }

        [Header("Damage And Healing")]
        [SerializeField] private bool showDamageNumbers = true;
        [SerializeField] private bool showHealNumbers = true;
        [SerializeField] private Vector3 damageNumberOffset = new Vector3(0f, 1.5f, 0f);
        [SerializeField, Tooltip("Optional damage-number service. Assign DamageNumberSpawner or another IDamageNumberSink when damage/heal numbers are enabled.")]
        private MonoBehaviour damageNumberSink;

        [Header("Popup Events")]
        [SerializeField] private bool showScorePopups = true;
        [SerializeField] private bool showComboPopups = true;
        [SerializeField] private bool showStatusPopups = true;
        [SerializeField] private bool showCombatAlertPopups = true;
        [SerializeField] private Vector3 popupOffset = new Vector3(0f, 2f, 0f);
        [SerializeField] private float popupLifetime = 0.75f;
        [SerializeField] private float popupRiseSpeed = 1.5f;
        [SerializeField] private float popupScatter = 0.2f;
        [SerializeField] private float popupFontSize = 3f;
        [SerializeField] private Color scoreColor = new Color(1f, 0.92f, 0.25f, 1f);
        [SerializeField] private Color comboColor = new Color(1f, 0.45f, 0.15f, 1f);
        [SerializeField] private Color statusColor = new Color(0.45f, 0.95f, 1f, 1f);
        [SerializeField] private Color combatAlertColor = new Color(1f, 0.3f, 0.55f, 1f);

        [Header("Camera")]
        [SerializeField, Tooltip("Camera used to face world-space popups toward the viewer. Leave empty only when another system sets it at runtime.")]
        private Camera popupCamera;

        private readonly Queue<FloatingPopup> _pool = new Queue<FloatingPopup>();
        private readonly List<FloatingPopup> _active = new List<FloatingPopup>(8);
        private Camera _camera;
        private IDamageNumberSink _damageNumberSink;

        private void Awake()
        {
            _camera = popupCamera;
            _damageNumberSink = ResolveDamageNumberSink();
        }

        public void HandleFeedbackEvent(ActorFeedbackEvent feedbackEvent)
        {
            switch (feedbackEvent.EventType)
            {
                case ActorFeedbackEventType.Damage:
                    if (showDamageNumbers)
                        ResolveDamageNumberSink()?.Spawn(feedbackEvent.FloatValue, transform.position + damageNumberOffset);
                    break;

                case ActorFeedbackEventType.Heal:
                    if (showHealNumbers)
                        ResolveDamageNumberSink()?.SpawnHeal(feedbackEvent.FloatValue, transform.position + damageNumberOffset);
                    break;

                case ActorFeedbackEventType.Score:
                    if (showScorePopups)
                        SpawnPopup($"+{feedbackEvent.IntValue}", scoreColor);
                    break;

                case ActorFeedbackEventType.Combo:
                    if (showComboPopups)
                        SpawnPopup($"Combo {feedbackEvent.IntValue}", comboColor);
                    break;

                case ActorFeedbackEventType.StatusApplied:
                    if (showStatusPopups)
                    {
                        string statusText = feedbackEvent.StatusEffect != null
                            ? feedbackEvent.StatusEffect.effectId
                            : feedbackEvent.StringValue;
                        SpawnPopup(statusText, statusColor);
                    }
                    break;

                case ActorFeedbackEventType.Parry:
                    if (showCombatAlertPopups)
                        SpawnPopup("Parry", combatAlertColor);
                    break;

                case ActorFeedbackEventType.Stagger:
                    if (showCombatAlertPopups)
                        SpawnPopup("Stagger", combatAlertColor);
                    break;

                case ActorFeedbackEventType.GuardBreak:
                    if (showCombatAlertPopups)
                        SpawnPopup("Guard Break", combatAlertColor);
                    break;

                case ActorFeedbackEventType.Finisher:
                    if (showCombatAlertPopups)
                        SpawnPopup($"Finisher {feedbackEvent.IntValue}", combatAlertColor);
                    break;
            }
        }

        public void SetPopupCamera(Camera camera)
        {
            popupCamera = camera;
            _camera = camera;
        }

        public void SetDamageNumberSink(IDamageNumberSink sink)
        {
            _damageNumberSink = sink;
        }

        private IDamageNumberSink ResolveDamageNumberSink()
        {
            if (_damageNumberSink != null)
                return _damageNumberSink;

            if (damageNumberSink == null)
                return null;

            _damageNumberSink = damageNumberSink as IDamageNumberSink;
            if (_damageNumberSink == null)
                _damageNumberSink = damageNumberSink.GetComponent<IDamageNumberSink>();

            return _damageNumberSink;
        }
    }
}
