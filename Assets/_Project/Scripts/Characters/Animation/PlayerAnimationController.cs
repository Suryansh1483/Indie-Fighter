using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    private Animator animator;
    private Rigidbody rb;
    private PlayerInputProvider inputProvider;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        inputProvider = GetComponent<PlayerInputProvider>();
    }

    private void Update()
    {
        UpdateAnimator();
    }

    private void UpdateAnimator()
    {
        float moveAmount = Mathf.Abs(inputProvider.MoveInput.x);

        animator.SetFloat("MoveSpeed", moveAmount);

        bool grounded = Mathf.Abs(rb.linearVelocity.y) < 0.1f;

        animator.SetBool("IsGrounded", grounded);

        if (inputProvider.JumpPressed)
        {
            animator.SetTrigger("Jump");
        }
    }
}