using System.Collections.Generic;
using NeonBlack.Gameplay.Core.Contracts;
using UnityEngine;
#if NEONBLACK_ENABLE_PYS_AUTHORING
using Pys.Authoring.Contracts;
#endif

namespace NeonBlack.Gameplay.Modules.Scoring
{
    /// <summary>
    /// 2D scoring bonus that awards points for staying still.
    /// Every <see cref="_stillnessInterval"/> seconds of consecutive stillness,
    /// <see cref="_collectiblesPerBonus"/> points are added to the score.
    /// The timer resets the moment the player moves above the velocity threshold.
    ///
    /// Setup:
    ///   1. Attach to the Player GameObject alongside a component implementing IActorMotionStateReader.
    ///   2. Tune the reward timing and point values in the Inspector.
    ///   3. Optionally assign _bonusClip for an audio cue on reward.
    ///   4. Tune _collectiblesPerBonus and _stillnessInterval in the Inspector.
    /// </summary>
#if NEONBLACK_ENABLE_PYS_AUTHORING
    [AuthoringContract(
        Category = "Session",
        CapabilityPath = "Goals & Scoring/Bonuses/Stillness Bonus 2D",
        Surface = AuthoringSurface.Goal,
        Summary = "Awards points to the player for remaining stationary.",
        SetupSteps = new[] 
        { 
            "Attach to the Player GameObject.",
            "Ensure a component implementing IActorMotionStateReader is present.",
            "Tune reward timing and point values.",
            "Add AudioSource only when Bonus Clip is assigned."
        },
        SuccessChecks = new[] { "Stay still for 3 seconds and verify the score increases." },
        Tags = new[] { "capability:Session" }
    )]
#endif
    [AddComponentMenu("NeonBlack/Gameplay/Modules/Scoring/Stillness Bonus 2D")]
    public class StillnessBonus2D : GameplayTickBehaviour, IGameplayRuntimeServicesReceiver, IRuntimeValidationProvider
    {
        public IEnumerable<RuntimeValidationIssue> GetRuntimeValidationIssues()
        {
            if (_collectiblesPerBonus <= 0) yield return RuntimeValidationIssue.Required("Collectibles Per Bonus must be positive.");
            if (_stillnessInterval <= 0f) yield return RuntimeValidationIssue.Required("Stillness Interval must be greater than zero.");
            if (_bonusClip != null && GetComponent<AudioSource>() == null)
                yield return RuntimeValidationIssue.Required("Bonus Clip is assigned but no AudioSource exists on this GameObject.");
        }
        [Header("Reward Settings")]
        [SerializeField, Tooltip("Points added to the score each time the stillness interval completes.")]
        [Min(1)]
        private int _collectiblesPerBonus = 1;

        [SerializeField, Tooltip("Seconds of consecutive stillness required to earn the reward.")]
        [Min(0.5f)]
        private float _stillnessInterval = 3f;

        [SerializeField, Tooltip("Velocity magnitude (world units/sec) below which the player counts as still.")]
        [Range(0f, 0.5f)]
        private float _stillnessThreshold = 0.05f;

        [Header("Runtime Services")]
        [SerializeField, Tooltip("Gameplay state provider that controls when the stillness timer runs. SessionStateService normally supplies IGameplayStateReader; assign this only for standalone custom state.")]
        private MonoBehaviour _gameplayStateSource;

        [SerializeField, Tooltip("Score award target for stillness rewards. ParticipantScoreService implements ISessionScoreAwardSink, or assign a custom score/resource service.")]
        private MonoBehaviour _scoreAwardSource;

        [Header("Audio")]
        [SerializeField, Tooltip("Optional sound played when a stillness bonus is awarded.")]
        private AudioClip _bonusClip;

        [SerializeField, Tooltip("Volume of the bonus clip, scaled by GameplaySettingsService.SFXVolume.")]
        [Range(0f, 1f)]
        private float _baseVolume = 0.8f;

        // References
        private IActorMotionStateReader _motionState;
        private IActorHealthState _healthState;
        private AudioSource _audioSource;
        private ISessionScoreAwardSink _scoreAwardSink;
        private IGameplayStateReader _gameplayStateReader;
        private bool _loggedMissingServices;

