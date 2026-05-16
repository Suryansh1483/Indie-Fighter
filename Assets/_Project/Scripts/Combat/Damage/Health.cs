using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 100;

    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(
        int damage,
        float hitstunDuration,
        Vector3 knockback
    )
    {
        currentHealth -= damage;

        // HIT FREEZE
        if (HitFreeze.Instance != null)
        {
            HitFreeze.Instance.Freeze(0.05f);
        }

        currentHealth = Mathf.Clamp(
            currentHealth,
            0,
            maxHealth
        );

        Debug.Log(
            "Damage Taken = " + damage
        );

        // HIT REACTION
        Animator animator =
            GetComponent<Animator>();

        if (animator != null)
        {
            animator.SetTrigger(
                "HitReaction"
            );
        }

        // HITSTUN + KNOCKBACK
        PlayerMovement movement =
            GetComponent<PlayerMovement>();

        if (movement != null)
        {
            float finalHitstun =
                hitstunDuration;

            // =========================
            // JUGGLE SYSTEM
            // =========================
            int juggleCount =
                movement.GetJuggleCount();

            if (movement.IsAirborne())
            {
                movement.AddJuggleHit();

                // LESS STUN EACH AIR HIT
                finalHitstun *=
                    Mathf.Clamp(
                        1.5f -
                        (juggleCount * 0.2f),
                        0.3f,
                        1.5f
                    );
            }

            movement.ApplyHitstun(
                finalHitstun
            );

            movement.ApplyKnockback(
                knockback
            );
        }

        // DEATH
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log(
            gameObject.name + " died."
        );
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }
}