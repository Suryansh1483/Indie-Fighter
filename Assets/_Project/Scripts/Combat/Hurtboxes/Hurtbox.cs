using UnityEngine;

public class Hurtbox : MonoBehaviour
{
    private Health health;
    private CombatResolver resolver;

    public Health Health => health;

    private void Awake()
    {
        health = GetComponentInParent<Health>();
        resolver = GetComponentInParent<CombatResolver>();
    }

    public bool TryReceiveHit(
        CombatAttackData attack,
        PlayerAttackController attacker,
        Vector3 hitPoint)
    {
        return health != null && resolver != null && attacker != null &&
               resolver.ResolveHit(attack, attacker, hitPoint);
    }
}