        // Runtime
        private float _stillTimer;

        /// <summary>Seconds accumulated without moving. Resets to 0 on movement.</summary>
        public float StillTime => _stillTimer;

        /// <summary>Normalized 0-1 progress toward the next reward (useful for a UI fill bar).</summary>
        public float StillProgress => _stillnessInterval > 0f ? _stillTimer / _stillnessInterval : 0f;
        protected override GameplayTickDomain TickDomain => GameplayTickDomain.Scoring;
        protected override bool UsesGameplayTick => true;

        private void Awake()
        {
            _motionState = GetComponent<IActorMotionStateReader>();
            _healthState = GetComponent<IActorHealthState>();

            _audioSource = GetComponent<AudioSource>();
            if (_audioSource != null)
            {
                _audioSource.spatialBlend = 0f;
                _audioSource.playOnAwake = false;
            }

            // Validate mixer routing. Without an Output Group assigned, GameplaySettingsService's
            // SFX volume slider has no effect on this component's clips.
            if (_bonusClip != null && _audioSource == null)
            {
                Debug.LogError("[StillnessBonus2D] Bonus Clip is assigned but no AudioSource exists on this GameObject.", this);
            }
            else if (_bonusClip != null && _audioSource.outputAudioMixerGroup == null)
            {
                Debug.LogError("[StillnessBonus2D] AudioSource has no Output AudioMixerGroup assigned. "
                    + "Drag your SFX mixer group into the AudioSource's 'Output' field so volume settings apply.", this);
            }

            ResolveRuntimeServices();
        }

        public void ConfigureRuntime(IGameplayStateReader gameplayStateReader, ISessionScoreAwardSink scoreAwardSink)
        {
            if (gameplayStateReader != null)
                _gameplayStateReader = gameplayStateReader;
            if (scoreAwardSink != null)
                _scoreAwardSink = scoreAwardSink;
        }

        public void ApplyRuntimeServices(GameplayRuntimeServicesContext context)
        {
            ConfigureRuntime(context.GameplayStateReader, context.SessionScoreAwardSink);
        }

        protected override void OnGameplayTick(in GameplayTickContext context)
        {
            ResolveRuntimeServices();

            // Only tick during active gameplay.
            if (_gameplayStateReader == null || !_gameplayStateReader.IsGameplayActive)
            {
                _stillTimer = 0f;
                return;
            }

            if (_motionState == null || (_healthState != null && _healthState.IsDead))
            {
                _stillTimer = 0f;
                return;
            }

            bool isStill = _motionState.MotionVelocity.magnitude < _stillnessThreshold;

            if (!isStill)
            {
                // Any movement resets the streak.
                _stillTimer = 0f;
                return;
            }

            _stillTimer += context.DeltaTime;

            if (_stillTimer >= _stillnessInterval)
            {
                _stillTimer -= _stillnessInterval;
                AwardBonus();
            }
        }

        private void AwardBonus()
        {
            _scoreAwardSink?.AddPoints(_collectiblesPerBonus);

            if (_bonusClip != null && _audioSource != null)
                _audioSource.PlayOneShot(_bonusClip, _baseVolume);
        }

        private void ResolveRuntimeServices()
        {
            if (_gameplayStateReader == null && _gameplayStateSource != null)
            {
                _gameplayStateReader = _gameplayStateSource as IGameplayStateReader;
                if (_gameplayStateReader == null)
                    _gameplayStateReader = _gameplayStateSource.GetComponent<IGameplayStateReader>();
            }

            if (_scoreAwardSink == null && _scoreAwardSource != null)
            {
                _scoreAwardSink = _scoreAwardSource as ISessionScoreAwardSink;
                if (_scoreAwardSink == null)
                    _scoreAwardSink = _scoreAwardSource.GetComponent<ISessionScoreAwardSink>();
            }

            if (!_loggedMissingServices && (_gameplayStateReader == null || _scoreAwardSink == null))
            {
                _loggedMissingServices = true;
                Debug.LogError("[StillnessBonus2D] Runtime services are not fully configured. Assign Gameplay State Source and Score Award Source, or let the scene session configure them.", this);
            }
        }
    }
}
