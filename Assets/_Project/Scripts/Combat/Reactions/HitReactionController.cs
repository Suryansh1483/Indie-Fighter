using UnityEngine;
using System.Collections;

public class HitReactionController :
    MonoBehaviour
{
    private PlayerStateMachine
        stateMachine;

    private void Awake()
    {
        stateMachine =
            GetComponent<
                PlayerStateMachine>();
    }

    public void PlayReaction(
        AttackHitbox.AttackType
            attackType,
        float duration
    )
    {
        if (stateMachine == null)
            return;

        StopAllCoroutines();

        switch (attackType)
        {
            case AttackHitbox
                .AttackType.LeftPunch:

            case AttackHitbox
                .AttackType.RightPunch:

                StartCoroutine(
                    ReactionCoroutine(
                        PlayerState.LightHit,
                        duration
                    )
                );

                break;

            case AttackHitbox
                .AttackType.LeftKick:

            case AttackHitbox
                .AttackType.RightKick:

            case AttackHitbox
                .AttackType.HeavyAttack:

                StartCoroutine(
                    ReactionCoroutine(
                        PlayerState.HeavyHit,
                        duration
                    )
                );

                break;

            case AttackHitbox
                .AttackType.HeatBurst:

            case AttackHitbox
                .AttackType.SpecialMove:

                StartCoroutine(
                    ReactionCoroutine(
                        PlayerState.LaunchHit,
                        duration
                    )
                );

                break;
        }
    }

    private IEnumerator
        ReactionCoroutine(
            PlayerState reactionState,
            float duration
        )
    {
        stateMachine.ChangeState(
            reactionState
        );

        yield return new WaitForSeconds(
            duration
        );

        stateMachine.ChangeState(
            PlayerState.Idle
        );
    }
}