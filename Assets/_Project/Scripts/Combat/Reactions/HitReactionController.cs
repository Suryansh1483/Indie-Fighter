using UnityEngine;

public sealed class HitReactionController : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void PlayReaction(HitReactionType reaction, string trigger)
    {
        if (animator == null)
            return;

        if (!string.IsNullOrWhiteSpace(trigger))
            animator.SetTrigger(trigger);
    }

    public void PlayBlockReaction()
    {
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
