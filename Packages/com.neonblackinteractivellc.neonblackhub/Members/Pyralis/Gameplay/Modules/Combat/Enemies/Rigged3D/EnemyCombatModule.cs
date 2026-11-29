using System.Collections.Generic;
using NeonBlack.Gameplay.Data.Definitions.Combat;
using NeonBlack.Gameplay.Data.Profiles;
using NeonBlack.Gameplay.Core.Contracts;
using UnityEngine;
#if NEONBLACK_ENABLE_PYS_AUTHORING
using Pys.Authoring.Contracts;
#endif

namespace NeonBlack.Gameplay.Modules.Combat
{
#if NEONBLACK_ENABLE_PYS_AUTHORING
    [AuthoringContract(
        Category = "Combat",
        CapabilityPath = "Combat/Actions/Enemy Combat Module",
        Surface = AuthoringSurface.Goal,
        Summary = "Manages enemy combat AI, attack sequencing, and hitboxes.",
        DocumentationUrl = "https://docs.neonblack.com/pyralis/enemies",
        RequiredFields = new[] { nameof(combatProfile), nameof(hitBoxZones) },
        SuccessChecks = new[] { "Verify enemy attacks when player is in range." },
        Tags = new[] { "capability:Combat" }
    )]
#endif
    public partial class EnemyCombatModule : GameplayTickBehaviour, IActorCombatRequestReceiver, IActorCombatTacticalState, IActorCombatModifierReceiver, IEnemyCombatProfileReceiver
{
        [Header("Combat Settings")]
        [SerializeField] private EnemyCombatProfile combatProfile;
        [SerializeField] private HitBoxSlot[] hitBoxZones;
        [SerializeField] private EnemyAttack[] attackSequence;
        [SerializeField] private AttackMode attackMode = AttackMode.Sequential;
        [SerializeField] private bool usePrioritySelection = true;
        [SerializeField] private EnemyCombatProcessor.AttackPriorityProfile attackPriorityProfile = EnemyCombatProcessor.AttackPriorityProfile.WeightedScore;
        [SerializeField] private bool preferAttacksCurrentlyInRange = true;
        [SerializeField] private float rangeWeight = 1.0f;
        [SerializeField] private float damageWeight = 1.0f;
        [SerializeField] private float knockbackWeight = 0.75f;
        [SerializeField] private float assetPriorityWeight = 1.0f;
        [SerializeField] private float attackCooldown = 0.5f;
        [SerializeField] private float attackRangeOverride = 0f;

        private EnemyCombatProcessor _combatProcessor;
        private IActorCombatResultReceiver[] _combatResultReceivers;
        private float _attackTimer;
        private int _sequenceIndex;
        private float _computedAttackRange;
        private float _minAttackRangeFromAttacks;
        private float _outgoingDamageMultiplier = 1f;
        private float _outgoingKnockbackMultiplier = 1f;
        private readonly Dictionary<EnemyAttack, int> _attackTriggerHashes = new Dictionary<EnemyAttack, int>();
        private readonly Dictionary<HitBox, Vector3> _hitBoxOriginalScales = new Dictionary<HitBox, Vector3>();

        public float MinAttackRange => _minAttackRangeFromAttacks;
        public HitBoxSlot[] HitBoxZones => hitBoxZones;
        public IActorFacingMirrorTarget[] FacingMirrorTargets => hitBoxZones;
        public Dictionary<EnemyAttack, int> AttackTriggerHashes => _attackTriggerHashes;
        protected override GameplayTickDomain TickDomain => GameplayTickDomain.Combat;
        protected override bool UsesGameplayTick => true;

        private void Awake()
        {
            _combatProcessor = new EnemyCombatProcessor();
            _combatResultReceivers = GetComponents<IActorCombatResultReceiver>();

            InitializeCombat();
        }

        public void InitializeCombat()
        {
            ApplyCombatProfile(combatProfile);
            
            if (hitBoxZones != null)
                foreach (var slot in hitBoxZones)
                    slot.absOffsetX = slot.hitBox != null
                    ? Mathf.Max(Mathf.Abs(slot.hitBox.transform.position.x - transform.position.x), 0.5f)
                    : 0.5f;

            if (attackRangeOverride > 0f) _computedAttackRange = attackRangeOverride;
            else if (hitBoxZones != null && hitBoxZones.Length > 0)
            {
                _computedAttackRange = 0f;
                foreach (var slot in hitBoxZones)
                    if (slot.hitBox != null)
                        _computedAttackRange = Mathf.Max(_computedAttackRange, MeasureHitBoxRange(slot.hitBox, slot.absOffsetX));
                if (_computedAttackRange < 0.01f) _computedAttackRange = 1.0f;
            }
            else _computedAttackRange = 1.0f;

            _minAttackRangeFromAttacks = GetMinAttackRange();

            if (attackSequence != null)
                foreach (var atk in attackSequence)
                    if (atk != null && !string.IsNullOrEmpty(atk.animatorTrigger) && !_attackTriggerHashes.ContainsKey(atk))
                        _attackTriggerHashes[atk] = Animator.StringToHash(atk.animatorTrigger);
        }

        public void Tick(float deltaTime)
        {
            if (_attackTimer > 0f) _attackTimer -= deltaTime;
        }

        protected override void OnGameplayTick(in GameplayTickContext context)
        {
            Tick(context.DeltaTime);
        }

        public bool CanAttack(float distanceToPlayer)
        {
            return _attackTimer <= 0f && distanceToPlayer <= _minAttackRangeFromAttacks * 1.4f;
        }

        public bool TryHandleCombatCommand(in ActorCombatCommand command)
        {
            if (command.Kind != ActorCombatCommandKind.PrimaryAttack)
                return false;

            if (!CanAttack(command.Distance))
                return false;

            ExecuteAttack(command.Distance);
            return true;
        }

        private void PublishCombatResult(in ActorCombatResult result)
        {
            if (_combatResultReceivers == null)
                return;

            for (int i = 0; i < _combatResultReceivers.Length; i++)
                _combatResultReceivers[i]?.HandleCombatResult(result);
        }

    }
}
