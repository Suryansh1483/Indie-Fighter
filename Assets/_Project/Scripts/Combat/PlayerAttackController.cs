using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class PlayerAttackController : MonoBehaviour
{
    private enum AttackPhase { Idle, Startup, Active, Recovery }

    [Header("Combat Data")]
    [SerializeField] private CombatMoveSet moveSet;
    [SerializeField] private Collider attackHitbox;
    [SerializeField, Min(0f)] private float inputBufferTime = 0.2f;

    private Animator animator;
    private PlayerInputProvider inputProvider;
    private PlayerMovement movement;
    private PlayerStateMachine stateMachine;
    private AttackHitbox hitbox;
    private BlockController blockController;
    private Health health;
    private PlayerAnimationController animationPresentation;
    private HeatSystem heat;
    private Coroutine attackRoutine;
    private CombatAttackData currentAttack;
    private AttackPhase phase;
    private AttackHitbox.AttackType bufferedAttack;
    private float bufferTimer;
    private bool canCancelAttack;
    private readonly Dictionary<AttackHitbox.AttackType, float> cooldownExpiry =
        new Dictionary<AttackHitbox.AttackType, float>();

    public bool IsAttacking => currentAttack != null;
    public bool IsCounterVulnerable => IsAttacking &&
        (phase == AttackPhase.Startup || phase == AttackPhase.Recovery) && !IsBlocking();
    public int CurrentPriority => currentAttack != null ? currentAttack.priority : -1;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        inputProvider = GetComponent<PlayerInputProvider>();
        movement = GetComponent<PlayerMovement>();
        stateMachine = GetComponent<PlayerStateMachine>();
        blockController = GetComponent<BlockController>();
        health = GetComponent<Health>();
        animationPresentation = GetComponent<PlayerAnimationController>();
        heat = GetComponent<HeatSystem>();

        if (attackHitbox == null)
        {
            hitbox = GetComponentInChildren<AttackHitbox>();
            if (hitbox != null)
                attackHitbox = hitbox.GetComponent<Collider>();
        }
        else
        {
            hitbox = attackHitbox.GetComponent<AttackHitbox>();
        }
    }

    private void Start()
    {
        EndHitboxWindow();
    }

    private void Update()
    {
        if (!FightUI.CanFight)
        {
            ResetAttackState();
            return;
        }

        HandleCombatInput();
        HandleBufferedAttack();
        UpdateBlockPresentation();
    }

    private void HandleCombatInput()
    {
        if (!CanAcceptAttackInput())
            return;

        AttackHitbox.AttackType? requested = ReadAttackInput();
        if (requested.HasValue)
            TryStartAttack(requested.Value);
    }

    private AttackHitbox.AttackType? ReadAttackInput()
    {
        bool airborne = movement != null && movement.IsAirborne();
        if (inputProvider.UltimatePressed)
            return AttackHitbox.AttackType.Ultimate;
        if (inputProvider.SpecialMovePressed)
            return AttackHitbox.AttackType.SpecialMove;
        if (inputProvider.HeatBurstPressed)
            return AttackHitbox.AttackType.HeatBurst;
        if (!airborne && inputProvider.ThrowPressed)
            return AttackHitbox.AttackType.Throw;

        if (airborne)
        {
            if (inputProvider.LeftPunchPressed || inputProvider.RightPunchPressed ||
                inputProvider.HeavyPunchPressed || inputProvider.HeavyAttackPressed ||
                inputProvider.LeftKickPressed || inputProvider.RightKickPressed)
                return AttackHitbox.AttackType.AirAttack;
            return null;
        }

        if (inputProvider.HeavyPunchPressed)
            return AttackHitbox.AttackType.HeavyPunch;
        if (inputProvider.HeavyAttackPressed)
            return AttackHitbox.AttackType.HeavyAttack;
        if (inputProvider.LeftKickPressed || inputProvider.RightKickPressed)
        {
            if (movement != null && movement.IsCrouching())
                return AttackHitbox.AttackType.Sweep;
            return inputProvider.LeftKickPressed
                ? AttackHitbox.AttackType.LeftKick
                : AttackHitbox.AttackType.RightKick;
        }
        if (inputProvider.LeftPunchPressed)
            return AttackHitbox.AttackType.LeftPunch;
        if (inputProvider.RightPunchPressed)
            return AttackHitbox.AttackType.RightPunch;

        return null;
    }

    private bool CanAcceptAttackInput()
    {
        return inputProvider != null && health != null && !health.IsDepleted &&
               (movement == null || (!movement.IsInHitstun() && !movement.IsKnockedDown())) &&
               (blockController == null || !blockController.IsAttackLocked) &&
               !IsBlocking();
    }

    private void TryStartAttack(AttackHitbox.AttackType type, bool fromBuffer = false)
    {
        if (IsAttacking)
        {
            if (canCancelAttack && currentAttack.cancelInto.Contains(type))
            {
                StopAttack();
                BeginAttack(type);
            }
            else if (!fromBuffer)
            {
                bufferedAttack = type;
                bufferTimer = inputBufferTime;
            }
            return;
        }

        BeginAttack(type);
    }

    private void BeginAttack(AttackHitbox.AttackType type)
    {
        CombatAttackData attack = moveSet != null ? moveSet.Find(type) : null;
        if (attack == null || !CanUseAttack(attack))
            return;

        if (attack.heatCost > 0 && (heat == null || !heat.TrySpendHeat(attack.heatCost)))
            return;
        if (attack.heatDurationSeconds > 0f && heat != null)
            heat.ActivateHeat(attack.heatDurationSeconds, attack.heatDamageMultiplier);

        if (attack.cooldownSeconds > 0f)
            cooldownExpiry[type] = Time.time + attack.cooldownSeconds;

        currentAttack = attack;
        animationPresentation?.BeginAttack(attack.attackType);
        canCancelAttack = false;
        attackRoutine = StartCoroutine(ExecuteAttack(attack));
        PlayAttackAudio(type);
    }

    private bool CanUseAttack(CombatAttackData attack)
    {
        if (movement != null && movement.IsAirborne() && !attack.canUseWhileAirborne)
            return false;
        if (attack.requiresLowHealth && (health == null || health.GetCurrentHealth() > attack.healthThreshold))
            return false;
        return !cooldownExpiry.TryGetValue(attack.attackType, out float expiry) || Time.time >= expiry;
    }

    private IEnumerator ExecuteAttack(CombatAttackData attack)
    {
        phase = AttackPhase.Startup;
        if (stateMachine != null)
            stateMachine.ChangeState(PlayerState.Attacking);
        if (animator != null && !string.IsNullOrEmpty(attack.animationTrigger))
            animator.SetTrigger(attack.animationTrigger);
        SpawnAttackEffect(attack);

        if (attack.startupSeconds > 0f)
            yield return new WaitForSeconds(attack.startupSeconds);
        if (currentAttack != attack)
            yield break;

        phase = AttackPhase.Active;
        if (hitbox != null)
        {
            hitbox.BeginAttack(attack, this);
            hitbox.SetActive(true);
        }
        else if (attackHitbox != null)
        {
            attackHitbox.enabled = true;
        }

        if (attack.activeSeconds > 0f)
            yield return new WaitForSeconds(attack.activeSeconds);
        if (currentAttack != attack)
            yield break;

        EndHitboxWindow();
        phase = AttackPhase.Recovery;
        canCancelAttack = attack.cancelWindowSeconds > 0f;
        float cancelDuration = Mathf.Min(attack.cancelWindowSeconds, attack.recoverySeconds);
        if (cancelDuration > 0f)
            yield return new WaitForSeconds(cancelDuration);
        if (currentAttack != attack)
            yield break;

        canCancelAttack = false;
        float remainingRecovery = Mathf.Max(0f, attack.recoverySeconds - cancelDuration);
        if (remainingRecovery > 0f)
            yield return new WaitForSeconds(remainingRecovery);
        if (currentAttack == attack)
            FinishAttack();
    }

    private void HandleBufferedAttack()
    {
        if (bufferTimer <= 0f)
            return;
        bufferTimer -= Time.deltaTime;
        if (!IsAttacking && bufferTimer > 0f && CanAcceptAttackInput())
        {
            AttackHitbox.AttackType type = bufferedAttack;
            bufferTimer = 0f;
            TryStartAttack(type, true);
        }
    }

    private void StopAttack()
    {
        if (attackRoutine != null)
            StopCoroutine(attackRoutine);
        EndHitboxWindow();
        currentAttack = null;
        animationPresentation?.EndAttack();
        attackRoutine = null;
        phase = AttackPhase.Idle;
        canCancelAttack = false;
    }

    private void FinishAttack()
    {
        EndHitboxWindow();
        currentAttack = null;
        animationPresentation?.EndAttack();
        attackRoutine = null;
        phase = AttackPhase.Idle;
        canCancelAttack = false;
        if (stateMachine != null && stateMachine.IsState(PlayerState.Attacking))
            stateMachine.ChangeState(PlayerState.Idle);
    }

    private void EndHitboxWindow()
    {
        if (hitbox != null)
            hitbox.EndAttack();
        if (attackHitbox != null)
            attackHitbox.enabled = false;
    }

    private void ResetAttackState()
    {
        if (IsAttacking)
            StopAttack();
        bufferedAttack = default;
        bufferTimer = 0f;
        canCancelAttack = false;
    }

    public void InterruptByAttack(int incomingPriority)
    {
        if (!IsAttacking || (phase == AttackPhase.Active && incomingPriority <= currentAttack.priority))
            return;
        StopAttack();
    }

    public bool IsBlocking()
    {
        return blockController != null ? blockController.IsBlocking :
               inputProvider != null && inputProvider.BlockHeld;
    }

    public void ResetForRound()
    {
        StopAttack();
        cooldownExpiry.Clear();
        bufferTimer = 0f;
        bufferedAttack = default;
    }

    private void UpdateBlockPresentation()
    {
        bool blocking = IsBlocking();
        if (animator != null)
            animator.SetBool("IsBlocking", blocking);
        if (blocking && !IsAttacking && stateMachine != null)
            stateMachine.ChangeState(PlayerState.Blocking);
    }

    private void SpawnAttackEffect(CombatAttackData attack)
    {
        if (attack.attackVfxPrefab == null)
            return;
        GameObject effect = Instantiate(attack.attackVfxPrefab, transform.position + transform.forward, transform.rotation);
        Destroy(effect, 3f);
    }

    private void PlayAttackAudio(AttackHitbox.AttackType type)
    {
        if (AudioManager.Instance == null)
            return;

        switch (type)
        {
            case AttackHitbox.AttackType.LeftPunch:
            case AttackHitbox.AttackType.RightPunch:
            case AttackHitbox.AttackType.HeavyPunch:
            case AttackHitbox.AttackType.AirAttack:
                AudioManager.Instance.PlayPunch();
                break;
            case AttackHitbox.AttackType.LeftKick:
            case AttackHitbox.AttackType.RightKick:
            case AttackHitbox.AttackType.Sweep:
                AudioManager.Instance.PlayKick();
                break;
            case AttackHitbox.AttackType.HeatBurst:
                AudioManager.Instance.PlayHeatBurst();
                break;
            case AttackHitbox.AttackType.SpecialMove:
            case AttackHitbox.AttackType.Ultimate:
                AudioManager.Instance.PlaySpecialMove();
                break;
            default:
                AudioManager.Instance.PlayHeavy();
                break;
        }
    }
}
