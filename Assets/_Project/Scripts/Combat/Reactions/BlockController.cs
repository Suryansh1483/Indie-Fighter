using System.Collections;
using UnityEngine;

public sealed class BlockController : MonoBehaviour
{
    [Header("Guard")]
    [SerializeField, Min(1)] private int maxGuard = 100;
    [SerializeField, Min(0)] private int guardRegenPerSecond = 18;
    [SerializeField, Min(0f)] private float guardRegenDelay = 1f;
    [SerializeField, Min(0f)] private float guardBreakSeconds = 1.1f;

    private PlayerInputProvider inputProvider;
    private PlayerMovement movement;
    private PlayerAttackController attacks;
    private PlayerStateMachine stateMachine;
    private int guard;
    private float lastGuardDamageTime;
    private float guardRegenRemainder;
    private bool isBlockstunned;
    private bool isGuardBroken;
    private Coroutine stunRoutine;

    public int CurrentGuard => guard;
    public int MaxGuard => maxGuard;
    public bool IsBlockstunned => isBlockstunned;
    public bool IsGuardBroken => isGuardBroken;
    public bool IsAttackLocked => isBlockstunned || isGuardBroken;

    public bool IsBlocking =>
        inputProvider != null && inputProvider.BlockHeld &&
        !IsAttackLocked &&
        (movement == null || (!movement.IsInHitstun() && !movement.IsKnockedDown() && !movement.IsAirborne())) &&
        (attacks == null || !attacks.IsAttacking);

    private void Awake()
    {
        inputProvider = GetComponent<PlayerInputProvider>();
        movement = GetComponent<PlayerMovement>();
        attacks = GetComponent<PlayerAttackController>();
        stateMachine = GetComponent<PlayerStateMachine>();
        maxGuard = Mathf.Max(1, maxGuard);
        guard = maxGuard;
    }

    private void Update()
    {
        if (!IsBlocking && !IsAttackLocked && guard < maxGuard &&
            Time.time >= lastGuardDamageTime + guardRegenDelay)
        {
            guardRegenRemainder += guardRegenPerSecond * Time.deltaTime;
            int restored = Mathf.FloorToInt(guardRegenRemainder);
            if (restored > 0)
            {
                guard = Mathf.Min(maxGuard, guard + restored);
                guardRegenRemainder -= restored;
            }
        }
    }

    public bool TryBlock(CombatAttackData attack, out bool guardBroken)
    {
        guardBroken = false;
        if (attack == null || attack.attackType == AttackHitbox.AttackType.Throw || !IsBlocking)
            return false;

        bool crouching = movement != null && movement.IsCrouching();
        bool heightMatches = attack.attackHeight switch
        {
            AttackHitbox.AttackHeight.High => !crouching,
            AttackHitbox.AttackHeight.Mid => true,
            AttackHitbox.AttackHeight.Low => crouching,
            AttackHitbox.AttackHeight.Overhead => !crouching,
            _ => false
        };

        if (!heightMatches)
            return false;

        guard = Mathf.Max(0, guard - attack.guardDamage);
        lastGuardDamageTime = Time.time;
        if (guard == 0)
        {
            guardBroken = true;
            ApplyGuardBreak(guardBreakSeconds);
            return false;
        }

        return true;
    }

    public void ApplyBlockstun(float duration)
    {
        StartStun(Mathf.Max(0f, duration), false);
    }

    private void ApplyGuardBreak(float duration)
    {
        StartStun(Mathf.Max(0f, duration), true);
    }

    private void StartStun(float duration, bool guardBreak)
    {
        isBlockstunned = !guardBreak;
        isGuardBroken = guardBreak;
        if (stunRoutine != null)
            StopCoroutine(stunRoutine);
        stunRoutine = StartCoroutine(StunRoutine(duration, guardBreak));
        if (stateMachine != null)
            stateMachine.ChangeState(guardBreak ? PlayerState.GuardBroken : PlayerState.Blockstun);
    }

    private IEnumerator StunRoutine(float duration, bool guardBreak)
    {
        yield return new WaitForSeconds(duration);
        if (guardBreak)
        {
            isGuardBroken = false;
            guard = Mathf.Max(1, maxGuard / 3);
        }
        else
        {
            isBlockstunned = false;
        }

        stunRoutine = null;
        if (stateMachine != null && (stateMachine.IsState(PlayerState.Blockstun) || stateMachine.IsState(PlayerState.GuardBroken)))
            stateMachine.ChangeState(PlayerState.Idle);
    }

    public void ResetForRound()
    {
        if (stunRoutine != null)
            StopCoroutine(stunRoutine);
        stunRoutine = null;
        isBlockstunned = false;
        isGuardBroken = false;
        guard = maxGuard;
        lastGuardDamageTime = 0f;
        guardRegenRemainder = 0f;
        if (stateMachine != null &&
            (stateMachine.IsState(PlayerState.Blockstun) || stateMachine.IsState(PlayerState.GuardBroken)))
            stateMachine.ChangeState(PlayerState.Idle);
    }
}
