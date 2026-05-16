using UnityEngine;

public class Hurtbox : MonoBehaviour
{
    private Health health;

    private void Awake()
    {
        health =
            GetComponentInParent<Health>();
    }

    public void TakeDamage(
        int damage,
        float hitstun,
        Vector3 knockback,
        string attackName,
        GameObject attacker
    )
    {
        if (health != null)
        {
            Debug.Log(
                health.gameObject.name +
                " took " +
                damage +
                " damage from " +
                attackName
            );

            // =========================
            // BLOCK SYSTEM
            // =========================
            bool isBlocking = false;

            bool isCrouching = false;

            bool successfulBlock = false;

            PlayerAttackController victimCombat =
                health.GetComponent<
                    PlayerAttackController>();

            if (victimCombat != null)
            {
                isBlocking =
                    victimCombat.IsBlocking();

                PlayerMovement victimMovement =
                    health.GetComponent<
                        PlayerMovement>();

                if (victimMovement != null)
                {
                    isCrouching =
                        victimMovement
                        .IsCrouching();
                }
            }

            // =========================
            // ATTACK HEIGHT CHECK
            // =========================
            AttackHitbox attackHitbox =
                attacker.GetComponentInChildren<
                    AttackHitbox>();

            if (
                attackHitbox != null &&
                isBlocking
            )
            {
                AttackHitbox.AttackHeight
                    attackHeight =
                        attackHitbox
                        .CurrentAttackHeight;

                // STANDING BLOCK
                if (!isCrouching)
                {
                    if (
                        attackHeight ==
                        AttackHitbox
                        .AttackHeight.High ||

                        attackHeight ==
                        AttackHitbox
                        .AttackHeight.Mid
                    )
                    {
                        successfulBlock =
                            true;
                    }
                }

                // CROUCH BLOCK
                else
                {
                    if (
                        attackHeight ==
                        AttackHitbox
                        .AttackHeight.Low ||

                        attackHeight ==
                        AttackHitbox
                        .AttackHeight.Mid
                    )
                    {
                        successfulBlock =
                            true;
                    }
                }
            }

            // =========================
            // COUNTER HIT SYSTEM
            // =========================
            PlayerAttackController victimAttack =
                health.GetComponent<
                    PlayerAttackController>();

            if (
                victimAttack != null &&
                victimAttack.IsAttacking &&
                !successfulBlock
            )
            {
                hitstun *= 1.5f;

                knockback *= 1.3f;

                if (CounterUI.Instance != null)
                {
                    CounterUI.Instance
                        .ShowCounter();
                }

                Debug.Log(
                    "COUNTER HIT!"
                );
            }

            // =========================
            // KNOCKDOWN SYSTEM
            // =========================
            bool causesKnockdown =
                attackName == "HeavyAttack" ||
                attackName == "Throw" ||
                attackName == "HeatBurst" ||
                attackName == "SpecialMove";

            // =========================
            // BLOCK DAMAGE
            // =========================
            if (
                successfulBlock &&
                attackName != "Throw"
            )
            {
                int chipDamage =
                    Mathf.Max(
                        1,
                        damage / 5
                    );

                hitstun *= 0.3f;

                knockback *= 0.2f;

                health.TakeDamage(
                    chipDamage,
                    hitstun,
                    knockback
                );

                Debug.Log(
                    "BLOCKED!"
                );
            }
            else
            {
                // =========================
                // COMBO DAMAGE SCALING
                // =========================
                if (attacker != null)
                {
                    ComboDamageSystem comboScaling =
                        attacker.GetComponent<
                            ComboDamageSystem>();

                    if (comboScaling != null)
                    {
                        damage =
                            comboScaling
                            .GetScaledDamage(
                                damage
                            );
                    }
                }

                // =========================
                // JUGGLE SYSTEM
                // =========================
                JuggleSystem juggle =
                    health.GetComponent<
                        JuggleSystem>();

                PlayerMovement airMovement =
                    health.GetComponent<
                        PlayerMovement>();

                if (
                    juggle != null &&
                    airMovement != null &&
                    airMovement.IsAirborne()
                )
                {
                    // LIMIT AIR COMBOS
                    if (
                        !juggle
                        .CanContinueJuggle()
                    )
                    {
                        knockback.y *= 0.3f;

                        hitstun *= 0.5f;
                    }

                    juggle.RegisterJuggleHit();
                }

                // =========================
                // FINAL HIT CHECK
                // =========================
                bool isFinalBlow =
                    health.GetCurrentHealth()
                    - damage <= 0;

                // =========================
                // FINAL BLOW
                // =========================
                if (isFinalBlow)
                {
                    Rigidbody rb =
                        health.GetComponent<Rigidbody>();

                    PlayerMovement movement =
                        health.GetComponent<
                            PlayerMovement>();

                    if (rb != null)
                    {
                        // RESET VELOCITY
                        rb.linearVelocity =
                            Vector3.zero;

                        rb.angularVelocity =
                            Vector3.zero;

                        // STOP NORMAL MOVEMENT
                        if (movement != null)
                        {
                            movement.StartCinematicKO(
                                2f
                            );
                        }

                        // DIRECTION
                        Vector3 launchDirection =
                            knockback.normalized;

                        // HUGE NATURAL ARC
                        Vector3 finalLaunch =
                            new Vector3(
                                launchDirection.x * 95f,
                                24f,
                                0f
                            );

                        // APPLY FORCE
                        rb.AddForce(
                            finalLaunch,
                            ForceMode.VelocityChange
                        );
                    }

                    // LONG AIR TIME
                    hitstun *= 3f;

                    Debug.Log(
                        "FINAL BLOW!"
                    );
                }
                // =========================
                // HIT REACTION
                // =========================
                HitReactionController
                    reactionController =
                        health.GetComponent<
                            HitReactionController>();

                if (
                    reactionController != null &&
                    attackHitbox != null
                )
                {
                    reactionController.PlayReaction(
                        attackHitbox
                            .CurrentAttackType,
                        hitstun
                    );
                }

                // =========================
                // NORMAL DAMAGE
                // =========================
                health.TakeDamage(
                    damage,
                    hitstun,
                    knockback
                );

                // =========================
                // APPLY KNOCKDOWN
                // =========================
                PlayerMovement victimMovement =
                    health.GetComponent<
                        PlayerMovement>();

                if (
                    causesKnockdown &&
                    victimMovement != null &&
                    !isFinalBlow
                )
                {
                    victimMovement
                        .ApplyKnockdown(
                            1.5f
                        );
                }
            }

            // =========================
            // COMBO SYSTEM
            // =========================
            if (attacker != null)
            {
                ComboCounter comboCounter =
                    attacker.GetComponent<
                        ComboCounter>();

                if (comboCounter != null)
                {
                    comboCounter
                        .RegisterHit();
                }
            }

            // =========================
            // HEAT GAIN
            // =========================
            if (attacker != null)
            {
                HeatSystem attackerHeat =
                    attacker.GetComponent<
                        HeatSystem>();

                if (attackerHeat != null)
                {
                    if (
                        attackName !=
                        "HeatBurst"
                    )
                    {
                        attackerHeat.AddHeat(
                            damage
                        );
                    }
                }
            }
        }
    }
}