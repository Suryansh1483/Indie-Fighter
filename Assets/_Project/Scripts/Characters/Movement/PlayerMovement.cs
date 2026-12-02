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

    private Rigidbody rb;
    private PlayerInputProvider inputProvider;
    private PlayerStateMachine stateMachine;

    private bool isGrounded = true;

    // AIR SYSTEM
    private bool isAirborne;

    // JUGGLE SYSTEM
    private int juggleCount;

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
    }

    private void FixedUpdate()
    {
        // =========================
        // MATCH NOT STARTED
        // =========================
        if (waitForFightStart && FightUI.CanFight == false)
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
        if (waitForFightStart && FightUI.CanFight == false)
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
            isCinematicKO
        )
        {
            // KEEP AIR MOMENTUM
            if (!isAirborne)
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
            !isKnockedDown &&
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
            if (FightUI.CanFight == false)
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

            if (juggleSystem != null)
            {
                juggleSystem.ResetJuggle();
            }
        }
    }

    // =========================
    // HITSTUN
    // =========================
    public void ApplyHitstun(
        float duration
    )
    {
        if (!gameObject.activeInHierarchy)
            return;

        StopCoroutine(
            nameof(HitstunCoroutine)
        );

        StartCoroutine(
            HitstunCoroutine(duration)
        );
    }

    private System.Collections.IEnumerator
        HitstunCoroutine(float duration)
    {
        isInHitstun = true;

        if (stateMachine != null)
        {
            stateMachine.ChangeState(
                PlayerState.Hitstun
            );
        }

        yield return new WaitForSeconds(
            duration
        );

        isInHitstun = false;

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
        juggleCount++;
    }

    public int GetJuggleCount()
    {
        return juggleCount;
    }

    public void ResetJuggle()
    {
        juggleCount = 0;
    }

    public void ApplyKnockback(
        Vector3 force
    )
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
    }

    public void ApplyKnockdown(
        float duration
    )
    {
        if (!gameObject.activeInHierarchy)
            return;

        StopCoroutine(
            nameof(KnockdownCoroutine)
        );

        StartCoroutine(
            KnockdownCoroutine(duration)
        );
    }

    private System.Collections.IEnumerator
        KnockdownCoroutine(float duration)
    {
        isKnockedDown = true;

        if (stateMachine != null)
        {
            stateMachine.ChangeState(
                PlayerState.KnockedDown
            );
        }

        Debug.Log(
            gameObject.name +
            " KNOCKED DOWN"
        );

        yield return new WaitForSeconds(
            duration
        );

        isKnockedDown = false;

        if (stateMachine != null)
        {
            stateMachine.ChangeState(
                PlayerState.Idle
            );
        }

        Debug.Log(
            gameObject.name +
            " RECOVERED"
        );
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

        StartCoroutine(
            CinematicKORoutine(duration)
        );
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
    }
}
