using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PlayerInputProvider : MonoBehaviour
{
    public enum DeviceMode { Keyboard, Gamepad }

    [SerializeField, Range(0, 1)] private int playerIndex;
    [SerializeField] private DeviceMode deviceMode = DeviceMode.Keyboard;
    [SerializeField, Min(0)] private int gamepadIndex;

    private FightInputActions inputActions;
    private InputAction heavyPunchAction;

    // =========================
    // MOVEMENT
    // =========================
    public Vector2 MoveInput
    {
        get;
        private set;
    }

    // =========================
    // CROUCH
    // =========================
    public bool CrouchHeld
    {
        get;
        private set;
    }

    // =========================
    // ACTIONS
    // =========================
    public bool JumpPressed
    {
        get;
        private set;
    }

    public bool BlockHeld
    {
        get;
        private set;
    }

    public bool LeftPunchPressed
    {
        get;
        private set;
    }

    public bool RightPunchPressed
    {
        get;
        private set;
    }

    public bool LeftKickPressed
    {
        get;
        private set;
    }

    public bool RightKickPressed
    {
        get;
        private set;
    }

    public bool HeavyAttackPressed
    {
        get;
        private set;
    }

    public bool HeavyPunchPressed { get; private set; }

    public bool HeatBurstPressed
    {
        get;
        private set;
    }

    public bool SpecialMovePressed
    {
        get;
        private set;
    }

    // THROW
    public bool ThrowPressed
    {
        get;
        private set;
    }

    public bool DashPressed { get; private set; }
    public bool UltimatePressed { get; private set; }
    public bool PausePressed { get; private set; }

    public bool LightAttackPressed => LeftPunchPressed;
    public bool KickPressed => LeftKickPressed || RightKickPressed;
    public bool SpecialPressed => SpecialMovePressed;

    private bool callbacksRegistered;

    private void Awake()
    {
        inputActions =
            new FightInputActions();
        heavyPunchAction = inputActions.asset.FindAction("Gameplay/HeavyPunch", true);
    }

    private void OnEnable()
    {
        if (!callbacksRegistered)
        {
        // =========================
        // MOVE
        // =========================
        inputActions.Gameplay.Move.performed += ctx =>
        {
            MoveInput =
                ctx.ReadValue<Vector2>();
        };

        inputActions.Gameplay.Move.canceled += ctx =>
        {
            MoveInput = Vector2.zero;
        };

        // =========================
        // JUMP
        // =========================
        inputActions.Gameplay.Jump.performed += ctx =>
        {
            JumpPressed = true;
        };

        inputActions.Gameplay.Crouch.performed += ctx =>
        {
            CrouchHeld = true;
        };

        inputActions.Gameplay.Crouch.canceled += ctx =>
        {
            CrouchHeld = false;
        };

        inputActions.Gameplay.Dash.performed += ctx =>
        {
            DashPressed = true;
        };

        inputActions.Gameplay.Ultimate.performed += ctx =>
        {
            UltimatePressed = true;
        };

        inputActions.Gameplay.Pause.performed += ctx =>
        {
            PausePressed = true;
        };

        // =========================
        // BLOCK
        // =========================
        inputActions.Gameplay.Block.performed += ctx =>
        {
            BlockHeld = true;
        };

        inputActions.Gameplay.Block.canceled += ctx =>
        {
            BlockHeld = false;
        };

        // =========================
        // LEFT PUNCH
        // =========================
        inputActions.Gameplay.LeftPunch.performed += ctx =>
        {
            LeftPunchPressed = true;
        };

        // =========================
        // RIGHT PUNCH
        // =========================
        inputActions.Gameplay.RightPunch.performed += ctx =>
        {
            RightPunchPressed = true;
        };

        // =========================
        // LEFT KICK
        // =========================
        inputActions.Gameplay.LeftKick.performed += ctx =>
        {
            LeftKickPressed = true;
        };

        // =========================
        // RIGHT KICK
        // =========================
        inputActions.Gameplay.RightKick.performed += ctx =>
        {
            RightKickPressed = true;
        };

        // =========================
        // HEAVY ATTACK
        // =========================
        inputActions.Gameplay.HeavyAttack.performed += ctx =>
        {
            HeavyAttackPressed = true;
        };

        heavyPunchAction.performed += ctx =>
        {
            HeavyPunchPressed = true;
        };

        // =========================
        // HEAT BURST
        // =========================
        inputActions.Gameplay.HeatBurst.performed += ctx =>
        {
            HeatBurstPressed = true;
        };

        // =========================
        // SPECIAL MOVE
        // =========================
        inputActions.Gameplay.SpecialMove.performed += ctx =>
        {
            SpecialMovePressed = true;
        };

        // =========================
        // THROW
        // =========================
        inputActions.Gameplay.Throw.performed += ctx =>
        {
            ThrowPressed = true;
        };

            callbacksRegistered = true;
        }

        InputSystem.onDeviceChange += OnDeviceChange;
        ApplyDeviceFilter();
        inputActions.Enable();
    }

    private void OnDisable()
    {
        InputSystem.onDeviceChange -= OnDeviceChange;
        inputActions.Disable();
        MoveInput = Vector2.zero;
        BlockHeld = false;
        CrouchHeld = false;
        ResetPressedInputs();
    }

    private void OnDestroy()
    {
        inputActions.Dispose();
    }

    private void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        if (deviceMode == DeviceMode.Gamepad &&
            (change == InputDeviceChange.Added || change == InputDeviceChange.Reconnected || change == InputDeviceChange.Removed))
        {
            ApplyDeviceFilter();
        }
    }

    private void ApplyDeviceFilter()
    {
        int slot = Mathf.Clamp(playerIndex, 0, 1) + 1;
        string group = $"P{slot}{deviceMode}";
        inputActions.asset.bindingMask = InputBinding.MaskByGroup(group);

        if (deviceMode == DeviceMode.Keyboard)
        {
            inputActions.asset.devices = Keyboard.current == null
                ? Array.Empty<InputDevice>()
                : new InputDevice[] { Keyboard.current };
            return;
        }

        inputActions.asset.devices = gamepadIndex < Gamepad.all.Count
            ? new InputDevice[] { Gamepad.all[gamepadIndex] }
            : Array.Empty<InputDevice>();
    }

    private void LateUpdate()
    {
        // =========================
        // RESET ONE FRAME INPUTS
        // =========================

        ResetPressedInputs();
    }

    private void ResetPressedInputs()
    {
        JumpPressed = false;
        DashPressed = false;
        UltimatePressed = false;
        PausePressed = false;
        LeftPunchPressed = false;
        RightPunchPressed = false;
        LeftKickPressed = false;
        RightKickPressed = false;
        HeavyAttackPressed = false;
        HeavyPunchPressed = false;
        HeatBurstPressed = false;
        SpecialMovePressed = false;
        ThrowPressed = false;
    }

    // =========================
    // OPTIONAL HELPERS
    // =========================

    public bool HasMovementInput()
    {
        return MoveInput.sqrMagnitude > 0.01f;
    }

    public bool IsMovingForward()
    {
        return MoveInput.x > 0.1f;
    }

    public bool IsMovingBackward()
    {
        return MoveInput.x < -0.1f;
    }

    public bool IsCrouching()
    {
        return CrouchHeld;
    }
}
