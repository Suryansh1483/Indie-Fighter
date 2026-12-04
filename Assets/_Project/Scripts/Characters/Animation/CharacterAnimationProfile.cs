using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Indie Fighter/Character Animation Profile", fileName = "CharacterAnimationProfile")]
public sealed class CharacterAnimationProfile : ScriptableObject
{
    [Header("Rig")]
    public Avatar avatar;
    public AnimatorOverrideController overrideController;

    [Header("Clips mapped to PlayerAnimator base clips")]
    public AnimationClip idle;
    public AnimationClip walk;
    public AnimationClip jump;
    public AnimationClip leftPunch;
    public AnimationClip rightPunch;
    public AnimationClip leftKick;
    public AnimationClip rightKick;
    public AnimationClip heavyAttack;
    public AnimationClip blockIdle;
    public AnimationClip heatBurst;
    public AnimationClip specialMove;
    public AnimationClip hitReaction;

    public void ApplyTo(Animator animator)
    {
        if (animator == null)
            return;

        animator.applyRootMotion = false;
        if (avatar != null)
            animator.avatar = avatar;
        if (overrideController != null)
            animator.runtimeAnimatorController = overrideController;

        RuntimeAnimatorController source = animator.runtimeAnimatorController;
        if (source == null)
            return;

        var overrides = new AnimatorOverrideController(source);
        var clips = new List<KeyValuePair<AnimationClip, AnimationClip>>(overrides.overridesCount);
        overrides.GetOverrides(clips);

        bool changed = false;
        for (int i = 0; i < clips.Count; i++)
        {
            AnimationClip replacement = FindReplacement(clips[i].Key.name);
            if (replacement == null)
                continue;

            clips[i] = new KeyValuePair<AnimationClip, AnimationClip>(clips[i].Key, replacement);
            changed = true;
        }

        if (!changed)
            return;

        overrides.ApplyOverrides(clips);
        animator.runtimeAnimatorController = overrides;
    }

    private AnimationClip FindReplacement(string baseClipName)
    {
        switch (baseClipName)
        {
            case "Idle": return idle;
            case "Walk": return walk;
            case "Jump": return jump;
            case "LeftPunch": return leftPunch;
            case "RightPunch": return rightPunch;
            case "LeftKick": return leftKick;
            case "RightKick": return rightKick;
            case "HeavyAttack": return heavyAttack;
            case "BlockIdle": return blockIdle;
            case "HeatBurst": return heatBurst;
            case "SpecialMove": return specialMove;
            case "HitReaction": return hitReaction;
            default: return null;
        }
    }
}

