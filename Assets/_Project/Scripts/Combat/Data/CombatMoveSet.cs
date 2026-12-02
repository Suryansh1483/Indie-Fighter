using System;
using System.Collections.Generic;
using UnityEngine;

public enum HitReactionType
{
    Light,
    Heavy,
    Launch,
    Knockdown
}

[Serializable]
public sealed class CombatAttackData
{
    public AttackHitbox.AttackType attackType;
    public AttackHitbox.AttackHeight attackHeight = AttackHitbox.AttackHeight.Mid;
    public string animationTrigger;
    public string hitReactionTrigger = "HitReaction";
    [Min(0)] public int damage = 5;
    [Min(0f)] public float startupSeconds = 0.1f;
    [Min(0f)] public float activeSeconds = 0.1f;
    [Min(0f)] public float recoverySeconds = 0.2f;
    [Min(0f)] public float cancelWindowSeconds;
    [Min(0f)] public float range = 2f;
    public Vector3 knockback = Vector3.right;
    [Min(0f)] public float knockbackControlSeconds = 0.18f;
    [Min(0f)] public float hitstunSeconds = 0.2f;
    [Min(0f)] public float blockstunSeconds = 0.15f;
    [Range(0f, 1f)] public float chipDamageRatio;
    [Min(0)] public int guardDamage = 10;
    [Min(0f)] public float hitstopSeconds = 0.03f;
    [Min(0f)] public float cooldownSeconds;
    [Min(0)] public int heatCost;
    [Min(0)] public int heatGainOnHit = 2;
    [Min(0)] public int heatGainOnBlock = 1;
    [Min(1f)] public float heatDamageMultiplier = 1.25f;
    [Min(0f)] public float heatDurationSeconds;
    [Min(1f)] public float counterDamageMultiplier = 1.25f;
    [Min(1f)] public float counterHitstunMultiplier = 1.5f;
    [Min(0)] public int healthThreshold;
    public bool requiresLowHealth;
    public bool canUseWhileAirborne;
    public bool canHitAirborne = true;
    public bool causesKnockdown;
    [Range(0, 3)] public int priority;
    public HitReactionType hitReaction = HitReactionType.Light;
    public List<AttackHitbox.AttackType> cancelInto = new List<AttackHitbox.AttackType>();
    public GameObject attackVfxPrefab;
    public GameObject hitVfxPrefab;
}

[CreateAssetMenu(menuName = "Indie Fighter/Combat Move Set", fileName = "CombatMoveSet")]
public sealed class CombatMoveSet : ScriptableObject
{
    [SerializeField] private List<CombatAttackData> moves = new List<CombatAttackData>();

    public IReadOnlyList<CombatAttackData> Moves => moves;

    public CombatAttackData Find(AttackHitbox.AttackType type)
    {
        return moves.Find(move => move != null && move.attackType == type);
    }

    private void OnValidate()
    {
        if (moves == null)
            moves = new List<CombatAttackData>();

        foreach (CombatAttackData move in moves)
        {
            if (move == null)
                continue;

            move.damage = Mathf.Max(0, move.damage);
            move.startupSeconds = Mathf.Max(0f, move.startupSeconds);
            move.activeSeconds = Mathf.Max(0f, move.activeSeconds);
            move.recoverySeconds = Mathf.Max(0f, move.recoverySeconds);
            move.range = Mathf.Max(0f, move.range);
            move.hitstunSeconds = Mathf.Max(0f, move.hitstunSeconds);
            move.blockstunSeconds = Mathf.Max(0f, move.blockstunSeconds);
        }
    }
}
