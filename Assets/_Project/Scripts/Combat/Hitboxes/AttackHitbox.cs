using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    // =========================
    // ATTACK HEIGHT
    // =========================
    public enum AttackHeight
    {
        High,
        Mid,
        Low,
        Overhead
    }

    // =========================
    // ATTACK TYPE
    // =========================
    public enum AttackType
    {
        LeftPunch,
        RightPunch,
        LeftKick,
        RightKick,
        HeavyAttack,
        Sweep,
        Throw,
        HeatBurst,
        SpecialMove
    }

    [Header("Current Attack")]
    public AttackType CurrentAttackType;

    public AttackHeight
        CurrentAttackHeight;

    // =========================
    // DAMAGE
    // =========================
    private int GetDamage()
    {
        switch (CurrentAttackType)
        {
            case AttackType.LeftPunch:
                return 4;

            case AttackType.RightPunch:
                return 5;

            case AttackType.LeftKick:
                return 7;

            case AttackType.RightKick:
                return 8;

            case AttackType.HeavyAttack:
                return 12;

            // SWEEP
            case AttackType.Sweep:
                return 10;

            case AttackType.Throw:
                return 15;

            case AttackType.HeatBurst:
                return 18;

            case AttackType.SpecialMove:
                return 30;
        }

        return 1;
    }

    // =========================
    // HITSTUN
    // =========================
    private float GetHitstun()
    {
        switch (CurrentAttackType)
        {
            case AttackType.LeftPunch:
                return 0.15f;

            case AttackType.RightPunch:
                return 0.2f;

            case AttackType.LeftKick:
                return 0.3f;

            case AttackType.RightKick:
                return 0.35f;

            case AttackType.HeavyAttack:
                return 0.5f;

            // SWEEP
            case AttackType.Sweep:
                return 0.5f;

            case AttackType.Throw:
                return 0.6f;

            case AttackType.HeatBurst:
                return 0.7f;

            case AttackType.SpecialMove:
                return 1f;
        }

        return 0.1f;
    }

    // =========================
    // KNOCKBACK
    // =========================
    private Vector3 GetKnockback()
    {
        switch (CurrentAttackType)
        {
            // PUNCHES
            case AttackType.LeftPunch:
                return new Vector3(
                    1f,
                    0f,
                    0f
                );

            case AttackType.RightPunch:
                return new Vector3(
                    1.2f,
                    0f,
                    0f
                );

            // KICKS
            case AttackType.LeftKick:
                return new Vector3(
                    2f,
                    0f,
                    0f
                );

            case AttackType.RightKick:
                return new Vector3(
                    2.5f,
                    0f,
                    0f
                );

            // LAUNCHER
            case AttackType.HeavyAttack:
                return new Vector3(
                    2f,
                    7f,
                    0f
                );

            // SWEEP
            case AttackType.Sweep:
                return new Vector3(
                    3f,
                    1f,
                    0f
                );

            // THROW
            case AttackType.Throw:
                return new Vector3(
                    5f,
                    2f,
                    0f
                );

            // HEAT BURST
            case AttackType.HeatBurst:
                return new Vector3(
                    4f,
                    5f,
                    0f
                );

            // SPECIAL
            case AttackType.SpecialMove:
                return new Vector3(
                    6f,
                    8f,
                    0f
                );
        }

        return Vector3.right;
    }

    // =========================
    // AUTO ATTACK HEIGHT
    // =========================
    private void UpdateAttackHeight()
    {
        switch (CurrentAttackType)
        {
            // HIGHS
            case AttackType.LeftPunch:
            case AttackType.RightPunch:

                CurrentAttackHeight =
                    AttackHeight.High;

                break;

            // LOW
            case AttackType.Sweep:

                CurrentAttackHeight =
                    AttackHeight.Low;

                break;

            // MIDS
            case AttackType.LeftKick:
            case AttackType.RightKick:
            case AttackType.HeatBurst:
            case AttackType.SpecialMove:

                CurrentAttackHeight =
                    AttackHeight.Mid;

                break;

            // OVERHEAD
            case AttackType.HeavyAttack:

                CurrentAttackHeight =
                    AttackHeight.Overhead;

                break;

            // THROW
            case AttackType.Throw:

                CurrentAttackHeight =
                    AttackHeight.Mid;

                break;
        }
    }

    private void OnTriggerEnter(
        Collider other
    )
    {
        // UPDATE HEIGHT
        UpdateAttackHeight();

        Hurtbox hurtbox =
            other.GetComponent<Hurtbox>();
        if (hurtbox != null)
        {
            // =========================
            // HIT POSITION
            // =========================
            Vector3 hitPoint =
                other.ClosestPoint(
                    transform.position
                );

            // =========================
            // HIT SPARK
            // =========================
            if (HitSparkManager.Instance != null)
            {
                HitSparkManager.Instance
                    .SpawnHitSpark(hitPoint);
            }
            // =========================
            // HIT FREEZE
            // =========================
            if (HitFreeze.Instance != null)
            {
                float freezeTime = 0.03f;

                switch (CurrentAttackType)
                {
                    case AttackType.LeftPunch:
                        freezeTime = 0.02f;
                        break;

                    case AttackType.RightPunch:
                        freezeTime = 0.025f;
                        break;

                    case AttackType.LeftKick:
                        freezeTime = 0.04f;
                        break;

                    case AttackType.RightKick:
                        freezeTime = 0.05f;
                        break;

                    case AttackType.HeavyAttack:
                        freezeTime = 0.08f;
                        break;

                    case AttackType.Throw:
                        freezeTime = 0.1f;
                        break;

                    case AttackType.HeatBurst:
                        freezeTime = 0.12f;
                        break;

                    case AttackType.SpecialMove:
                        freezeTime = 0.15f;
                        break;
                }

                HitFreeze.Instance.Freeze(
                    freezeTime
                );
            }
            // =========================
            // DAMAGE
            // =========================
            hurtbox.TakeDamage(
                GetDamage(),
                GetHitstun(),
                GetKnockback(),
                CurrentAttackType.ToString(),
                transform.root.gameObject
            );
        }
    }
}