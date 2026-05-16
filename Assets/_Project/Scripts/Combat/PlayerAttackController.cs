using UnityEngine;
using System.Collections;

public class PlayerAttackController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Collider attackHitbox;

    private AttackHitbox attackHitboxScript;

    private Animator animator;
    private PlayerInputProvider inputProvider;
    private PlayerMovement movement;
    private PlayerStateMachine stateMachine;

    private bool isAttacking;

    // =========================
    // INPUT BUFFER
    // =========================
    [Header("Input Buffer")]
    [SerializeField]
    private float inputBufferTime = 0.2f;

    private float inputBufferTimer;

    private string bufferedAttackTrigger = "";

    private AttackHitbox.AttackType
        bufferedAttackType;

    // =========================
    // CANCEL SYSTEM
    // =========================
    private bool canCancelAttack;

    [SerializeField]
    private float cancelWindowTime = 0.15f;

    public bool IsAttacking => isAttacking;

    private void Awake()
    {
        animator =
            GetComponent<Animator>();

        inputProvider =
            GetComponent<PlayerInputProvider>();

        movement =
            GetComponent<PlayerMovement>();

        stateMachine =
            GetComponent<PlayerStateMachine>();

        attackHitboxScript =
            attackHitbox.GetComponent<AttackHitbox>();
    }

    private void Start()
    {
        attackHitbox.enabled = false;
    }

    private void Update()
    {
        // =========================
        // MATCH NOT STARTED
        // =========================
        if (FightUI.CanFight == false)
        {
            isAttacking = false;

            canCancelAttack = false;

            bufferedAttackTrigger = "";

            attackHitbox.enabled = false;

            return;
        }

        HandleCombat();

        HandleBufferedAttack();

        HandleBlockState();
    }

    // =========================
    // CANCEL RULES
    // =========================
    private bool CanCancelInto(
        AttackHitbox.AttackType nextAttack
    )
    {
        AttackHitbox.AttackType current =
            attackHitboxScript.CurrentAttackType;

        // PUNCH -> KICK
        if (
            (
                current ==
                AttackHitbox.AttackType.LeftPunch ||

                current ==
                AttackHitbox.AttackType.RightPunch
            )
            &&
            (
                nextAttack ==
                AttackHitbox.AttackType.LeftKick ||

                nextAttack ==
                AttackHitbox.AttackType.RightKick ||

                nextAttack ==
                AttackHitbox.AttackType.Sweep
            )
        )
        {
            return true;
        }

        // KICK -> HEAVY
        if (
            (
                current ==
                AttackHitbox.AttackType.LeftKick ||

                current ==
                AttackHitbox.AttackType.RightKick ||

                current ==
                AttackHitbox.AttackType.Sweep
            )
            &&
            nextAttack ==
            AttackHitbox.AttackType.HeavyAttack
        )
        {
            return true;
        }

        // HEAVY -> HEAT BURST
        if (
            current ==
            AttackHitbox.AttackType.HeavyAttack
            &&
            nextAttack ==
            AttackHitbox.AttackType.HeatBurst
        )
        {
            return true;
        }

        return false;
    }

    private void TryAttackCancel(
        string triggerName,
        AttackHitbox.AttackType attackType
    )
    {
        if (
            canCancelAttack &&
            CanCancelInto(attackType)
        )
        {
            StopAllCoroutines();

            attackHitbox.enabled = false;

            isAttacking = false;

            canCancelAttack = false;

            attackHitboxScript.CurrentAttackType =
                attackType;

            StartCoroutine(
                PerformAttack(triggerName)
            );

            Debug.Log("ATTACK CANCEL!");
        }
    }

    // =========================
    // INPUT BUFFER
    // =========================
    private void HandleBufferedAttack()
    {
        if (FightUI.CanFight == false)
        {
            bufferedAttackTrigger = "";
            return;
        }

        if (bufferedAttackTrigger == "")
            return;

        if (isAttacking)
        {
            inputBufferTimer -= Time.deltaTime;

            if (inputBufferTimer <= 0f)
            {
                bufferedAttackTrigger = "";
            }

            return;
        }

        attackHitboxScript.CurrentAttackType =
            bufferedAttackType;

        StartCoroutine(
            PerformAttack(
                bufferedAttackTrigger
            )
        );

        bufferedAttackTrigger = "";
    }

    private void BufferAttack(
        string triggerName,
        AttackHitbox.AttackType attackType
    )
    {
        bufferedAttackTrigger =
            triggerName;

        bufferedAttackType =
            attackType;

        inputBufferTimer =
            inputBufferTime;
    }

    // =========================
    // FRAME DATA
    // =========================
    private float GetStartupFrames()
    {
        switch (
            attackHitboxScript.CurrentAttackType
        )
        {
            case AttackHitbox.AttackType.LeftPunch:
                return 0.05f;

            case AttackHitbox.AttackType.RightPunch:
                return 0.07f;

            case AttackHitbox.AttackType.LeftKick:
                return 0.1f;

            case AttackHitbox.AttackType.RightKick:
                return 0.12f;

            case AttackHitbox.AttackType.HeavyAttack:
                return 0.2f;

            case AttackHitbox.AttackType.Sweep:
                return 0.18f;

            case AttackHitbox.AttackType.Throw:
                return 0.1f;

            case AttackHitbox.AttackType.HeatBurst:
                return 0.15f;

            case AttackHitbox.AttackType.SpecialMove:
                return 0.25f;
        }

        return 0.1f;
    }

    private float GetActiveFrames()
    {
        switch (
            attackHitboxScript.CurrentAttackType
        )
        {
            case AttackHitbox.AttackType.LeftPunch:
                return 0.08f;

            case AttackHitbox.AttackType.RightPunch:
                return 0.1f;

            case AttackHitbox.AttackType.LeftKick:
                return 0.12f;

            case AttackHitbox.AttackType.RightKick:
                return 0.15f;

            case AttackHitbox.AttackType.HeavyAttack:
                return 0.2f;

            case AttackHitbox.AttackType.Sweep:
                return 0.18f;

            case AttackHitbox.AttackType.Throw:
                return 0.1f;

            case AttackHitbox.AttackType.HeatBurst:
                return 0.2f;

            case AttackHitbox.AttackType.SpecialMove:
                return 0.3f;
        }

        return 0.1f;
    }

    private float GetRecoveryFrames()
    {
        switch (
            attackHitboxScript.CurrentAttackType
        )
        {
            case AttackHitbox.AttackType.LeftPunch:
                return 0.15f;

            case AttackHitbox.AttackType.RightPunch:
                return 0.18f;

            case AttackHitbox.AttackType.LeftKick:
                return 0.25f;

            case AttackHitbox.AttackType.RightKick:
                return 0.3f;

            case AttackHitbox.AttackType.HeavyAttack:
                return 0.5f;

            case AttackHitbox.AttackType.Sweep:
                return 0.6f;

            case AttackHitbox.AttackType.Throw:
                return 0.4f;

            case AttackHitbox.AttackType.HeatBurst:
                return 0.5f;

            case AttackHitbox.AttackType.SpecialMove:
                return 0.8f;
        }

        return 0.2f;
    }

    // =========================
    // BLOCK STATE
    // =========================
    private void HandleBlockState()
    {
        animator.SetBool(
            "IsBlocking",
            inputProvider.BlockHeld
        );

        if (stateMachine == null)
            return;

        if (isAttacking)
            return;

        if (inputProvider.BlockHeld)
        {
            stateMachine.ChangeState(
                PlayerState.Blocking
            );
        }
        else
        {
            stateMachine.ChangeState(
                PlayerState.Idle
            );
        }
    }

    private void HandleCombat()
    {
        if (
            movement != null &&
            (
                movement.IsInHitstun() ||
                movement.IsKnockedDown()
            )
        )
        {
            return;
        }

        // LEFT PUNCH
        if (inputProvider.LeftPunchPressed)
        {
            HandleAttack(
                "LeftPunch",
                AttackHitbox.AttackType.LeftPunch,
                AudioType.Punch
            );
        }

        // RIGHT PUNCH
        else if (inputProvider.RightPunchPressed)
        {
            HandleAttack(
                "RightPunch",
                AttackHitbox.AttackType.RightPunch,
                AudioType.Punch
            );
        }

        // LEFT KICK / SWEEP
        else if (inputProvider.LeftKickPressed)
        {
            AttackHitbox.AttackType attackType =
                movement.IsCrouching()
                ? AttackHitbox.AttackType.Sweep
                : AttackHitbox.AttackType.LeftKick;

            string trigger =
                movement.IsCrouching()
                ? "Sweep"
                : "LeftKick";

            HandleAttack(
                trigger,
                attackType,
                AudioType.Kick
            );
        }

        // RIGHT KICK / SWEEP
        else if (inputProvider.RightKickPressed)
        {
            AttackHitbox.AttackType attackType =
                movement.IsCrouching()
                ? AttackHitbox.AttackType.Sweep
                : AttackHitbox.AttackType.RightKick;

            string trigger =
                movement.IsCrouching()
                ? "Sweep"
                : "RightKick";

            HandleAttack(
                trigger,
                attackType,
                AudioType.Kick
            );
        }

        // HEAVY
        else if (inputProvider.HeavyAttackPressed)
        {
            HandleAttack(
                "HeavyAttack",
                AttackHitbox.AttackType.HeavyAttack,
                AudioType.Heavy
            );
        }

        // THROW
        else if (inputProvider.ThrowPressed)
        {
            HandleAttack(
                "Throw",
                AttackHitbox.AttackType.Throw,
                AudioType.Heavy
            );
        }

        // HEAT BURST
        else if (inputProvider.HeatBurstPressed)
        {
            HeatSystem heat =
                GetComponent<HeatSystem>();

            if (
                heat != null &&
                heat.CanUseHeatBurst()
            )
            {
                heat.ConsumeHeat();

                HandleAttack(
                    "HeatBurst",
                    AttackHitbox.AttackType.HeatBurst,
                    AudioType.Heat
                );
            }
        }

        // SPECIAL MOVE
        else if (inputProvider.SpecialMovePressed)
        {
            Health health =
                GetComponent<Health>();

            if (
                health != null &&
                health.GetCurrentHealth() <= 40
            )
            {
                HandleAttack(
                    "SpecialMove",
                    AttackHitbox.AttackType.SpecialMove,
                    AudioType.Special
                );
            }
        }
    }

    // =========================
    // GENERIC ATTACK HANDLER
    // =========================
    private void HandleAttack(
        string trigger,
        AttackHitbox.AttackType attackType,
        AudioType audioType
    )
    {
        TryAttackCancel(
            trigger,
            attackType
        );

        if (isAttacking)
        {
            BufferAttack(
                trigger,
                attackType
            );

            return;
        }

        attackHitboxScript.CurrentAttackType =
            attackType;

        StartCoroutine(
            PerformAttack(trigger)
        );

        PlayAttackAudio(audioType);
    }

    // =========================
    // AUDIO
    // =========================
    private enum AudioType
    {
        Punch,
        Kick,
        Heavy,
        Heat,
        Special
    }

    private void PlayAttackAudio(
        AudioType type
    )
    {
        if (AudioManager.Instance == null)
            return;

        switch (type)
        {
            case AudioType.Punch:
                AudioManager.Instance.PlayPunch();
                break;

            case AudioType.Kick:
                AudioManager.Instance.PlayKick();
                break;

            case AudioType.Heavy:
                AudioManager.Instance.PlayHeavy();
                break;

            case AudioType.Heat:
                AudioManager.Instance.PlayHeatBurst();
                break;

            case AudioType.Special:
                AudioManager.Instance.PlaySpecialMove();
                break;
        }
    }

    private IEnumerator PerformAttack(
        string triggerName
    )
    {
        if (FightUI.CanFight == false)
        {
            yield break;
        }

        isAttacking = true;

        canCancelAttack = false;

        if (stateMachine != null)
        {
            stateMachine.ChangeState(
                PlayerState.Attacking
            );
        }

        attackHitbox.enabled = false;

        animator.SetTrigger(triggerName);

        // STARTUP
        yield return new WaitForSeconds(
            GetStartupFrames()
        );

        if (FightUI.CanFight == false)
        {
            attackHitbox.enabled = false;

            isAttacking = false;

            yield break;
        }

        // ACTIVE
        attackHitbox.enabled = true;

        yield return new WaitForSeconds(
            GetActiveFrames()
        );

        attackHitbox.enabled = false;

        // CANCEL WINDOW
        canCancelAttack = true;

        yield return new WaitForSeconds(
            cancelWindowTime
        );

        canCancelAttack = false;

        // RECOVERY
        yield return new WaitForSeconds(
            GetRecoveryFrames()
        );

        isAttacking = false;

        if (stateMachine != null)
        {
            stateMachine.ChangeState(
                PlayerState.Idle
            );
        }
    }

    public bool IsBlocking()
    {
        return inputProvider.BlockHeld;
    }
}