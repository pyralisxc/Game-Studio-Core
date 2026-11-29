using NeonBlack.Gameplay.Data.Participants;
using NeonBlack.Gameplay.Data.Profiles;
using NeonBlack.Gameplay.Core.Contracts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NeonBlack.Gameplay.Modules.Input
{
    public partial class PlayerInputHandler
    {
        private void EnableAndSubscribeActions()
        {
            _moveAction?.Enable();
            _jumpAction?.Enable();
            _dashAction?.Enable();
            _attackAction?.Enable();
            _kickAction?.Enable();
            _interactAction?.Enable();
            _blockAction?.Enable();

            if (_jumpAction != null)
                _jumpAction.performed += OnJumpPerformed;
            if (_dashAction != null)
                _dashAction.performed += OnDashPerformed;
            if (_attackAction != null)
                _attackAction.performed += OnAttackPerformed;
            if (_kickAction != null)
                _kickAction.performed += OnKickPerformed;
            if (_interactAction != null)
                _interactAction.performed += OnInteractPerformed;
            if (_blockAction != null)
            {
                _blockAction.performed += OnBlockPerformed;
                _blockAction.canceled += OnBlockCanceled;
            }
        }

        private void DisableAndUnsubscribeActions()
        {
            if (_jumpAction != null)
                _jumpAction.performed -= OnJumpPerformed;
            if (_dashAction != null)
                _dashAction.performed -= OnDashPerformed;
            if (_attackAction != null)
                _attackAction.performed -= OnAttackPerformed;
            if (_kickAction != null)
                _kickAction.performed -= OnKickPerformed;
            if (_interactAction != null)
                _interactAction.performed -= OnInteractPerformed;
            if (_blockAction != null)
            {
                _blockAction.performed -= OnBlockPerformed;
                _blockAction.canceled -= OnBlockCanceled;
            }

            _moveAction?.Disable();
            _jumpAction?.Disable();
            _dashAction?.Disable();
            _attackAction?.Disable();
            _kickAction?.Disable();
            _interactAction?.Disable();
            _blockAction?.Disable();
        }

        public void ApplyInputProfile(PawnProfileApplicationContext context, InputProfile inputProfile)
        {
            _receivedParticipantInputProfile = true;
            _playerInput ??= GetComponent<PlayerInput>();

            if (inputProfile == null)
            {
                _inputProfile = null;
                DisableAndUnsubscribeActions();
                ClearBoundActions();
                ReportMissingInputActionsIfNeeded();
                return;
            }

            _movementInputReceiver ??= GetComponent<IActorMovementInputReceiver2D>();
            inputProfile.Sanitize();
            _inputProfile = inputProfile;
            ParticipantInputProfileUtility.ApplyToPlayerInput(_playerInput, inputProfile);
            if (!BindActions())
                ReportMissingInputActionsIfNeeded();

            _gamepadEnabled = inputProfile.supportsGamepad;
            _editorKeyboardInput = inputProfile.supportsKeyboardMouse;
            _joystickEnabled = inputProfile.touchFriendly;
        }

        private InputActionAsset ResolveRuntimeInputActions(InputProfile inputProfile)
        {
            _playerInput ??= GetComponent<PlayerInput>();

            if (_playerInput != null && _playerInput.actions != null)
                return _playerInput.actions;

            return inputProfile != null ? inputProfile.actions : null;
        }

        private bool BindActions()
        {
            DisableAndUnsubscribeActions();
            ClearBoundActions();

            InputActionAsset runtimeActions = ResolveRuntimeInputActions(_inputProfile);
            InputActionMap actionMap = ParticipantInputProfileUtility.FindGameplayActionMap(runtimeActions, _inputProfile);
            if (actionMap == null)
            {
                string mapName = _inputProfile != null && !string.IsNullOrWhiteSpace(_inputProfile.primaryActionMap)
                    ? _inputProfile.primaryActionMap
                    : "Player";
                Debug.LogError($"[PlayerInputHandler] '{mapName}' action map not found in the assigned InputActionAsset.", this);
                return false;
            }

            string moveActionName = ParticipantInputProfileUtility.GetActionName(_inputProfile, GameplayInputActionRole.Move);
            string jumpActionName = ParticipantInputProfileUtility.GetActionName(_inputProfile, GameplayInputActionRole.Jump);
            string dashActionName = ParticipantInputProfileUtility.GetActionName(_inputProfile, GameplayInputActionRole.Dash);
            string attackActionName = ParticipantInputProfileUtility.GetActionName(_inputProfile, GameplayInputActionRole.AttackPrimary);
            string secondaryAttackActionName = ParticipantInputProfileUtility.GetActionName(_inputProfile, GameplayInputActionRole.AttackSecondary);
            string interactActionName = ParticipantInputProfileUtility.GetActionName(_inputProfile, GameplayInputActionRole.Interact);
            string blockActionName = ParticipantInputProfileUtility.GetActionName(_inputProfile, GameplayInputActionRole.Block);

            _moveAction = ParticipantInputProfileUtility.FindAction(actionMap, _inputProfile, GameplayInputActionRole.Move);
            _jumpAction = ParticipantInputProfileUtility.FindAction(actionMap, _inputProfile, GameplayInputActionRole.Jump);
            _dashAction = ParticipantInputProfileUtility.FindAction(actionMap, _inputProfile, GameplayInputActionRole.Dash);
            _attackAction = ParticipantInputProfileUtility.FindAction(actionMap, _inputProfile, GameplayInputActionRole.AttackPrimary);
            _kickAction = ParticipantInputProfileUtility.FindAction(actionMap, _inputProfile, GameplayInputActionRole.AttackSecondary);
            _interactAction = ParticipantInputProfileUtility.FindAction(actionMap, _inputProfile, GameplayInputActionRole.Interact);
            _blockAction = ParticipantInputProfileUtility.FindAction(actionMap, _inputProfile, GameplayInputActionRole.Block);

            if (_moveAction == null)
                ParticipantInputProfileUtility.LogMissingAction(this, nameof(PlayerInputHandler), _inputProfile, "Move", moveActionName);
            if (_jumpAction == null && ParticipantInputProfileUtility.HasRequiredBinding(_inputProfile, GameplayInputActionRole.Jump))
                ParticipantInputProfileUtility.LogMissingAction(this, nameof(PlayerInputHandler), _inputProfile, "Jump", jumpActionName);
            if (_dashAction == null && ParticipantInputProfileUtility.HasRequiredBinding(_inputProfile, GameplayInputActionRole.Dash))
                ParticipantInputProfileUtility.LogMissingAction(this, nameof(PlayerInputHandler), _inputProfile, "Dash", dashActionName);
            if (_attackAction == null && ParticipantInputProfileUtility.HasRequiredBinding(_inputProfile, GameplayInputActionRole.AttackPrimary))
                ParticipantInputProfileUtility.LogMissingAction(this, nameof(PlayerInputHandler), _inputProfile, "Primary Attack", attackActionName);
            if (_kickAction == null && ParticipantInputProfileUtility.HasRequiredBinding(_inputProfile, GameplayInputActionRole.AttackSecondary))
                ParticipantInputProfileUtility.LogMissingAction(this, nameof(PlayerInputHandler), _inputProfile, "Secondary Attack", secondaryAttackActionName);
            if (_interactAction == null && ParticipantInputProfileUtility.HasRequiredBinding(_inputProfile, GameplayInputActionRole.Interact))
                ParticipantInputProfileUtility.LogMissingAction(this, nameof(PlayerInputHandler), _inputProfile, "Interact", interactActionName);
            if (_blockAction == null && ParticipantInputProfileUtility.HasRequiredBinding(_inputProfile, GameplayInputActionRole.Block))
                ParticipantInputProfileUtility.LogMissingAction(this, nameof(PlayerInputHandler), _inputProfile, "Block", blockActionName);

            if (isActiveAndEnabled)
                EnableAndSubscribeActions();

            return true;
        }

        private void ClearBoundActions()
        {
            _moveAction = null;
            _jumpAction = null;
            _dashAction = null;
            _attackAction = null;
            _kickAction = null;
            _interactAction = null;
            _blockAction = null;
        }

        private void ReportMissingInputActionsIfNeeded()
        {
            if (!_receivedParticipantInputProfile ||
                (_inputProfile != null && _inputProfile.actions != null) ||
                _loggedMissingInputActions)
                return;

            _loggedMissingInputActions = true;
            Debug.LogWarning("[PlayerInputHandler] The controlling ParticipantDefinition InputProfile has no InputActionAsset assigned.", this);
        }
    }
}
