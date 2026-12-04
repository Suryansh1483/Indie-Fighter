using UnityEngine;

public sealed class HitReactionController : MonoBehaviour
{
    private Animator animator;
    private PlayerAnimationController animationPresentation;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        animationPresentation = GetComponent<PlayerAnimationController>();
    }

    public void PlayReaction(HitReactionType reaction, string trigger)
    {
        animationPresentation?.PlayHitReaction(reaction);
        if (animator == null)
            return;

        if (!string.IsNullOrWhiteSpace(trigger))
            animator.SetTrigger(trigger);
    }

    public void PlayBlockReaction()
    {
        animationPresentation?.PlayHitReaction(HitReactionType.Light);
        if (animator != null)
            animator.SetTrigger("HitReaction");
    }

    public void PlayReaction(AttackHitbox.AttackType attackType, float duration)
    {
        HitReactionType reaction = attackType switch
        {
            AttackHitbox.AttackType.HeavyAttack or
            AttackHitbox.AttackType.HeavyPunch => HitReactionType.Heavy,
            AttackHitbox.AttackType.HeatBurst or
            AttackHitbox.AttackType.SpecialMove or
            AttackHitbox.AttackType.Ultimate => HitReactionType.Launch,
            AttackHitbox.AttackType.Throw or
            AttackHitbox.AttackType.Sweep => HitReactionType.Knockdown,
            _ => HitReactionType.Light
        };
        PlayReaction(reaction, "HitReaction");
    }
}
