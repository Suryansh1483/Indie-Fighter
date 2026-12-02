using UnityEngine;

[DisallowMultipleComponent]
public sealed class CombatResolver : MonoBehaviour
{
    [SerializeField, Min(0f)] private float damageTakenMultiplier = 1f;
    [SerializeField, Min(0f)] private float blockKnockbackMultiplier = 0.15f;
    [SerializeField, Min(0f)] private float finalBlowLaunch = 5f;
    [SerializeField, Min(0f)] private float koLockSeconds = 2f;

    private Health health;
    private PlayerMovement movement;
    private BlockController block;
    private PlayerAttackController attacks;
    private HitReactionController reactions;

    private void Awake()
    {
        health = GetComponent<Health>();
        movement = GetComponent<PlayerMovement>();
        block = GetComponent<BlockController>();
        attacks = GetComponent<PlayerAttackController>();
        reactions = GetComponent<HitReactionController>();
    }

    public bool ResolveHit(
        CombatAttackData attack,
        PlayerAttackController attacker,
        Vector3 hitPoint)
    {
        if (attack == null || attacker == null || health == null || health.IsDepleted)
            return false;

        if (movement != null && movement.IsAirborne() && !attack.canHitAirborne)
            return false;

        bool guardBroken = false;
        bool blocked = block != null && block.TryBlock(attack, out guardBroken);

        if (blocked)
        {
            ResolveBlock(attack, attacker, hitPoint);
            return true;
        }

        bool counterHit = attacks != null && attacks.IsCounterVulnerable;
        if (attacks != null)
            attacks.InterruptByAttack(attack.priority);

        float damageMultiplier = damageTakenMultiplier;
        float hitstun = attack.hitstunSeconds;
        Vector3 knockback = CalculateKnockback(attack, attacker.transform, transform);

        if (counterHit)
        {
            damageMultiplier *= attack.counterDamageMultiplier;
            hitstun *= attack.counterHitstunMultiplier;
            knockback *= attack.counterHitstunMultiplier;

            if (CounterUI.Instance != null)
                CounterUI.Instance.ShowCounter();
        }

        HeatSystem attackerHeat = attacker.GetComponent<HeatSystem>();
        if (attackerHeat != null)
            damageMultiplier *= attackerHeat.DamageMultiplier;

        ComboDamageSystem scaling = attacker.GetComponent<ComboDamageSystem>();
        int comboDamage = scaling != null ? scaling.GetScaledDamage(attack.damage) : attack.damage;
        int finalDamage = Mathf.Max(0, Mathf.RoundToInt(comboDamage * damageMultiplier));

        bool knockdown = attack.causesKnockdown ||
                         attack.hitReaction == HitReactionType.Knockdown ||
                         guardBroken;
        bool wasAirborne = movement != null && movement.IsAirborne();
        JuggleSystem juggle = GetComponent<JuggleSystem>();

        if (wasAirborne && juggle != null)
        {
            if (!juggle.CanContinueJuggle())
            {
                knockback.y = 0f;
                knockdown = true;
            }
            else if (movement != null)
            {
                movement.AddJuggleHit();
            }
        }

        health.TakeDamage(finalDamage);
        if (attacker.GetComponent<ComboCounter>() is ComboCounter combo)
            combo.RegisterHit();
        if (attackerHeat != null)
            attackerHeat.AddHeat(attack.heatGainOnHit);

        if (reactions != null)
            reactions.PlayReaction(attack.hitReaction, attack.hitReactionTrigger);

        if (health.IsDepleted)
        {
            if (movement != null)
            {
                movement.StartCinematicKO(koLockSeconds);
                knockback.y = Mathf.Max(knockback.y, finalBlowLaunch);
                movement.ApplyKnockback(knockback, attack.knockbackControlSeconds);
            }
        }
        else
        {
            if (movement != null)
            {
                movement.ApplyHitstun(hitstun, attack.hitReaction);
                movement.ApplyKnockback(knockback, attack.knockbackControlSeconds);
                if (knockdown)
                    movement.ApplyKnockdown(Mathf.Max(hitstun, 0.8f));
            }
        }

        SpawnImpact(attack, hitPoint);
        if (HitFreeze.Instance != null)
            HitFreeze.Instance.Freeze(attack.hitstopSeconds);

        return true;
    }

    private void ResolveBlock(CombatAttackData attack, PlayerAttackController attacker, Vector3 hitPoint)
    {
        int chipDamage = Mathf.RoundToInt(attack.damage * attack.chipDamageRatio);
        health.TakeDamage(chipDamage);
        block.ApplyBlockstun(attack.blockstunSeconds);

        if (movement != null)
        {
            Vector3 knockback = CalculateKnockback(attack, attacker.transform, transform);
            movement.ApplyKnockback(knockback * blockKnockbackMultiplier, attack.knockbackControlSeconds);
        }

        HeatSystem heat = attacker.GetComponent<HeatSystem>();
        if (heat != null)
            heat.AddHeat(attack.heatGainOnBlock);

        if (health.IsDepleted && movement != null)
            movement.StartCinematicKO(koLockSeconds);

        if (reactions != null)
            reactions.PlayBlockReaction();
        SpawnImpact(attack, hitPoint);
        if (HitFreeze.Instance != null)
            HitFreeze.Instance.Freeze(attack.hitstopSeconds * 0.5f);
    }

    private static Vector3 CalculateKnockback(CombatAttackData attack, Transform attacker, Transform target)
    {
        Vector3 away = target.position - attacker.position;
        away.y = 0f;

        if (away.sqrMagnitude < 0.001f)
            away = -attacker.forward;
        if (away.sqrMagnitude < 0.001f)
            away = Vector3.right;

        away.Normalize();
        return away * attack.knockback.x + Vector3.up * attack.knockback.y + Vector3.forward * attack.knockback.z;
    }

    private static void SpawnImpact(CombatAttackData attack, Vector3 hitPoint)
    {
        if (HitSparkManager.Instance != null)
            HitSparkManager.Instance.SpawnHitSpark(hitPoint);

        if (attack.hitVfxPrefab == null)
            return;

        GameObject effect = Instantiate(attack.hitVfxPrefab, hitPoint, Quaternion.identity);
        Destroy(effect, 3f);
    }
}
