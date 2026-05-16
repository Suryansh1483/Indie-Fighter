using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputProvider : MonoBehaviour
{
    private FightInputActions inputActions;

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
        get
        {
            return MoveInput.y < -0.5f;
        }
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

    private void Awake()
    {
        inputActions =
            new FightInputActions();
    }

    private void OnEnable()
    {
        inputActions.Enable();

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
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    private void LateUpdate()
    {
        // =========================
        // RESET ONE FRAME INPUTS
        // =========================

        JumpPressed = false;

        LeftPunchPressed = false;
        RightPunchPressed = false;

        LeftKickPressed = false;
        RightKickPressed = false;

        HeavyAttackPressed = false;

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