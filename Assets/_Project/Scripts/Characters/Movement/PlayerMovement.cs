using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;

    [SerializeField] private bool waitForFightStart = true;

    [Header("Crouch")]
    [SerializeField]
    private float crouchMoveSpeed = 3f;

    private bool isCrouching;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 7f;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 14f;

    [SerializeField] private float dashDuration = 0.2f;

    [SerializeField] private float doubleTapTime = 0.25f;

    private bool isDashing;

    // FIXED DASH SYSTEM
    private float lastTapTime;
    private int lastTapDirection;

    private bool tapReleased = true;

    private bool isInHitstun;
    private bool isKnockedDown;
    private bool isCinematicKO;
    private bool isKnockbackActive;
    private PlayerState hitstunState = PlayerState.Hitstun;
    private float hitstunEndsAt;
    private float knockdownEndsAt;
    private Coroutine hitstunRoutine;
    private Coroutine knockdownRoutine;
    private Coroutine knockbackRoutine;
    private Coroutine koRoutine;

    private Rigidbody rb;
    private PlayerInputProvider inputProvider;
    private PlayerStateMachine stateMachine;
    private BlockController blockController;

    private bool isGrounded = true;

    // AIR SYSTEM
    private bool isAirborne;

    private JuggleSystem juggleSystem;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        stateMachine =
            GetComponent<PlayerStateMachine>();

        inputProvider =
            GetComponent<PlayerInputProvider>();

        juggleSystem =
            GetComponent<JuggleSystem>();

        blockController =
            GetComponent<BlockController>();
    }

    private void FixedUpdate()
    {
        // =========================
        // MATCH NOT STARTED
        // =========================
        if (waitForFightStart && FightUI.CanFight == false && !isCinematicKO)
        {
            rb.linearVelocity =
                Vector3.zero;

            isDashing = false;

            return;
        }

        HandleMovement();

        CheckAirborneState();

        HandleJuggleGravity();
    }

    private void Update()
    {
        // =========================
        // MATCH NOT STARTED
        // =========================
        if (waitForFightStart && FightUI.CanFight == false && !isCinematicKO)
        {
            rb.linearVelocity =
                Vector3.zero;

            isDashing = false;

            return;
        }

        HandleJump();

        HandleDashInput();

        HandleCrouch();
    }

    private void HandleMovement()
    {
        // LOCK STATES
        if (
            isInHitstun ||
            isKnockedDown ||
            isCinematicKO ||
            (blockController != null && blockController.IsAttackLocked)
        )
        {
            if (!isAirborne && !isKnockbackActive)
            {
                rb.linearVelocity =
                    new Vector3(
                        0f,
                        rb.linearVelocity.y,
                        0f
                    );
            }

            return;
        }

        // DURING DASH
        if (isDashing)
        {
            return;
        }

        Vector2 moveInput =
            inputProvider.MoveInput;

        // STATE MACHINE
        if (
            stateMachine != null &&
            !isAirborne &&
            !isAttackingState()
        )
        {
            if (isCrouching)
            {
                stateMachine.ChangeState(
                    PlayerState.Crouching
                );
            }
            else if (
                Mathf.Abs(moveInput.x) > 0.1f
            )
            {
                stateMachine.ChangeState(
                    PlayerState.Moving
                );
            }
            else
            {
                stateMachine.ChangeState(
                    PlayerState.Idle
                );
            }
        }

        Vector3 movement = Vector3.ClampMagnitude(
            new Vector3(moveInput.x, 0f, moveInput.y),
            1f
        );

        Vector3 velocity =
            rb.linearVelocity;

        // CROUCH SPEED
        float currentSpeed =
            isCrouching
            ? crouchMoveSpeed
            : moveSpeed;

        velocity.x =
            movement.x * currentSpeed;

        velocity.z =
            movement.z * currentSpeed;

        rb.linearVelocity = velocity;
    }

    private void HandleJump()
    {
        if (
            inputProvider.JumpPressed &&
            isGrounded &&
            !isInHitstun &&
            !isKnockedDown &&
            !isCinematicKO &&
            (blockController == null || !blockController.IsAttackLocked) &&
            !isDashing &&
            !isCrouching
        )
        {
            rb.AddForce(
                Vector3.up * jumpForce,
                ForceMode.Impulse
            );

            isGrounded = false;

            if (stateMachine != null)
            {
                stateMachine.ChangeState(
                    PlayerState.Jumping
                );
            }
        }
    }

    // =========================
    // CROUCH SYSTEM
    // =========================
    private void HandleCrouch()
    {
        if (
            isInHitstun ||
            isKnockedDown ||
            isCinematicKO ||
            (blockController != null && blockController.IsAttackLocked) ||
            isDashing ||
            isAirborne
        )
        {
            isCrouching = false;
            return;
        }

        isCrouching =
            inputProvider.CrouchHeld;
    }

    // =========================
    // DASH SYSTEM
    // =========================
    private void HandleDashInput()
    {
        if (waitForFightStart && FightUI.CanFight == false)
            return;

        if (
            isDashing ||
            isInHitstun ||
            isKnockedDown ||
            isCinematicKO ||
            (blockController != null && blockController.IsAttackLocked) ||
            isCrouching
        )
        {
            return;
        }

        if (inputProvider.DashPressed)
        {
            Vector2 moveInput = inputProvider.MoveInput;
            Vector3 dashDirection = new Vector3(moveInput.x, 0f, moveInput.y);

            if (dashDirection.sqrMagnitude < 0.01f)
                dashDirection = transform.forward;

            StartCoroutine(DashCoroutine(dashDirection.normalized));
            return;
        }

        float moveX =
            inputProvider.MoveInput.x;

        int currentDirection = 0;

        if (moveX > 0.8f)
        {
            currentDirection = 1;
        }
        else if (moveX < -0.8f)
        {
            currentDirection = -1;
        }
        else
        {
            tapReleased = true;
            return;
        }

        if (!tapReleased)
            return;

        tapReleased = false;

        if (
            currentDirection ==
            lastTapDirection &&
            Time.time - lastTapTime
            <= doubleTapTime
        )
        {
            StartCoroutine(
                DashCoroutine(new Vector3(currentDirection, 0f, 0f))
            );
        }

        lastTapDirection =
            currentDirection;

        lastTapTime =
            Time.time;
    }

    private System.Collections.IEnumerator
        DashCoroutine(Vector3 direction)
    {
        if (waitForFightStart && FightUI.CanFight == false)
        {
            yield break;
        }

        isDashing = true;

        if (stateMachine != null)
        {
            stateMachine.ChangeState(
                PlayerState.Dashing
            );
        }

        float timer = 0f;

        while (timer < dashDuration)
        {
            if (waitForFightStart && FightUI.CanFight == false)
            {
                rb.linearVelocity =
                    Vector3.zero;

                isDashing = false;

                yield break;
            }

            rb.linearVelocity =
                direction * dashSpeed + Vector3.up * rb.linearVelocity.y;

            timer += Time.deltaTime;

            yield return null;
        }

        rb.linearVelocity =
            new Vector3(
                0f,
                rb.linearVelocity.y,
                0f
            );

        isDashing = false;

        if (stateMachine != null)
        {
            stateMachine.ChangeState(
                PlayerState.Idle
            );
        }
    }

    // =========================
    // AIR STATE
    // =========================
    private void CheckAirborneState()
    {
        if (
            Mathf.Abs(
                rb.linearVelocity.y
            ) > 0.1f
        )
        {
            isAirborne = true;

            if (
                stateMachine != null &&
                !isInHitstun &&
                !isKnockedDown
            )
            {
                stateMachine.ChangeState(
                    PlayerState.Airborne
                );
            }
        }
        else
        {
            isAirborne = false;

            if (
                stateMachine != null &&
                !isInHitstun &&
                !isKnockedDown &&
                !isAttackingState() &&
                !isDashing &&
                !isCrouching
            )
            {
                stateMachine.ChangeState(
                    PlayerState.Idle
                );
            }
        }
    }

    // =========================
    // JUGGLE GRAVITY
    // =========================
    private void HandleJuggleGravity()
    {
        if (
            juggleSystem != null &&
            isAirborne
        )
        {
            rb.AddForce(
                Physics.gravity *
                (
                    juggleSystem
                    .GetGravityScale()
                    - 1f
                ),
                ForceMode.Acceleration
            );
        }
    }

    private void OnCollisionEnter(
        Collision collision
    )
    {
        if (
            collision.gameObject.CompareTag(
                "Ground"
            )
        )
        {
            isGrounded = true;

            ResetJuggle();
        }
    }

    // =========================
    // HITSTUN
    // =========================
    public void ApplyHitstun(
        float duration
    )
    {
        ApplyHitstun(duration, HitReactionType.Light);
    }

    public void ApplyHitstun(
        float duration,
        HitReactionType reaction
    )
    {
        if (!gameObject.activeInHierarchy || duration <= 0f)
            return;

        hitstunState = reaction switch
        {
            HitReactionType.Heavy => PlayerState.HeavyHit,
            HitReactionType.Launch => PlayerState.LaunchHit,
            HitReactionType.Knockdown => PlayerState.KnockedDown,
            _ => PlayerState.LightHit
        };

        hitstunEndsAt = Mathf.Max(hitstunEndsAt, Time.time + duration);
        if (hitstunRoutine != null)
            StopCoroutine(hitstunRoutine);
        isInHitstun = true;
        hitstunRoutine = StartCoroutine(HitstunCoroutine());
    }

    private System.Collections.IEnumerator HitstunCoroutine()
    {
        if (stateMachine != null)
            stateMachine.ChangeState(hitstunState);

        while (Time.time < hitstunEndsAt)
            yield return null;

        isInHitstun = false;
        hitstunState = PlayerState.Hitstun;
        hitstunRoutine = null;

        if (
            stateMachine != null &&
            !isKnockedDown
        )
        {
            stateMachine.ChangeState(
                PlayerState.Idle
            );
        }
    }

    public bool IsInHitstun()
    {
        return isInHitstun;
    }

    public bool IsAirborne()
    {
        return isAirborne;
    }

    public bool IsCrouching()
    {
        return isCrouching;
    }

    public void AddJuggleHit()
    {
        if (juggleSystem != null)
            juggleSystem.RegisterJuggleHit();
    }

    public int GetJuggleCount()
    {
        return juggleSystem != null ? juggleSystem.GetJuggleHits() : 0;
    }

    public void ResetJuggle()
    {
        if (juggleSystem != null)
            juggleSystem.ResetJuggle();
    }

    public void ApplyKnockback(Vector3 force, float controlLockDuration = 0.18f)
    {
        rb.linearVelocity =
            Vector3.zero;

        if (isAirborne)
        {
            force.y *= 0.5f;
        }

        rb.AddForce(
            force,
            ForceMode.Impulse
        );

        if (knockbackRoutine != null)
            StopCoroutine(knockbackRoutine);
        isKnockbackActive = controlLockDuration > 0f;
        knockbackRoutine = isKnockbackActive
            ? StartCoroutine(KnockbackWindow(controlLockDuration))
            : null;
    }

    private System.Collections.IEnumerator KnockbackWindow(float duration)
    {
        yield return new WaitForSeconds(duration);
        isKnockbackActive = false;
        knockbackRoutine = null;
    }

    public void ApplyKnockdown(
        float duration
    )
    {
        if (!gameObject.activeInHierarchy)
            return;

        knockdownEndsAt = Mathf.Max(knockdownEndsAt, Time.time + Mathf.Max(0f, duration));
        if (knockdownRoutine != null)
            StopCoroutine(knockdownRoutine);
        isKnockedDown = true;
        knockdownRoutine = StartCoroutine(KnockdownCoroutine());
    }

    private System.Collections.IEnumerator KnockdownCoroutine()
    {
        if (stateMachine != null)
            stateMachine.ChangeState(PlayerState.KnockedDown);

        while (Time.time < knockdownEndsAt)
            yield return null;

        isKnockedDown = false;
        knockdownRoutine = null;

        if (stateMachine != null)
            stateMachine.ChangeState(PlayerState.Idle);
    }

    public bool IsKnockedDown()
    {
        return isKnockedDown;
    }

    private bool isAttackingState()
    {
        if (stateMachine == null)
            return false;

        return stateMachine.IsState(
            PlayerState.Attacking
        );
    }

    public void StartCinematicKO(
        float duration
    )
    {
        if (!gameObject.activeInHierarchy)
            return;

        if (koRoutine != null)
            StopCoroutine(koRoutine);
        koRoutine = StartCoroutine(CinematicKORoutine(duration));
    }

    private System.Collections.IEnumerator
        CinematicKORoutine(
            float duration
        )
    {
        isCinematicKO = true;

        yield return new WaitForSeconds(
            duration
        );

        isCinematicKO = false;
        koRoutine = null;
    }

    public void ResetCombatState()
    {
        StopAllCoroutines();
        hitstunRoutine = null;
        knockdownRoutine = null;
        knockbackRoutine = null;
        koRoutine = null;
        hitstunEndsAt = 0f;
        knockdownEndsAt = 0f;
        isInHitstun = false;
        hitstunState = PlayerState.Hitstun;
        isKnockedDown = false;
        isCinematicKO = false;
        isKnockbackActive = false;
        isDashing = false;
        isCrouching = false;
        isAirborne = false;
        isGrounded = true;
        tapReleased = true;
        lastTapDirection = 0;
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        if (stateMachine != null)
            stateMachine.ChangeState(PlayerState.Idle);
        ResetJuggle();
    }
}
